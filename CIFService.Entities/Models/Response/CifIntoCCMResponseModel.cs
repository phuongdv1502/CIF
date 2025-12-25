using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
   public class CifIntoCCMResponseModel
    {
        public string CifCode { get; set; }
        public string Phone { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string Name { get; set; }
        public string Zalo { get; set; }
        public int? Status { get; set; }
        //public List<CustomerBank> CustomerBank { get; set; }
    }
    public class Customer
    {
        public string CifCode { get; set; }
        public string Phone { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string Name { get; set; }
        public string Zalo { get; set; }
    }
}
