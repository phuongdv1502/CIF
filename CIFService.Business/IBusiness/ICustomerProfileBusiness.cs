using CIFService.Entities;
using CIFService.Entities.Models;
using CIFService.Entities.Models.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Business
{
    public interface ICustomerProfileBusiness
    {
        public bool Add(out string CIFCODE, CustomerProfile item);
        public bool Update(CustomerProfile item);
        public bool Delete(long id);
        public CustomerProfile Get(long id);
        public CustomerProfile GetByCifCode(string cifCode);
        public List<CustomerProfileCifCodeResponse> GetByPhone(string phone);
        public IEnumerable<CustomerProfile> GetAll();
        public IEnumerable<CustomerProfile> GetPaging(out int totalPage, SearhCustomerProfileModel conditionsSearch, string orderby = "", int currentPage = 1, int pageSize = 50);
        public IEnumerable<CustomerProfile> Search(out int totalPage, string identifyCode, string identifyType, string CustomerName, string Birthday, string ContactCode, string Account, int currentPage = 1, int pageSize = 50);
        public IEnumerable<CustomerProfile> GetByIdentity(string identity);
        public IEnumerable<CustomerProfileResponse> GetByIdentity(string identifyCode, string identifyType, string CustomerName, string Birthday, string ContactCode, string Account, string ClientType);
        public IEnumerable<CustomerProfileResponse> Filter(string cifCode, string identifyCode, string identifyType, string customerName, string birthday);
        public IEnumerable<CustomerProfileResponse> FilterV2(string keyword, string customerName, string birthday);
    }
}
