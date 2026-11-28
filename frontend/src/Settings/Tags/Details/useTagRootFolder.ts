import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Error } from 'App/State/AppSectionState';
import AppState from 'App/State/AppState';
import { fetchRootFolders } from 'Store/Actions/rootFolderActions';
import { fetchTags } from 'Store/Actions/tagActions';
import getErrorMessage from 'Utilities/Object/getErrorMessage';
import translate from 'Utilities/String/translate';
import createAjaxRequest from 'Utilities/createAjaxRequest';

function useTagRootFolder(tagId: number) {
  const dispatch = useDispatch();
  const tag = useSelector((state: AppState) =>
    state.tags.items.find((item) => item.id === tagId)
  );
  const rootFolders = useSelector((state: AppState) => state.rootFolders.items);
  const [selection, setSelection] = useState<number>();
  const [isSaving, setIsSaving] = useState(false);
  const [saveError, setSaveError] = useState<Error>();

  useEffect(() => {
    dispatch(fetchRootFolders());
  }, [dispatch]);

  const savedValue = tag?.requiredRootFolderId ?? 0;
  const value = selection ?? savedValue;
  const hasChanges = value !== savedValue;
  const options = [
    { key: 0, value: translate('None') },
    ...rootFolders.map(({ id, path }) => ({ key: id, value: path })),
  ];

  function save() {
    if (!tag || !hasChanges || isSaving) {
      return;
    }

    setIsSaving(true);
    setSaveError(undefined);

    createAjaxRequest({
      url: `/tag/${tagId}`,
      method: 'PUT',
      dataType: 'json',
      data: JSON.stringify({ ...tag, requiredRootFolderId: value }),
    })
      .request.done(() => dispatch(fetchTags()))
      .fail((xhr: Error) => setSaveError(xhr))
      .always(() => setIsSaving(false));
  }

  function selectRootFolder(newValue: number) {
    setSelection(newValue);
    setSaveError(undefined);
  }

  const response = saveError?.responseJSON;
  const errorMessage = Array.isArray(response)
    ? response[0]?.errorMessage
    : saveError && getErrorMessage(saveError);
  const errors = saveError
    ? [{ message: errorMessage ?? translate('TagRootFolderSaveError') }]
    : [];

  return {
    tag,
    value,
    options,
    hasChanges,
    isSaving,
    saveError,
    errors,
    selectRootFolder,
    save,
  };
}

export default useTagRootFolder;
