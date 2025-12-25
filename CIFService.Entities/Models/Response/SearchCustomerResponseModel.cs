using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
  public  class SearchCustomerResponseModel
    {
        public string CifCode { get; set; }
        public string CustomerName { get; set; }
        public string IdentifierType { get; set; }
        public string IdentifierNo { get; set; }
        public string VirtualBankAccount { get; set; }
        public string BankCode { get; set; }
        public string CustomerPhone { get; set; }
    }
}
