using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CIFService.Common.ElasticSearch
{
    public static class ElasticSearch_Constant
    {
        public enum INDEX_DB
        {
            CIFLOG = 2
        }

        public enum TYPE_TABLE
        {
            CIFLOG = 1,
            CIFLOGREQUESTERROR = 2,
        }
    }

    public class LogElasticType
    {
        private LogElasticType(string value) { Value = value; }

        public string Value { get; set; }

        public static LogElasticType Trace { get { return new LogElasticType("TRACE"); } }
        public static LogElasticType Debug { get { return new LogElasticType("DEBUG"); } }
        public static LogElasticType Info { get { return new LogElasticType("INFO"); } }
        public static LogElasticType Warning { get { return new LogElasticType("WARNING"); } }
        public static LogElasticType Error { get { return new LogElasticType("ERROR"); } }
    }
}