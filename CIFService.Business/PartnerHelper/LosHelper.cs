using CIFService.Business.PartnerHelper.Model;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CIFService.Business.PartnerHelper
{
    public class LosHelper : ILosHelper
    {
        readonly IHttpContextAccessor _httpContextAccessor;
        public LosHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> SendLOS(RequestPartnerModel partnerModel)
        {
            await GetResponsePartnerStore(partnerModel);
            return true;
        }

        public async Task<T> SendLOS<T>(RequestPartnerModel partnerModel, Action<T> action = null) where T : class
        {
            var response = await GetResponsePartnerStore(partnerModel);
            if (!string.IsNullOrEmpty(response.Content))
            {
                var content = JsonConvert.DeserializeObject<T>(response.Content);

                if (action != null)
                {
                    action(content);
                }
                return content;
            }
            return null;
        }
        public async Task<IRestResponse> GetResponsePartnerStore(RequestPartnerModel partnerModel)
        {
            try
            {
                partnerModel.Partner = "LOS";
                partnerModel.Token = GetTokenLOS();
                return await SendToPartner(partnerModel);
            }
            catch (PartnerException ex)
            {
                throw ex;
            }
        }
        private async Task<IRestResponse> SendToPartner(RequestPartnerModel partnerModel, bool isWriteLog = false)
        {
            if (partnerModel == null) throw new ArgumentException("Giá trị đầu vào là bắt buộc!");

            var response = RestApiManager.Send(partnerModel.Url,
                partnerModel.HttpMethod,
                requestHeader: partnerModel.Token,
                partnerModel.RequestParameters,
                partnerModel.ParameterType,
                partnerModel.RequestBody,
                "Los"
        );

            #region Ghi log transaction

            string request = null;

            if (partnerModel.RequestParameters != null && partnerModel.RequestBody == null)
            {
                request = JsonConvert.SerializeObject(partnerModel.RequestParameters);
            }
            else if (partnerModel.RequestBody != null && partnerModel.RequestParameters == null)
            {
                request = JsonConvert.SerializeObject(partnerModel.RequestBody);
            }
            else if (partnerModel.RequestBody != null && partnerModel.RequestParameters != null)
            {
                request =
                    $"parameter: {JsonConvert.SerializeObject(partnerModel.RequestParameters)} | body: {JsonConvert.SerializeObject(partnerModel.RequestBody)}";
            }

            #endregion

            if (!response.IsSuccessful)
            {
                //_log.Error($"PartnerError: ({partnerModel.TransactionCode}) " + Environment.NewLine + JsonConvert.SerializeObject(logEntity, Formatting.None));

                string messError = $"Đã có lỗi xảy ra ({response.StatusCode}) ({partnerModel.PartnerTransactionCode})";
                throw new PartnerException(
                    messError,
                    //$"Đã có lỗi xảy ra khi gọi tới hệ thống {partnerModel.Partner.GetDescription()} ({response.StatusCode}) ({partnerModel.TransactionCode})",
                    partnerModel.Partner, response);
            }

            return response;
        }
        private IEnumerable<RequestInput> GetTokenLOS()
        {
            var token = "";
            if (_httpContextAccessor.HttpContext != null)
            {
                token = _httpContextAccessor.HttpContext.Request.Headers.FirstOrDefault(h => h.Key == "Authorization")
                    .Value.ToString();
            }

            //var tokenValue = _cache.Get<string>("SSOAccessToken");

            //if (tokenValue == null)
            //{
            //    AuthenResponseModel ssoAuthenModel = GetSSOAccessToken();
            //    token = "Bearer " + ssoAuthenModel.AccessToken;

            //    _cache.Set("SSOAccessToken", ssoAuthenModel.AccessToken, 30);
            //}
            //else
            //{
            //    token = "Bearer " + tokenValue;
            //}

            RequestInput requestInput = new RequestInput
            {
                Name = "Authorization",
                Value = token
            };

            return new List<RequestInput>
            {
                requestInput
            };
        }
    }
}
