using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Business.PartnerHelper.Model
{
    public class PartnerException : Exception
    {
        private IRestResponse _response;

        public PartnerException(string message, string partner, IRestResponse response) : base(message)
        {
            Partner = partner;
            _response = response;
        }

        public string Partner { get; set; } = "LOS";

        public IRestResponse Response { get { return _response; } }
    }
}
