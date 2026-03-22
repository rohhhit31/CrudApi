using CrudApi.Application.DTOs;
using CrudApi.Domain.Enums;
using FluentValidation;

namespace CrudApi.Application.Validators;

/// <summary>
/// Validation rules for <see cref="AddAssetRequest"/>.
/// </summary>
public class AddAssetRequestValidator : AbstractValidator<AddAssetRequest>
{
    public AddAssetRequestValidator()
    {
        RuleFor(x => x.TickerSymbol)
            .NotEmpty().WithMessage("TickerSymbol is required.")
            .MaximumLength(5).WithMessage("TickerSymbol must be at most 5 characters.")
            .Must(BeUpperCase).WithMessage("TickerSymbol must be uppercase.");

        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("CompanyName is required.")
            .MaximumLength(200).WithMessage("CompanyName must be at most 200 characters.");

        RuleFor(x => x.PurchasePrice)
            .GreaterThan(0).WithMessage("PurchasePrice must be greater than zero.");

        RuleFor(x => x.TargetPrice)
            .GreaterThan(0).WithMessage("TargetPrice must be greater than zero.");

        RuleFor(x => x.AssetType)
            .IsInEnum().WithMessage("AssetType must be a valid value (Equity, ETF, Crypto).");
    }

    private static bool BeUpperCase(string value)
        => !string.IsNullOrWhiteSpace(value) && value == value.ToUpperInvariant();
}
