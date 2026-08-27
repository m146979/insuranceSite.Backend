using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo
{
    public class UserInfoQueryResponse : BaseResponse
    {
        public string UserName { get; set; } = null!;
        public string FarsiName { get; set; } = null!;
        public string LastLoginIP { get; set; } = null!;
        public string LastLoginHostName { get; set; } = null!;
        public string LastLoginTime { get; set; } = null!;
    }
}
