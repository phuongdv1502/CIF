using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Common
{
    public class AppSettings
    {
        public string Secret { get; set; }
        public int MinuteExpiredToken { get; set; }
        public bool IsProduction { get; set; }
        public string UploadPath { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string ELASTIC_SEARCH_URL { get; set; }
        public string ELASTIC_SEARCH_USERNAME { get; set; }
        public string ELASTIC_SEARCH_PASS { get; set; }
        public int ELASTIC_USING { get; set; } = 0;
    }
}
