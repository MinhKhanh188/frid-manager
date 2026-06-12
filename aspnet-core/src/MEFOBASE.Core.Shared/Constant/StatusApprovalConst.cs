using System;
using System.Collections.Generic;
using System.Text;

namespace MEFOBASE.Constant
{
    public static class StatusApprovalConst
    {
        public static class StatusEnum
        {
            public const string STATUS_NOT_SUBMITTED = "STATUS_NOT_SUBMITTED";
            public const string STATUS_SUBMITTED = "STATUS_SUBMITTED";
            public const string STATUS_APPROVED = "STATUS_APPROVED";
            public const string STATUS_REJECTED = "STATUS_REJECTED";
        }

        public static readonly Dictionary<string, string> DisplayStatusNames = new Dictionary<string, string>()
        {
            { StatusEnum.STATUS_NOT_SUBMITTED, "StatusNotSubmitted" },
            { StatusEnum.STATUS_SUBMITTED, "StatusSubmitted" },
            { StatusEnum.STATUS_APPROVED, "StatusApproved" },
            { StatusEnum.STATUS_REJECTED, "StatusRejected" }
        };

    }
}
