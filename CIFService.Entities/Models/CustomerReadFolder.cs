using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    class CustomerReadFolder
    {
        public Nullable<int> Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? NameEn { get; set; }
        public string? ParentCode { get; set; }
        public Nullable<int> Type { get; set; }
        public Nullable<sbyte> Status { get; set; }
        public Nullable<int> Order { get; set; }
    }
}
