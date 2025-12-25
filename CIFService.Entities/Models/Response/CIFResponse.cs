using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
    public class CIFResponse : BaseResponse
    {
        public CustomerProfile profile { get; set; }
        public List<CustomerFile> files { get; set; }
        public List<CustomerBank> banks { get; set; }
        public List<Company> companies { get; set; }
        public List<CustomerContact> contacts { get; set; }
        public List<CustomerIdentify> identifies { get; set; }
    }
}
