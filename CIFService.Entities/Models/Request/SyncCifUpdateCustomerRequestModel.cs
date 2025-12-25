using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CIFService.Entities.Models.Request
{
    public class SyncCifUpdateCustomerRequestModel
    {
        [JsonProperty(PropertyName = "CreatedUserName")]
        public string CreatedUserName { get; set; }
        [JsonProperty(PropertyName = "CreatedFullName")]
        public string CreatedFullName { get; set; }
        [JsonProperty(PropertyName = "ShopCode")]
        public string ShopCode { get; set; }
        [JsonProperty(PropertyName = "ShopName")]
        public string ShopName { get; set; }
        [JsonProperty(PropertyName = "Cifcode")]
        public string Cifcode { get; set; }
        [JsonProperty(PropertyName = "CustomerName")]
        public string CustomerName { get; set; }
        [JsonProperty(PropertyName = "Birthday")]
        public long? Birthday { get; set; }
        [JsonProperty(PropertyName = "Phone")]
        public string Phone { get; set; }
        [JsonProperty(PropertyName = "IdentifierTypes")]
        public List<IdentifierTypeObj> IdentifierTypes { get; set; }
        [JsonProperty(PropertyName = "Bank")]
        public List<BankToLost> Bank { get; set; }
    }
    public class IdentifierTypeObj
    {
        [JsonProperty(PropertyName = "IdentifierTypeCode")]
        public string IdentifierTypeCode { get; set; }
        [JsonProperty(PropertyName = "IdentifierNo")]
        public string IdentifierNo { get; set; }
        [JsonProperty(PropertyName = "Date")]
        public long? Date { get; set; }
        [JsonProperty(PropertyName = "Place")]
        public string Place { get; set; }
        [JsonProperty(PropertyName = "ProvinceCode")]
        public string ProvinceCode { get; set; } = "";
        [JsonProperty(PropertyName = "ProvinceName")]
        public string ProvinceName { get; set; } = "";
        [JsonProperty(PropertyName = "DistrictCode")]
        public string DistrictCode { get; set; }
        [JsonProperty(PropertyName = "DistrictName")]
        public string DistrictName { get; set; } = "";
        [JsonProperty(PropertyName = "WardCode")]
        public string WardCode { get; set; }
        [JsonProperty(PropertyName = "WardName")]
        public string WardName { get; set; } = "";
    }
    public class BankToLost
    {
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public string BankCode { get; set; }
        public int? AccountType { get; set; }
    }
}
