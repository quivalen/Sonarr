using FluentValidation;
using FluentValidation.Results;
using NzbDrone.Common.Extensions;
using NzbDrone.Core.Tags;
using NzbDrone.Core.Validation.Paths;

namespace NzbDrone.Core.Tv
{
    public interface IAddSeriesValidator
    {
        ValidationResult Validate(Series instance);
    }

    public class AddSeriesValidator : AbstractValidator<Series>, IAddSeriesValidator
    {
        public AddSeriesValidator(RootFolderValidator rootFolderValidator,
                                  SeriesPathValidator seriesPathValidator,
                                  SeriesAncestorValidator seriesAncestorValidator,
                                  SeriesTitleSlugValidator seriesTitleSlugValidator,
                                  TagRootFolderValidator tagRootFolderValidator)
        {
            RuleFor(c => c.Path).Cascade(CascadeMode.Stop)
                .IsValidPath()
                                .SetValidator(rootFolderValidator)
                                .SetValidator(seriesPathValidator)
                                .SetValidator(seriesAncestorValidator);

            RuleFor(c => c.TitleSlug).SetValidator(seriesTitleSlugValidator);

            RuleFor(c => c).Custom((series, context) =>
            {
                var failure = series.RootFolderPath.IsNotNullOrWhiteSpace()
                    ? tagRootFolderValidator.FindFailure(series.Tags, series.RootFolderPath, true)
                    : null;
                failure ??= tagRootFolderValidator.FindFailure(series.Tags, series.Path);
                if (failure != null)
                {
                    context.AddFailure(failure);
                }
            });
        }
    }
}
