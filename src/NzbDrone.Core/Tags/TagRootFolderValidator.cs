using System.Collections.Generic;
using System.IO;
using System.Linq;
using FluentValidation.Results;
using NzbDrone.Common.Extensions;
using NzbDrone.Core.RootFolders;

namespace NzbDrone.Core.Tags
{
    public class TagRootFolderValidator
    {
        private readonly ITagRepository _tags;
        private readonly IRootFolderRepository _rootFolders;

        public TagRootFolderValidator(ITagRepository tags, IRootFolderRepository rootFolders)
        {
            _tags = tags;
            _rootFolders = rootFolders;
        }

        public ValidationFailure FindFailure(HashSet<int> tagIds, string path, bool isRootFolder = false)
        {
            if (tagIds == null || tagIds.Count == 0)
            {
                return null;
            }

            var restrictions = _tags.GetTags(tagIds).Where(tag => tag.RequiredRootFolderId.HasValue).ToList();
            if (restrictions.Count == 0)
            {
                return null;
            }

            var roots = _rootFolders.All().ToDictionary(root => root.Id);
            foreach (var tag in restrictions)
            {
                if (!roots.TryGetValue(tag.RequiredRootFolderId.Value, out var root))
                {
                    return new ValidationFailure("RootFolderPath", $"Tag '{tag.Label}' requires a root folder that is no longer configured.");
                }

                if (!Matches(root.Path, path, isRootFolder))
                {
                    return new ValidationFailure("RootFolderPath", $"Tag '{tag.Label}' requires root folder '{root.Path}'.");
                }
            }

            return null;
        }

        public static bool Matches(string root, string path, bool isRootFolder = false)
        {
            if (string.IsNullOrEmpty(path) || !Path.IsPathFullyQualified(path) || path.Contains('\0'))
            {
                return false;
            }

            var fullPath = Path.GetFullPath(path);
            var fullRoot = Path.GetFullPath(root);
            return isRootFolder ? fullRoot.PathEquals(fullPath) : fullRoot.IsParentPath(fullPath);
        }
    }
}
