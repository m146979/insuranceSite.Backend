using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Application
{
    public class CustomerPoliciesInquiryDtoTests
    {
        [Fact]
        public void CustomerPoliciesInquiryResponse_PropertiesRoundTrip()
        {
            var response = new CustomerPoliciesInquiryResponse
            {
                CustomerId = 42,
                CustomerFullName = "کاربر تستی",
                PolicyId = 100,
                InsuranceLineId = 7,
                CINumber = "CI-123"
            };

            Assert.Equal(42, response.CustomerId);
            Assert.Equal("کاربر تستی", response.CustomerFullName);
            Assert.Equal(100, response.PolicyId);
            Assert.Equal((short)7, response.InsuranceLineId);
            Assert.Equal("CI-123", response.CINumber);
            Assert.Empty(response.PoliciesInfo);
        }

        [Fact]
        public void CustomerPoliciesInquiryPoliciesInfoResponse_AllPropertiesRoundTrip()
        {
            var dto = new CustomerPoliciesInquiryPoliciesInfoResponse();

            foreach (var property in typeof(CustomerPoliciesInquiryPoliciesInfoResponse).GetProperties())
            {
                if (!property.CanWrite || property.PropertyType != typeof(string))
                    continue;

                property.SetValue(dto, $"value-{property.Name}");
                Assert.Equal($"value-{property.Name}", property.GetValue(dto));
            }

            dto.FiscalPolicyId = 1;
            dto.PolicyId = 2;
            dto.InsuranceLineId = 3;
            dto.PolicyNo = 4;
            dto.PayerCustomerId = 5;
            dto.CustomerId = 6;

            Assert.Equal(1, dto.FiscalPolicyId);
            Assert.Equal(2, dto.PolicyId);
            Assert.Equal((short)3, dto.InsuranceLineId);
            Assert.Equal(4, dto.PolicyNo);
            Assert.Equal(5, dto.PayerCustomerId);
            Assert.Equal(6, dto.CustomerId);
        }
    }
}
