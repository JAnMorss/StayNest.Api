using FluentValidation;

namespace StayNest.Application.Listings.Commands.RemoveListingImage;

internal sealed class RemoveListingImageCommandValidator 
    : AbstractValidator<RemoveListingImageCommand>
{
    public RemoveListingImageCommandValidator()
    {
        RuleFor(c => c.ListingId)
            .NotEmpty();

        RuleFor(c => c.ImageUrl)
            .NotEmpty()
            .MaximumLength(2048)
            .Must(BeAValidUrl)
            .WithMessage("Image URL must be a valid URL.");
    }

    private static bool BeAValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}