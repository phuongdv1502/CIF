using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
    public class CIFHistoryResponse
    {
        public CustomerProfileLog profile { get; set; }
        public List<CustomerFileLog> files { get; set; }
        public List<CustomerBankLog> banks { get; set; }
        public List<CompanyLog> companies { get; set; }
        public List<CustomerContactLog> contacts { get; set; }
    }
}
