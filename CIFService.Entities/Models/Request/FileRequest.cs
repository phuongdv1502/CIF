using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Request
{
    public class FileRequest
    {
        public string CifCode { get; set; }
        public List<CustomerFile> Files { get; set; }
    }
}
