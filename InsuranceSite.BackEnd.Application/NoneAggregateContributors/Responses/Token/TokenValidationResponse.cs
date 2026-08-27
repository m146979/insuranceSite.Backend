using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token
{
    public class TokenValidationResponse : BaseResponse
    {
        public SecurityToken Token { get; set; } = null!;
    }
}
