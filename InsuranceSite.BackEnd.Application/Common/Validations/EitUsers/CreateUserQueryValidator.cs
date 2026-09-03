using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using FluentValidation;

namespace InsuranceSite.BackEnd.Application.Common.Validations.EitUsers
{
    public class CreateUserQueryValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserQueryValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("Ù†Ø§Ù… Ú©Ø§Ø±Ø¨Ø±ÛŒ Ø§Ù„Ø²Ø§Ù…ÛŒ Ø§Ø³Øª.")
            .Matches("^[^?ØŒ* /]*$").WithMessage("Ù†Ø§Ù… Ú©Ø§Ø±ÛŒØ±ÛŒ Ù†Ù…ÛŒ ØªÙˆØ§Ù†Ø¯ Ø´Ø§Ù…Ù„ Ú©Ø§Ø±Ø§Ú©ØªØ± ÙØ§ØµÙ„Ù‡ Ùˆ Ú©Ø§Ø±Ø§Ú©ØªØ± Ù‡Ø§ÛŒ ? / * ØŒ Ø¨Ø§Ø´Ø¯")
            .MinimumLength(4).WithMessage("Ø·ÙˆÙ„ Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ù…ÛŒ Ø¨Ø§ÛŒØ³Øª Ø­Ø¯Ø§Ù‚Ù„ 4 Ú©Ø§Ø±Ø§Ú©ØªØ± Ø¨Ø§Ø´Ø¯")
            .MaximumLength(40).WithMessage("Ø·ÙˆÙ„ Ù†Ø§Ù… Ú©Ø§Ø±Ø¨Ø±ÛŒ Ù…ÛŒ Ø¨Ø§ÛŒØ³Øª Ø­Ø¯Ø§Ú©Ø«Ø± 40 Ú©Ø§Ø±Ø§Ú©ØªØ± Ø¨Ø§Ø´Ø¯")
            .Must(NotContainCommonPatternsForUserName).WithMessage("Ù†Ø§Ù… Ú©Ø§Ø±Ø¨Ø±ÛŒ Ù†Ø¨Ø§ÛŒØ¯ Ø´Ø§Ù…Ù„ Ù…Ù‚Ø§Ø¯ÛŒØ± Ø­Ø³Ø§Ø³ Ù…Ø§Ù†Ù†Ø¯ Admin Ø¨Ø§Ø´Ø¯");

            RuleFor(x => x.UserPassword).NotEmpty().WithMessage("Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ø§Ù„Ø²Ø§Ù…ÛŒ Ø§Ø³Øª.")
                   .MinimumLength(9).WithMessage("Ø·ÙˆÙ„ Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ù…ÛŒ Ø¨Ø§ÛŒØ³Øª Ø­Ø¯Ø§Ù‚Ù„ 9 Ú©Ø§Ø±Ø§Ú©ØªØ± Ø¨Ø§Ø´Ø¯")
                   .MaximumLength(64).WithMessage("Ø·ÙˆÙ„ Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ù…ÛŒ Ø¨Ø§ÛŒØ³Øª Ø­Ø¯Ø§Ú©Ø«Ø± 64 Ú©Ø§Ø±Ø§Ú©ØªØ± Ø¨Ø§Ø´Ø¯")
                   .Matches(@"[A-Z]+").WithMessage("Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ù…ÛŒ Ø¨Ø§ÛŒØ³Øª Ø­Ø¯Ø§Ù‚Ù„ Ø´Ø§Ù…Ù„ ÛŒÚ© Ø­Ø±Ù Ø¨Ø²Ø±Ú¯ Ø¨Ø§Ø´Ø¯")
                   .Matches(@"[a-z]+").WithMessage("Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ù…ÛŒ Ø¨Ø§ÛŒØ³Øª Ø­Ø¯Ø§Ù‚Ù„ Ø´Ø§Ù…Ù„ ÛŒÚ© Ø­Ø±Ù Ú©ÙˆÚ†Ú© Ø¨Ø§Ø´Ø¯")
                   .Matches(@"[0-9]+").WithMessage("Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ù…ÛŒ Ø¨Ø§ÛŒØ³Øª Ø­Ø¯Ø§Ù‚Ù„ Ø´Ø§Ù…Ù„ ÛŒÚ© Ø¹Ø¯Ø¯ Ø¨Ø§Ø´Ø¯")
                   .Matches(@"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]").WithMessage("Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ù…ÛŒ Ø¨Ø§ÛŒØ³Øª Ø´Ø§Ù…Ù„ Ú©Ø§Ø±Ø§Ú©ØªØ± Ù‡Ø§ÛŒ Ø¹Ù„Ø§Ù…Øª Ú¯Ø°Ø§Ø±ÛŒ Ù…Ø§Ù†Ù†Ø¯ - ! # @ Ùˆ ØºÛŒØ±Ù‡ Ø¨Ø§Ø´Ø¯")
                   .Must(NotContainCommonPatternsForPassword).WithMessage("Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ø§Ù†ØªØ®Ø§Ø¨ Ø´Ø¯Ù‡ Ø¨Ø³ÛŒØ§Ø± Ø¶Ø¹ÛŒÙ Ø§Ø³Øª")
                   .Must((user, Password) => !Password.Contains(user.UserName, StringComparison.OrdinalIgnoreCase)).WithMessage("Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ù†Ù…ÛŒ ØªÙˆØ§Ù†Ø¯ Ø´Ø§Ù…Ù„ Ù†Ø§Ù… Ú©Ø§Ø±Ø¨Ø±ÛŒ Ø¨Ø§Ø´Ø¯.");
            RuleFor(x => x.RePassword).NotEmpty().WithMessage("ØªÚ©Ø±Ø§Ø± Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ø§Ù„Ø²Ø§Ù…ÛŒ Ø§Ø³Øª.").Equal(x => x.UserPassword).WithMessage("ØªÚ©Ø±Ø§Ø± Ú¯Ø°Ø±ÙˆØ§Ú˜Ù‡ Ø¨Ù‡ Ø¯Ø±Ø³ØªÛŒ ÙˆØ§Ø±Ø¯ Ù†Ø´Ø¯Ù‡ Ø§Ø³Øª");
            //RuleFor(x => x.CellphoneNumber).NotEmpty().WithMessage("Ø´Ù…Ø§Ø±Ù‡ Ù…ÙˆØ¨Ø§ÛŒÙ„ Ø§Ù„Ø²Ø§Ù…ÛŒ Ø§Ø³Øª.")
            //       .Length(11).WithMessage("Ø´Ù…Ø§Ø±Ù‡ ØªÙ„ÙÙ† Ù‡Ù…Ø±Ø§Ù‡ Ø¨Ù‡ Ø¯Ø±Ø³ØªÛŒ ÙˆØ§Ø±Ø¯ Ù†Ø´Ø¯Ù‡ Ø§Ø³Øª")
            //RuleFor(x => x.EmailAddress).NotEmpty().WithMessage("Ø¢Ø¯Ø±Ø³ Ø§ÛŒÙ…ÛŒÙ„ Ø§Ù„Ø²Ø§Ù…ÛŒ Ø§Ø³Øª.")
            //       .EmailAddress().WithMessage("ÙØ±Ù…Øª Ø¢Ø¯Ø±Ø³ Ø§ÛŒÙ…ÛŒÙ„ Ø¨Ù‡ Ø¯Ø±Ø³ØªÛŒ ÙˆØ§Ø±Ø¯ Ù†Ø´Ø¯Ù‡ Ø§Ø³Øª")
            RuleFor(x => x.AppId).NotEmpty().WithMessage("Ø¨Ø±Ù†Ø§Ù…Ù‡ Ú©Ø§Ø±Ø¨Ø±Ø¯ÛŒ Ø§Ù„Ø²Ø§Ù…ÛŒ Ø§Ø³Øª.");
        }
        private static bool NotContainCommonPatternsForPassword(string password)
        {
            string[] commonPasswords = new string[]
            {
                "Password123!", "Admin@123", "Qwerty!123", "Welcome1!", "P@ssw0rd!", "LetMeIn!","Password@123"
            };

            return !commonPasswords.Contains(password, StringComparer.OrdinalIgnoreCase);
        }

        private static bool NotContainCommonPatternsForUserName(string userName)
        {
            string[] commonUserNames = new string[]
            {
                "Admin", "Administrator", "root", "Administrators"
            };

            return !commonUserNames.Contains(userName, StringComparer.OrdinalIgnoreCase);
        }
    }
}

