using CIFService.Business.IBusiness;
using CIFService.Business.PartnerHelper;
using CIFService.Business.PartnerHelper.Model;
using CIFService.Entities.Models.Request;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CIFService.Business.Business
{
    public class LOSBusiness : ILOSBusiness
    {
        private readonly IConfiguration _configuration;
        private readonly ILosHelper _losHelper;
        public LOSBusiness(IConfiguration configuration,ILosHelper losHelper)
        {
            _configuration = configuration;
            _losHelper = losHelper;
        }
        public async Task<bool> UpdateProfileToLos(SyncCifUpdateCustomerRequestModel request)
        {
            string url = _configuration.GetSection("LOS:Url").Value;
            url += "Customer/SyncCifUpdateCustomer";
            string bodyContent = JsonConvert.SerializeObject(request);
            RequestBody requestBody = new RequestBody("application/json", "", bodyContent);
            var partnerModel = new RequestPartnerModel()
            {
                Action = "UpdateLoanProductToDbLOS",
                Url = url,
                HttpMethod = Method.POST,
                ParameterType = ParameterType.QueryString,
                RequestBody= requestBody
            };
            
            var result = await _losHelper.SendLOS(partnerModel);
            return result;
        }
    }
}
