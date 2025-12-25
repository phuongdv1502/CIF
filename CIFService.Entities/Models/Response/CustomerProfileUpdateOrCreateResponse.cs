using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
    public class CustomerProfileUpdateOrCreateResponse
    {
        public string Action { get; set; }
        public string CIFCODE { get; set; }
        public int? CompanyId { get; set; }
    }
}
