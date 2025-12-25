using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
    public class BaseResponse
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string ResponseDetail { get; set; }
        public string ReferenceId { get; set; }
        public string TransactionRef { get; set; }
    }
}
