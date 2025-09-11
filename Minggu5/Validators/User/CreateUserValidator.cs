using FluentValidation;

namespace Minggu5.Validators.User
{

    public class CreateUserDTO
    {
        public string Name { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? Age { get; set; }
    }
    public class CreateUserValidator : AbstractValidator<CreateUserDTO>
    {
        public CreateUserValidator() {
            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("Name wajib diisi")
               .MinimumLength(3).WithMessage("Name minimal 3 karakter");

            RuleFor(x => x.UserName)
               .NotEmpty().WithMessage("Username wajib diisi")
               .MinimumLength(3).WithMessage("Username minimal 3 karakter");

            RuleFor(x => x.Email)
             .NotEmpty().WithMessage("Email wajib diisi")
             .MinimumLength(3).WithMessage("Email minimal 3 karakter")
             .EmailAddress().WithMessage("Harus format email");

            RuleFor(x => x.Age)
              .NotEmpty().WithMessage("Age wajib diisi");
        }
    }
}
