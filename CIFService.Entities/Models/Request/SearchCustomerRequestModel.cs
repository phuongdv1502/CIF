using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Request
{
    public class SearchCustomerRequestModel
    {
        public string keyWord { get; set; }

    }

    public class SearchCustomerMobileRequest
    {
        public string Phone { get; set; }
        public string IdentifierCode { get; set; }
    }
    public class SearchCustomerMobileResponse
    {
        public List<SearchCustomerMobileItem> Item { get; set; }
    }

    public class SearchCustomerMobileItem
    {
        public string CifCode { get; set; }
        public string Name { get; set; }
        public DateTime Birthday { get; set; }
        public string Phone { get; set; }
        public string IdentifierType { get; set; }
        public string IdentifierNo { get; set; }
    }
}
