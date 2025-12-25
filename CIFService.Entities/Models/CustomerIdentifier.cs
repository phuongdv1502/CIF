namespace CIFService.Entities
{
    using CIFService.Entities.Audit;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("CustomerIdentifier")]
    public partial class CustomerIdentifier
    {
        public int ID { get; set; }
        public int CustomerID { get; set; }
        /// <summary>
        /// Loại giấy tờ định danh
        /// </summary>
        public string IDType { get; set; }
        /// <summary>
        /// Số giấy tờ định danh
        /// </summary>
        public string IDNumber { get; set; }
        /// <summary>
        /// Ngày cấp
        /// </summary>
        public DateTime? IssueDate { get; set; }
        /// <summary>
        /// Đơn vị cấp
        /// </summary>
        public string IssueOrganization { get; set; }
        /// <summary>
        /// Nơi cấp
        /// </summary>
        public string IssuePlace { get; set; }
        /// <summary>
        /// Tỉnh/Thành Phố
        /// </summary>
        public string Province { get; set; }
        /// <summary>
        /// Quận/ Huyện
        /// </summary>
        public string District { get; set; }
        /// <summary>
        /// Phường/Xã
        /// </summary>
        public string Ward { get; set; }
        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// Trạng thái
        /// </summary>
        public int Status { get; set; }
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
