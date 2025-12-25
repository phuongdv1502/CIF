using Nest;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIFService.Common.ElasticSearch
{
    [ElasticsearchType(IdProperty = nameof(ID))]
    public class ElasticSearch_Log
    {
        [Key]
        public string ID { get; set; }
        public string LogType { get; set; }
        public string LogCode { get; set; }
        public string LogMessage { get; set; }
        public string Application { get; set; }
        public DateTime Created { get; set; }

    }

    [ElasticsearchType(IdProperty = nameof(ID))]
    public class ElasticSearch_LogRequestError
    {
        [Key]
        public string ID { get; set; }
        public string Header { get; set; }
        public string Body { get; set; }
        public string Message { get; set; }
        public string CreatedUser { get; set; }
        public string Application { get; set; }
        public DateTime Created { get; set; }
    }
}
