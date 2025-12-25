using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Common.Utils
{
    public class DescriptionAttribute : Attribute
    {
        public string Code { get; set; }

        public string Description { get; set; }
    }
}
