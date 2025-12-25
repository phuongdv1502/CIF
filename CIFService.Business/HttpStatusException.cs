using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CIFService.Business
{
    public class HttpStatusException : Exception
    {
        public int StatusCode { get; private set; }

        public HttpStatusException(string msg, int statusCode = 501) : base(msg)
        {
            StatusCode = statusCode;
        }
    }
}
