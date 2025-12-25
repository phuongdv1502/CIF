using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Business.PartnerHelper.Model
{
    public class RequestPartnerModel
    {
        public string Url { get; set; }

        public Method HttpMethod { get; set; }

        public IEnumerable<RequestInput> RequestParameters { get; set; }

        public ParameterType ParameterType { get; set; } = ParameterType.QueryString;

        public RequestBody RequestBody { get; set; }

        public string PartnerTransactionCode { get; set; }

        public string Partner { get; set; } = "LOS";

        public IEnumerable<RequestInput> Token { get; set; }

        public string Action { get; set; }

    }
   
}
