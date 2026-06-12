using System;
using System.Collections.Generic;
using System.Text;

namespace MEFOBASE.Constant
{
    public static class GenderConst
    {
        public static class GenderEnum
        {
            public const string MALE = "MALE";
            public const string FEMALE = "FEMALE";
            public const string OTHER = "OTHER";
        }

        public static readonly Dictionary<string, string> DisplayNames = new Dictionary<string, string>()
        {
            { GenderEnum.MALE, "Male" },
            { GenderEnum.FEMALE, "Female" },
            { GenderEnum.OTHER, "Others" }
        };
    }
}
