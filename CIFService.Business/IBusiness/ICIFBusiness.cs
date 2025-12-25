using CIFService.Entities.Models;
using CIFService.Entities.Models.Request;
using CIFService.Entities.Models.Response;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CIFService.Business.IBusiness
{
    public interface ICIFBusiness
    {
        public CIFResponse GetByCifCode(string cifCode);
        public CIFResponse Filter(string cifCode, string identifyCode, string identifyType, string customerName, string birthday);
        public CustomerProfileUpdateOrCreateResponse Add(CIFRequest item);
        public CustomerProfileUpdateOrCreateResponse Update(CIFRequest item);
        public CustomerProfileUpdateOrCreateResponse UpdateOrCreate(CIFRequest item);
        public IEnumerable<CIFHistoryResponse> History(string cifCode);
        Task<List<SearchCustomerResponseModel>> SearchCustomerMultiKey(SearchCustomerRequestModel request);
        public IEnumerable<CustomerProfileResponse> Search(string identifyCode, string identifyType, string CustomerName, string Birthday, string Account, string ClientType, string phone, string cifCode);

        GetByTokenCifCodeResponseModel GetByTokenCifCode(string cifCode);

        Task<IEnumerable<SearchCustomerMobileItem>> SearchCustomerMobile(SearchCustomerMobileRequest request);
        Task<SearchPrimaryPhoneByCifCodeModel> SearchPrimaryPhoneByCifCode(string cifCode);

        CIFVerifyResponse CifVerifyUpdateOrCreate(VerifyModel request);
        Task<List<CifIntoCCMResponseModel>> GetListCustomerByTime(List<string> lstCif);

    }
}
