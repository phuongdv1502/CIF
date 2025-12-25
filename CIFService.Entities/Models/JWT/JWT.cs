using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Entities.Models.JWT
{
    public class Header
    {
        public string alg { get; set; }
        public string kid { get; set; }
    }

    public class Payload
    {
        public int exp { get; set; }
        [JsonProperty(PropertyName = "cognito:username")]
        public string username { get; set; }
        [JsonProperty("username")]
        private string username2 { set { username = value; } }
        [JsonProperty(PropertyName = "name")]
        public string fullname { get; set; }
        [JsonProperty("fullname")]
        private string fullname2 { set { fullname = value; } }
        [JsonProperty(PropertyName = "custom:employee_code")]
        public string employeeCode { get; set; }
        [JsonProperty("employeeCode")]
        private string employeeCode2 { set { employeeCode = value; } }

        public string accesstoken { get; set; }
        public string tokenDevice { get; set; } //token thiết bị login để gửi message FCM

        public string refreshtoken { get; set; }
    }
}
