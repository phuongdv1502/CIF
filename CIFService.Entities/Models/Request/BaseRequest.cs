using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Request
{
    /// <summary>Yêu cầu chung</summary>
    public class BaseRequest
    {
        /// <summary>Mã yêu cầu : là duy nhất : yyyyMMddHHmmsstttXXX ( XXX là mã ngẫu nhiên) </summary>
        public string RequestId { get; set; }

        /// <summary>Mã nhân viên giao dịch</summary>
        public string CashierCode { get; set; }

        /// <summary>Thời gian thực hiện : yyyyMMddHHmmss</summary>
        public string RequestTime { get; set; }

        /// <summary>Điểm giao dịch</summary>
        public string LocationCode { get; set; }

        /// <summary>Module tương tác: CIF</summary>
        public string ModuleCode { get; set; }
    }
}
