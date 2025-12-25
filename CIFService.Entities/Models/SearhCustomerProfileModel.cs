using CIFService.Entities.Models.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models
{
    public class SearhCustomerProfileModel : SearchBaseRequest
    {
        /// <summary>Mã định danh:  CMND, CCCD, Hộ chiếu, GPLX, </summary>
        public string IdentityCode { get; set; }
    }
}
