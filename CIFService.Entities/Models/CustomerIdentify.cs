using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CIFService.Entities.Models
{
    [Table("CustomerIdentify")]
    public class CustomerIdentify
    {
        /// <summary>ID tự tăng</summary>
        public int ID { get; set; }
        /// <summary>ID Khách hàng</summary>
        public Nullable<int> CustomerID { get; set; }
        public String Code { get; set; }
        public String Value { get; set; }
        public String IssuedBy { get; set; }
        public Nullable<System.DateTime> DateRange { get; set; }
        public Nullable<int> IsDefault { get; set; }
        public Nullable<int> Status { get; set; }
        /// <summary>Ngày tạo</summary>
        public Nullable<System.DateTime> Created { get; set; }
        /// <summary>Người tạo</summary>
        public Nullable<int> CreatedBy { get; set; }
        /// <summary>Ngày cập nhật</summary>
        public Nullable<System.DateTime> Updated { get; set; }
        /// <summary>Người cập nhật</summary>
        public Nullable<int> UpdatedBy { get; set; }
    }
}
