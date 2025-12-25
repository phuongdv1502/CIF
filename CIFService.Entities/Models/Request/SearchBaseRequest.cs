using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Request
{
    /// <summary>Yêu cầu chung</summary>
    public class SearchBaseRequest
    {
        /// <summary>Từ khóa tìm kiếm:  </summary>
        public string KeyWord { get; set; }

        /// <summary>Từ ngày: dd/MM/yyyy</summary>
        public string FromDate { get; set; }

        /// <summary>Đến ngày: dd/MM/yyyy</summary>
        public string ToDate { get; set; }

    }
}
