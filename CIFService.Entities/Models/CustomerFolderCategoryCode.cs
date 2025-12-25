using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("FolderCategoryCode")]
    public class CustomerFolderCategoryCode
    {
        public Nullable<int> Id { get; set; }
        public string? FolderCode { get; set; }
        public string? AssetCategoryCode { get; set; }
    }
}
