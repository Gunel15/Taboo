using FluentValidation;
using Tabu.DTOs.Languages;

namespace Tabu.Validators.Languages
{
    public class LanguageUpdateDtoValidator : AbstractValidator<LanguageUpdateDto>
    {
        public LanguageUpdateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                    .WithMessage("Name bosh ola bilmez!")
                .NotNull()
                .MaximumLength(64)
                    .WithMessage("Name uzunlugu 64-den cox ola bilmez!");

            RuleFor(x => x.Icon)
                .NotEmpty()
                    .WithMessage("Icon bosh ola bilmez!")
                .NotNull()
                .Matches("^http(s)?://([\\w-]+.)+[\\w-]+(/[\\w- ./?%&=])?$")
                .WithMessage("Icon deyeri link olmalidir")
                .MaximumLength(128)
                    .WithMessage("Icon uzunlugu 128-den cox ola bilmez!");
        }
    }
}
