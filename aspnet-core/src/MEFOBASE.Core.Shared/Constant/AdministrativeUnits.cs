using System;
using System.Collections.Generic;
using System.Text;

namespace MEFOBASE.Constant
{
    public static class AdministrativeUnitsConst
    {
        public static class StatusEnum
        {
            public const string ACTIVE = "ACTIVE";
            public const string INACTIVE = "IN_ACTIVE";
        }

        public static readonly Dictionary<string, string> DisplayNames = new Dictionary<string, string>()
        {
            { StatusEnum.ACTIVE, "Effect" },
            { StatusEnum.INACTIVE, "Expire" }
        };

        public static class UnitTypeEnum
        {
            public const string WARD = "WARD";
            public const string DISTRICT = "DISTRICT";
            public const string PROVINCE = "PROVINCE";
        }
        public static readonly Dictionary<string, string> DisplayUnitTypeNames = new Dictionary<string, string>()
        {
            { UnitTypeEnum.WARD, "Warn" },
            { UnitTypeEnum.DISTRICT, "District" },
            { UnitTypeEnum.PROVINCE, "Province" },
        };

    }
}
