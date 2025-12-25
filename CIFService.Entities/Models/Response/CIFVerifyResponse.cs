using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
    public class CIFVerifyResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string CifCode { get; set; }
    }
}
