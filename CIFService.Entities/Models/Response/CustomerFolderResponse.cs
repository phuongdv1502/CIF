using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.Response
{
    public class CustomerFolderResponse
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? NameEn { get; set; }
        public string? ParentCode { get; set; }
        public int? Type { get; set; }
        public int? Status { get; set; }
        public int? Order { get; set; }
        public string? CustomerType { get; set; }
        public string? PawnImageName { get; set; }
        public string? PawnImagePath { get; set; }
        public List<CustomerFolderResponse> SubFolder { get; set; } = new List<CustomerFolderResponse>();
    }
}
