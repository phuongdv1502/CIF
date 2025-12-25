using CIFService.Common.ElasticSearch;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace CIFService.Common
{
    public class Logging
    {
        public static readonly ILog APILogger = LogManager.GetLogger("APILogger");
        public static readonly ILog CustomerLogger = LogManager.GetLogger("CustomerLogger");

        private readonly IOptions<AppSettings> _appSetting;

        public Logging(IOptions<AppSettings> appSetting)
        {
            _appSetting = appSetting;
        }

        public async void Log(LogElasticType type, string code, string message)
        {
            switch (type.Value)
            {
                case "DEBUG":
                    APILogger.Debug(message);
                    break;
                case "WARNING":
                    APILogger.Warn(message);
                    break;
                case "ERROR":
                    APILogger.Error(message);
                    break;
                default:
                    APILogger.Info(message);
                    break;
            }

            if (_appSetting.Value.ELASTIC_USING == 1)
            {
                var elastic = new ElasticSearch_Client<ElasticSearch_Log>(_appSetting.Value.ELASTIC_SEARCH_URL, _appSetting.Value.ELASTIC_SEARCH_USERNAME, _appSetting.Value.ELASTIC_SEARCH_PASS);
                List<ElasticSearch_Log> lstLog = new List<ElasticSearch_Log>() {
                    new ElasticSearch_Log
                    {
                        ID = Guid.NewGuid().ToString(),
                        LogCode = code,
                        LogType = type.Value,
                        LogMessage = message,
                        Application = System.Reflection.Assembly.GetEntryAssembly().GetName().Name,
                        Created = DateTime.Now

                    }
                };
                try
                {
                    await elastic.InsertMulti(lstLog);

                }
                catch (Exception ex)
                {

                }
            }

        }

        public static async void LogStatic(LogElasticType type, string code, string message, AppSettings settings)
        {
            switch (type.Value)
            {
                case "DEBUG":
                    APILogger.Debug(message);
                    break;
                case "WARNING":
                    APILogger.Warn(message);
                    break;
                case "ERROR":
                    APILogger.Error(message);
                    break;
                default:
                    APILogger.Info(message);
                    break;
            }

            if (settings.ELASTIC_USING == 1)
            {
                var elastic = new ElasticSearch_Client<ElasticSearch_Log>(settings.ELASTIC_SEARCH_URL, settings.ELASTIC_SEARCH_USERNAME, settings.ELASTIC_SEARCH_PASS);
                List<ElasticSearch_Log> lstLog = new List<ElasticSearch_Log>() {
                    new ElasticSearch_Log
                    {
                        ID = Guid.NewGuid().ToString(),
                        LogCode = code,
                        LogType = type.Value,
                        LogMessage = message,
                        Application = System.Reflection.Assembly.GetEntryAssembly().GetName().Name,
                        Created = DateTime.Now
                    }
                };
                await elastic.InsertMulti(lstLog);
            }

        }

        public static async Task LogRequestError(HttpContext httpContext, string message, AppSettings settings)
        {
            APILogger.Error(message);

            if (settings.ELASTIC_USING == 1)
            {
                var requestBody = string.Empty;
                httpContext.Request.EnableBuffering();
                using (var reader = new StreamReader(httpContext.Request.Body))
                {
                    requestBody = await reader.ReadToEndAsync();
                    httpContext.Request.Body.Seek(0, SeekOrigin.Begin);
                    requestBody = await reader.ReadToEndAsync();
                }

                var pathUrl = string.Format("{0}://{1}{2}{3}", httpContext.Request.Scheme, httpContext.Request.Host, httpContext.Request.Path, httpContext.Request.QueryString);
                var logError = new ElasticSearch_LogRequestError
                {
                    ID = Guid.NewGuid().ToString(),
                    Header = $"REQUEST HttpMethod: {httpContext.Request.Method}, Path: {pathUrl}, Content-Type: {httpContext.Request.ContentType}",
                    Body = requestBody,
                    CreatedUser = httpContext.User.Identity.Name,
                    Message = message,
                    Application = System.Reflection.Assembly.GetEntryAssembly().GetName().Name,
                    Created = DateTime.Now
                };

                var elastic = new ElasticSearch_Client<ElasticSearch_LogRequestError>(settings.ELASTIC_SEARCH_URL, settings.ELASTIC_SEARCH_USERNAME, settings.ELASTIC_SEARCH_PASS);
                List<ElasticSearch_LogRequestError> lstLog = new List<ElasticSearch_LogRequestError>();
                lstLog.Add(logError);
                await elastic.InsertMulti(lstLog);
            }
        }
    }
}
