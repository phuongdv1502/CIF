using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Folder")]
    public class CustomerFolder
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? NameEn { get; set; }
        public string? ParentCode { get; set; }
        public int? Type { get; set; }
        public int? Status { get; set; }
        public int? Order { get; set; }
        public string? CustomerType { get; set; }
    }
}
