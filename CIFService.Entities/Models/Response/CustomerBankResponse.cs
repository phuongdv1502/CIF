using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
    public class CustomerBankResponse
    {
        /// <summary>Mã CIF</summary>
        public string CifCode { get; set; }
        /// <summary>Tên khách hàng</summary>
        public string Name { get; set; }
        /// <summary>Số điện thoại</summary>
        public string Phone { get; set; }
        /// <summary>Zalo</summary>
        public string Zalo { get; set; }
        /// <summary>Ngân hàng</summary>
        public List<CustomerBank> CustomerBanks { get; set; }
    }
}
