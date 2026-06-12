using System;
using System.Collections.Generic;
using System.Text;

namespace MEFOBASE.Constant
{
    public static class StatusActiveConst
    {
        public static class StatusEnum
        {
            public const string ACTIVE = "ACTIVE";
            public const string INACTIVE = "IN_ACTIVE";
        }

        public static readonly Dictionary<string, string> DisplayNames = new Dictionary<string, string>()
        {
            { StatusEnum.ACTIVE, "ActiveAirline" },
            { StatusEnum.INACTIVE, "InActiveAirline" }
        };
    }
}
