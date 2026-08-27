using InsuranceSite.BackEnd.Validators;
using FluentValidation;
using FluentValidation.Results;

namespace InsuranceSite.BackEnd.Services
{
    internal interface ICorpIdValidationService
    {
        Task<bool> ValidateAsync(string jwtCorpId, string parameterCorpId, string parameterName = "corpId");
        Task<ValidationResult> GetValidationResultAsync(string jwtCorpId, string parameterCorpId, string parameterName = "corpId");
    }

    internal class CorpIdValidationService : ICorpIdValidationService
    {
        private readonly IValidator<CorpIdValidationModel> _validator;

        public CorpIdValidationService(IValidator<CorpIdValidationModel> validator)
        {
            _validator = validator;
        }

        public async Task<bool> ValidateAsync(string jwtCorpId, string parameterCorpId, string parameterName = "corpId")
        {
            var model = new CorpIdValidationModel
            {
                JwtCorpId = jwtCorpId,
                ParameterCorpId = parameterCorpId,
                ParameterName = parameterName
            };

            var result = await _validator.ValidateAsync(model).ConfigureAwait(false);
            return result.IsValid;
        }

        public async Task<ValidationResult> GetValidationResultAsync(string jwtCorpId, string parameterCorpId, string parameterName = "corpId")
        {
            var model = new CorpIdValidationModel
            {
                JwtCorpId = jwtCorpId,
                ParameterCorpId = parameterCorpId,
                ParameterName = parameterName
            };

            return await _validator.ValidateAsync(model).ConfigureAwait(false);
        }
    }
}

