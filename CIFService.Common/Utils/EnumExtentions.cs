using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace CIFService.Common.Utils
{
    public static class EnumExtentions
    {
        public static string GetCode(this Enum value)
        {
            Type eType = value.GetType();
            Array enumValues = System.Enum.GetValues(eType);

            foreach (int val in enumValues)
            {
                if (val == Convert.ToInt32(value, CultureInfo.InvariantCulture))
                {
                    var memInfo = eType.GetMember(eType.GetEnumName(val));
                    var descriptionAttribute = memInfo[0]
                        .GetCustomAttributes(typeof(DescriptionAttribute), false)
                        .FirstOrDefault() as DescriptionAttribute;

                    if (descriptionAttribute != null)
                    {
                        return descriptionAttribute.Code;
                    }
                }
            }

            return null;
        }

        public static string GetDescription(this Enum value)
        {
            Type eType = value.GetType();
            Array enumValues = System.Enum.GetValues(eType);

            foreach (int val in enumValues)
            {
                if (val == Convert.ToInt32(value, CultureInfo.InvariantCulture))
                {
                    var memInfo = eType.GetMember(eType.GetEnumName(val));
                    var descriptionAttribute = memInfo[0]
                        .GetCustomAttributes(typeof(DescriptionAttribute), false)
                        .FirstOrDefault() as DescriptionAttribute;

                    if (descriptionAttribute != null)
                    {
                        return descriptionAttribute.Description;
                    }
                }
            }

            return null;
        }
    }
}
