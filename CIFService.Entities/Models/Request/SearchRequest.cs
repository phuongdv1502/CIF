using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Request
{
    public class SearchRequest
    {
        /// <summary>
        /// Số định danh của KH (CMND, CCCD, GPLX, PASSPORT, DKKD, OTHERS)
        /// </summary>
        public string IdentifyCode { get; set; }
        /// <summary>
        /// Loại giấy tờ định danh
        /// </summary>
        public string IdentifyType { get; set; } = "0";
        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; }
        /// <summary>
        /// Ngày, tháng, năm sinh
        /// </summary>
        public string Birthday { get; set; }
        /// <summary>
        /// Số tài khoản ngân hàng 
        /// </summary>
        public string Account { get; set; }
        /// <summary>
        /// Loại khách hàng (01: Cá nhân , 02: Doanh nghiệp) 
        /// </summary>
        public string ClientType { get; set; }
        /// <summary>
        /// Số điện thoại 
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// Mã CIF 
        /// </summary>
        public string CifCode { get; set; }
    }
}
