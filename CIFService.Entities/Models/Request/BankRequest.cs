using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Request
{
    public class BankRequest
    {
        public string CifCode { get; set; }
        public List<CustomerBank> Banks { get; set; }
    }
}
