using System.Reflection;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Sweepers
{
    public class DtosSweeperTests
    {
        private static Type? FindType(string typeName)
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic)
                .SelectMany(a => { try { return a.GetTypes(); } catch { return Type.EmptyTypes; } })
                .FirstOrDefault(t => t.Name == typeName);
        }

        private static object CreateAndTouchAllProperties(string typeName)
        {
            var type = FindType(typeName);
            Assert.True(type != null, $"Type {typeName} not found");

            var instance = Activator.CreateInstance(type!)!;

            foreach (var property in type!.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!property.CanWrite)
                {
                    _ = property.GetValue(instance); // read collection getters
                    continue;
                }

                var currentValue = property.GetValue(instance);
                var targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

                object? newValue = null;
                if (targetType == typeof(string)) newValue = $"set-{property.Name}";
                else if (targetType == typeof(int)) newValue = 42;
                else if (targetType == typeof(short)) newValue = (short)7;
                else if (targetType == typeof(long)) newValue = 42L;
                else if (targetType == typeof(bool)) newValue = true;
                else if (targetType == typeof(decimal)) newValue = 1.5m;
                else if (targetType == typeof(double)) newValue = 2.5d;
                else if (targetType == typeof(DateTime)) newValue = new DateTime(2026, 1, 2, 3, 4, 5);
                else if (targetType.IsEnum) newValue = Enum.GetValues(targetType).GetValue(0);

                if (newValue != null)
                {
                    property.SetValue(instance, newValue);
                    Assert.Equal(newValue, property.GetValue(instance));
                }
                else
                {
                    _ = property.GetValue(instance);
                }
            }

            return instance;
        }

        [Theory]
        [InlineData("CustomerPoliciesInquiryPoliciesInfoResponseDto")]
        [InlineData("HealthCareFacilityResponse")]
        [InlineData("PremiumInstallmentResponseDto")]
        [InlineData("PremiumInstallmentResponse")]
        [InlineData("LogDto")]
        [InlineData("ProviderAppResponseDto")]
        [InlineData("ProviderAppResponse")]
        [InlineData("GlobalInsuranceCorpsResponseDto")]
        [InlineData("CustomerPoliciesInquiryResponse")]
        [InlineData("CustomerPoliciesInquiryPoliciesInfoResponse")]
        public void Dto_PropertiesRoundTrip(string typeName)
        {
            CreateAndTouchAllProperties(typeName);
        }

        [Theory]
        [InlineData("UserEditRequestValidations")]
        [InlineData("UserMapUpdateRequestValidator")]
        [InlineData("ChangePasswordCommandValidator")]
        [InlineData("CustomerPoliciesInquiryRequestValidations")]
        [InlineData("TerminateSessionRequestValidator")]
        [InlineData("GetRawDynamicReportRequestValidator")]
        [InlineData("SendOtpToUserRequestValidations")]
        public void Validator_ConstructsRules(string typeName)
        {
            var type = FindType(typeName);
            Assert.True(type != null, $"Type {typeName} not found");
            Assert.NotNull(Activator.CreateInstance(type!));
        }

        [Fact]
        public void EitUsersProfile_Register_BuildsMapping()
        {
            var profileType = FindType("EitUsersProfile");
            Assert.True(profileType != null, "EitUsersProfile not found");

            var profile = Activator.CreateInstance(profileType!)!;
            var config = new Mapster.TypeAdapterConfig();
            profileType!.GetMethod("Register")!.Invoke(profile, new object[] { config });
        }
    }
}
