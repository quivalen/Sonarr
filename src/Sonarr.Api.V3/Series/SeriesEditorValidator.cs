using FluentValidation;
using NzbDrone.Common.Extensions;
using NzbDrone.Core.Tags;
using NzbDrone.Core.Validation;
using NzbDrone.Core.Validation.Paths;

namespace Sonarr.Api.V3.Series
{
    public class SeriesEditorValidator : AbstractValidator<NzbDrone.Core.Tv.Series>
    {
        public SeriesEditorValidator(RootFolderExistsValidator rootFolderExistsValidator, QualityProfileExistsValidator qualityProfileExistsValidator, TagRootFolderValidator tagRootFolderValidator)
        {
            RuleFor(s => s.RootFolderPath).Cascade(CascadeMode.Stop)
                .IsValidPath()
                .SetValidator(rootFolderExistsValidator)
                .When(s => s.RootFolderPath.IsNotNullOrWhiteSpace());

            RuleFor(s => s).Custom((series, context) =>
            {
                var hasNewRoot = series.RootFolderPath.IsNotNullOrWhiteSpace();
                var failure = tagRootFolderValidator.FindFailure(series.Tags, hasNewRoot ? series.RootFolderPath : series.Path, hasNewRoot);
                if (failure != null)
                {
                    context.AddFailure(failure);
                }
            });

            RuleFor(c => c.QualityProfileId).Cascade(CascadeMode.Stop)
                .ValidId()
                .SetValidator(qualityProfileExistsValidator);
        }
    }
}
