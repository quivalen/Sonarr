import React, { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Error } from 'App/State/AppSectionState';
import AppState from 'App/State/AppState';
import FormGroup from 'Components/Form/FormGroup';
import FormInputGroup from 'Components/Form/FormInputGroup';
import FormLabel from 'Components/Form/FormLabel';
import Button from 'Components/Link/Button';
import { inputTypes } from 'Helpers/Props';
import { fetchRootFolders } from 'Store/Actions/rootFolderActions';
import { fetchTags } from 'Store/Actions/tagActions';
import { InputChanged } from 'typings/inputs';
import getErrorMessage from 'Utilities/Object/getErrorMessage';
import translate from 'Utilities/String/translate';
import createAjaxRequest from 'Utilities/createAjaxRequest';

function TagRootFolder({ tagId }: { tagId: number }) {
  const dispatch = useDispatch();
  const tag = useSelector((state: AppState) =>
    state.tags.items.find((item) => item.id === tagId)
  );
  const rootFolders = useSelector((state: AppState) => state.rootFolders.items);
  const [selection, setSelection] = useState<number>();
  const [isSaving, setIsSaving] = useState(false);
  const [error, setError] = useState<string>();

  useEffect(() => {
    dispatch(fetchRootFolders());
  }, [dispatch]);

  if (!tag) {
    return null;
  }

  const savedValue = tag.requiredRootFolderId ?? 0;
  const value = selection ?? savedValue;
  const options = [
    { key: 0, value: translate('None') },
    ...rootFolders.map(({ id, path }) => ({ key: id, value: path })),
  ];

  function save() {
    setIsSaving(true);
    setError(undefined);

    createAjaxRequest({
      url: `/tag/${tagId}`,
      method: 'PUT',
      data: JSON.stringify({ ...tag, requiredRootFolderId: value }),
    })
      .request.done(() => dispatch(fetchTags()))
      .fail((xhr: Error) => {
        const messages = xhr.responseJSON;
        setError(
          (Array.isArray(messages)
            ? messages[0]?.errorMessage
            : getErrorMessage(xhr)) ?? translate('TagRootFolderSaveError')
        );
      })
      .always(() => setIsSaving(false));
  }

  return (
    <FormGroup>
      <FormLabel>{translate('RequiredRootFolder')}</FormLabel>

      <FormInputGroup<InputChanged<number>>
        type={inputTypes.SELECT}
        name="requiredRootFolderId"
        value={value}
        values={options}
        isDisabled={isSaving}
        helpText={translate('TagRootFolderHelpText')}
        onChange={({ value: newValue }) => setSelection(Number(newValue))}
      />

      {error && <div role="alert">{error}</div>}

      <Button isDisabled={isSaving || value === savedValue} onPress={save}>
        {translate('Save')}
      </Button>
    </FormGroup>
  );
}

export default TagRootFolder;
