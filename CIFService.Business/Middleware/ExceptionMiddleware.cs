using CIFService.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Net;
using System.Threading.Tasks;

namespace CIFService.Business.Middleware
{
    /// <summary>
    /// Lớp log exeption toàn bộ các request trong API
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly AppSettings _appSettings;
        private static readonly ILogger _log = Log.ForContext<ExceptionMiddleware>();

        /// <summary>
        /// Khởi tạo
        /// </summary>
        /// <param name="next"></param>
        /// <param name="appSettings"></param>
        public ExceptionMiddleware(RequestDelegate next, IOptions<AppSettings> appSettings)//, Logging log)
        {
            _next = next;
            _appSettings = appSettings.Value;
        }

        /// <summary>
        /// Hàm được gọi xử lý trước, khi mỗi request đến API
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                string mess = GetMessageFromExeption(ex);
                await Logging.LogRequestError(httpContext, mess, _appSettings);
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception error)
        {
            string key = $"({DateTime.Now.ToString("ddMMyyyyHHmmss")}_{Guid.NewGuid()})";
            string dataLog = $"ErrorLog: {key} " + error.Message + Environment.NewLine;
            dataLog += "Chi tiết: " + error.StackTrace;
            _log.Error(error, dataLog);

            var code = 500;
            var message = $"Đã xảy ra lỗi trong quá trình xử lý {key}";
            switch (error)
            {
                case UnauthorizedAccessException _:
                    code = (int)HttpStatusCode.Unauthorized;
                    message = error.Message;
                    break;
                case HttpStatusException exception:
                    code = exception.StatusCode;
                    message = exception.Message;
                    break;
                    //case PartnerException exception:
                    //    //code = (int)exception.Response.StatusCode;
                    //    message = exception.Message;
                    //    break;
            }

            context.Response.ContentType = "text/plain";
            context.Response.StatusCode = code;
            return context.Response.WriteAsync(message);
        }

        private string GetMessageFromExeption(Exception ex)
        {
            string mess = ex.Message;
            if(ex.InnerException != null)
            {
                mess += " \n" + GetMessageFromExeption(ex.InnerException);
            }
            return mess;
        }
    }
}
