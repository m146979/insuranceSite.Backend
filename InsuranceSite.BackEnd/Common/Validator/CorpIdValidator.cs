using FluentValidation;

namespace InsuranceSite.BackEnd.Validators
{
    public class CorpIdValidationModel
    {
        public string JwtCorpId { get; set; } = null!;
        public string ParameterCorpId { get; set; } = null!;
        public string ParameterName { get; set; } = "corpId";
    }

    public class CorpIdValidator : AbstractValidator<CorpIdValidationModel>
    {
        public CorpIdValidator()
        {
            RuleFor(x => x.JwtCorpId)
                .NotEmpty()
                .WithMessage("Ø´Ù†Ø§Ø³Ù‡ Ø´Ø±Ú©Øª Ø¯Ø± ØªÙˆÚ©Ù† ÙˆØ¬ÙˆØ¯ Ù†Ø¯Ø§Ø±Ø¯")
                .Must(BeValidInteger)
                .WithMessage("Ø´Ù†Ø§Ø³Ù‡ Ø´Ø±Ú©Øª Ø¯Ø± ØªÙˆÚ©Ù† Ù…Ø¹ØªØ¨Ø± Ù†ÛŒØ³Øª");

            RuleFor(x => x.ParameterCorpId)
                .NotEmpty()
                .WithMessage(x => $"Ø´Ù†Ø§Ø³Ù‡ Ø´Ø±Ú©Øª Ø¯Ø± Ù¾Ø§Ø±Ø§Ù…ØªØ± {x.ParameterName} ÙˆØ¬ÙˆØ¯ Ù†Ø¯Ø§Ø±Ø¯")
                .Must(BeValidInteger)
                .WithMessage(x => $"Ø´Ù†Ø§Ø³Ù‡ Ø´Ø±Ú©Øª Ø¯Ø± Ù¾Ø§Ø±Ø§Ù…ØªØ± {x.ParameterName} Ù…Ø¹ØªØ¨Ø± Ù†ÛŒØ³Øª");

            RuleFor(x => x)
                .Must(HaveMatchingCorpIds)
                .WithMessage("Ø´Ù†Ø§Ø³Ù‡ Ø´Ø±Ú©Øª Ø§Ø±Ø³Ø§Ù„ÛŒ Ø¨Ø§ Ø´Ù†Ø§Ø³Ù‡ Ø´Ø±Ú©Øª Ú©Ø§Ø±Ø¨Ø± Ù…Ø·Ø§Ø¨Ù‚Øª Ù†Ø¯Ø§Ø±Ø¯")
                .When(x => !string.IsNullOrEmpty(x.JwtCorpId) && !string.IsNullOrEmpty(x.ParameterCorpId));
        }

        private static bool BeValidInteger(string value)
        {
            return int.TryParse(value, out _);
        }

        private static bool HaveMatchingCorpIds(CorpIdValidationModel model)
        {
            if (!int.TryParse(model.JwtCorpId, out int jwtCorpId) ||
                !int.TryParse(model.ParameterCorpId, out int parameterCorpId))
            {
                return false;
            }

            if (jwtCorpId == 0)
                return true;

            return jwtCorpId == parameterCorpId;
        }
    }
}

