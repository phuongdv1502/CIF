using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities
{
    using CIFService.Entities.Audit;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    [Table("CustomerPhone")]
    public partial class CustomerPhone
    {
        public int ID { get; set; }
        public int CustomerID { get; set; }
        /// <summary>
        /// Số điện thoại
        /// </summary>
        public string PhoneNumber { get; set; }
        /// <summary>
        /// Xác định là số chính
        /// </summary>
        public int IsPrimary { get; set; }
        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }
        /// <summary>
        /// Ngày giờ tạo
        /// </summary>
        public DateTime? Created { get; set; }
        /// <summary>
        /// Người tạo
        /// </summary>
        public string CreatedUser { get; set; }
        /// <summary>
        /// Ngày giờ cập nhật gần nhất
        /// </summary>
        public DateTime? Updated { get; set; }
        /// <summary>
        /// Người cập nhật gần nhất
        /// </summary>
        public string UpdatedUser { get; set; }
        /// <summary>
        /// Module tạo
        /// </summary>
        public string CreatedModule { get; set; }
        /// <summary>
        /// Trường dùng để đánh index (không set value)
        /// </summary>
        [NotMapped]
        public int ExtendKey { get; set; }
    }
}
