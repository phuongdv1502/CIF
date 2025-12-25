using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PawnImage")]
    public class CustomerPawnImage
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> PawnId { get; set; }
        public string? CodeNo { get; set; }
        public string? FolderCode { get; set; }
        public string? Name { get; set; }
        public string? Path { get; set; }
        public Nullable<int> Type { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedUserName { get; set; }
        public string? CreatedFullName { get; set; }
        public Nullable<sbyte> Status { get; set; }
    }
}
