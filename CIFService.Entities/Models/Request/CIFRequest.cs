using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Request
{
    /// <summary>Yêu cầu khai báo cif tổng thể</summary>
    public class CIFRequest:BaseRequest
    {
        /// <summary>Thông tin khách hàng và nhân thân</summary>
        public CustomerProfileRequestModel profile { get; set; }

        /// <summary>Thông tin về hồ sơ lưu trữ file</summary>
        public List<CustomerFile> files { get; set; }

        /// <summary>Thông tin về ngân hàng</summary>
        public List<CustomerBank> banks { get; set; }

        /// <summary>Thông tin về công ty ( khách hàng công ty)</summary>
        public List<Company> companies { get; set; }

        /// <summary>Thông tin liên hệ</summary>
        public List<CustomerContact> contacts { get; set; }

        //public List<CustomerIdentify> identifies { get; set; }
        public List< Region> Ward { get; set; }
        public List<Region> District { get; set; }
        public List<Region> Province { get; set; }
    }
    public class Region
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
