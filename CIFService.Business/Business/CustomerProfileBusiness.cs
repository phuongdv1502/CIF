using CIFService.Common;
using CIFService.Common.ElasticSearch;
using CIFService.Common.SendMail.Model;
using CIFService.Entities;
using CIFService.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using CIFService.Common.Utils;
using CIFService.Entities.Models;
using System.Globalization;
using CIFService.Entities.Models.Response;
using static CIFService.Common.Utils.EnumHelper;

namespace CIFService.Business
{
    public class CustomerProfileBusiness : ICustomerProfileBusiness
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Logging _log;
        //private readonly IConnectionMultiplexer _multiplexer;
        //private readonly IDistributedCache _distributedCache;
        //private readonly IConfiguration _configuration;

        //public CustomerProfileBusiness(IUnitOfWork unitOfWork, IConnectionMultiplexer multiplexer, IDistributedCache distributedCache, IConfiguration configuration)
        public CustomerProfileBusiness(IUnitOfWork unitOfWork, Logging log)
        {
            _unitOfWork = unitOfWork;
            _log = log;
            //_multiplexer = multiplexer;
            //_distributedCache = distributedCache;
            //_configuration = configuration;
        }

        public bool Add(out string CIFCODE, CustomerProfile item)
        {
            CIFCODE = "";
            if (item != null)
            {
                item.Created = DateTime.Now;
                item.CIFCODE = Utils.GenCifCode(item.Created?.Year + "");
                var ret = _unitOfWork.GetRepository<CustomerProfile>().Add(item);

                //Call this method for comit change to database
                _unitOfWork.Complete();

                //delete all cache 
                //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerProfile");
                CIFCODE = item.CIFCODE;
            }
            return true;
        }
        public bool Update(CustomerProfile item)
        {
            var ret = _unitOfWork.GetRepository<CustomerProfile>().Update(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerBank");

            return true;
        }
        public bool Delete(long id)
        {
            var ret = _unitOfWork.GetRepository<CustomerProfile>().Delete(id);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerBank");

            return true;
        }
        public CustomerProfile Get(long id)
        {
            var item = _unitOfWork.GetRepository<CustomerProfile>().Get(id);
            return item;
        }
        public CustomerProfile GetByCifCode(string cifCode)
        {
            var item = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.CIFCODE == cifCode && c.Status == 1).FirstOrDefault();
            return item;
        }
        public List<CustomerProfileCifCodeResponse> GetByPhone(string phone)
        {
            phone = phone.Trim();
            List<CustomerProfileCifCodeResponse> listCifCode = new List<CustomerProfileCifCodeResponse>();
            var items = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.Phone.StartsWith(phone) && c.Status == 1).ToList();
            foreach (var item in items)
            {
                var phoneArr = String.Join(",", item.Phone);
                string[] splitPhone = phoneArr.Split(";");
                if (splitPhone[0].ToString() == phone)
                {
                    CustomerProfileCifCodeResponse cifCode = new CustomerProfileCifCodeResponse();
                    cifCode.CIFCODE = item.CIFCODE;
                    cifCode.Phone = item.Phone;
                    listCifCode.Add(cifCode);
                }
            }
            return listCifCode;
        }

        public IEnumerable<CustomerProfile> GetAll()
        {
            var items = _unitOfWork.GetRepository<CustomerProfile>().Query(x => 1 == 1);
            return items.ToList();
        }
        public IEnumerable<CustomerProfile> GetPaging(out int totalPage, SearhCustomerProfileModel conditionsSearch, string orderby = "", int currentPage = 1, int pageSize = 50)
        {
            totalPage = 0;
            currentPage = currentPage <= 0 ? 1 : currentPage;
            pageSize = pageSize <= 0 ? 50 : pageSize;
            string conditions = "";
            if (!string.IsNullOrEmpty(conditionsSearch.KeyWord))
            {
                conditions += " AND cp.Name like '" + conditionsSearch.KeyWord + "' ";
            }
            if (!string.IsNullOrEmpty(conditionsSearch.FromDate) && conditionsSearch.FromDate.Contains("/"))
            {
                conditions += " AND cp.Created >= '" + DateTime.ParseExact(conditionsSearch.FromDate, "dd/MM/yyyy", CultureInfo.CurrentCulture).ToString("yyyy-MM-dd") + "' ";
            }
            if (!string.IsNullOrEmpty(conditionsSearch.ToDate) && conditionsSearch.ToDate.Contains("/"))
            {
                conditions += " AND cp.Created <= '" + DateTime.ParseExact(conditionsSearch.ToDate, "dd/MM/yyyy", CultureInfo.CurrentCulture).ToString("yyyy-MM-dd") + "' ";
            }
            if (!string.IsNullOrEmpty(conditionsSearch.IdentityCode))
            {
                conditions += " AND (cp.IDNumber = '" + conditionsSearch.IdentityCode + "' OR cp.CMND = '" + conditionsSearch.IdentityCode + "' OR cp.Passport = '" + conditionsSearch.IdentityCode + "' OR cp.GPLX = '" + conditionsSearch.IdentityCode + "' OR cp.OtherId = '" + conditionsSearch.IdentityCode + "' )";
            }
            var items = _unitOfWork.GetRepository<CustomerProfile>().GetPaging(out totalPage, conditions, orderby, currentPage, pageSize);
            _log.Log(LogElasticType.Info, string.Empty, "Lấy dl ok");
            return items.ToList();
        }
        public IEnumerable<CustomerProfile> Search(out int totalPage, string identifyCode, string identifyType, string CustomerName, string Birthday, string ContactCode, string Account, int currentPage = 1, int pageSize = 50)
        {
            totalPage = 0;
            currentPage = currentPage <= 0 ? 1 : currentPage;
            pageSize = pageSize <= 0 ? 50 : pageSize;

            var items = _unitOfWork.GetRepository<CustomerProfile>().Search(identifyCode, identifyType, CustomerName, Birthday, ContactCode, Account);
            items.Skip((currentPage - 1) * pageSize).Take(pageSize);
            _log.Log(LogElasticType.Info, string.Empty, "Lấy dl ok");
            return items.ToList();
        }

        public IEnumerable<CustomerProfile> GetByIdentity(string identity)
        {
            var items = _unitOfWork.GetRepository<CustomerProfile>().GetByIdentity(identity);
            return items.ToList();
        }

        public IEnumerable<CustomerProfileResponse> GetByIdentity(string identifyCode, string identifyType, string CustomerName, string Birthday, string ContactCode, string Account, string ClientType)
        {
            var items = _unitOfWork.GetRepository<CustomerProfileResponse>().GetByIdentityAndName(identifyCode, identifyType, CustomerName, Birthday, ContactCode, Account, ClientType);
            _log.Log(LogElasticType.Info, string.Empty, "Lấy dl ok");
            items = items.ToList();
            foreach (var itemFolder in items)
            {
                if (itemFolder.CompanyID != null)
                {
                    var company = _unitOfWork.GetRepository<Company>().Query(c => c.ID == (int)itemFolder.CompanyID).ToList();
                    itemFolder.Companies = company;
                }
                // get list customerFile
                itemFolder.CustomerFiles = new List<CustomerFile>();
                itemFolder.CustomerBanks = new List<CustomerBank>();
                var customerBanks = _unitOfWork.GetRepository<CustomerBank>().Query(x => x.CustomerID == itemFolder.ID && x.Status == (int)EStatus.Activated).OrderByDescending(x => x.AccountType).ToList();
                var customerFiles = _unitOfWork.GetRepository<CustomerFile>().Query(c => c.CustomerID == itemFolder.ID && c.Status == (int)EStatus.Activated).OrderByDescending(x => x.Created).ToList();
                itemFolder.CustomerFiles.AddRange(customerFiles);
                itemFolder.CustomerBanks.AddRange(customerBanks);
            }
            return (IEnumerable<CustomerProfileResponse>)items;
        }
        public IEnumerable<CustomerProfileResponse> Filter(string cifCode, string identifyCode, string identifyType, string customerName, string birthday)
        {
            var items = _unitOfWork.GetRepository<CustomerProfileResponse>().FilterProfile(cifCode, identifyCode, identifyType, customerName, birthday);
            _log.Log(LogElasticType.Info, string.Empty, "Lấy dl ok");
            items = items.ToList();
            return (IEnumerable<CustomerProfileResponse>)items;
        }
        public IEnumerable<CustomerProfileResponse> FilterV2(string keyword, string customerName, string birthday)
        {
            var items = _unitOfWork.GetRepository<CustomerProfileResponse>().FilterProfileV2(keyword, customerName, birthday);
            _log.Log(LogElasticType.Info, string.Empty, "Lấy dl ok");
            items = items.ToList();
            return (IEnumerable<CustomerProfileResponse>)items;
        }

        //public IEnumerable<CustomerProfile> GetByIdentity2(out int totalPage, string identity, string identityType = "0", int currentPage = 1, int pageSize = 50)
        //{
        //    Dictionary<string, string> paramConditions = new Dictionary<string, string>();
        //    if (identityType == "1") paramConditions.Add("CMND", identity);
        //    else if (identityType == "2") paramConditions.Add("IDNumber", identity);
        //    else if (identityType == "3") paramConditions.Add("Passport", identity);
        //    else if (identityType == "4") paramConditions.Add("GPLX", identity);
        //    else if (identityType == "5") paramConditions.Add("OtherId", identity);

        //    totalPage = 0;
        //    currentPage = currentPage <= 0 ? 1 : currentPage;
        //    pageSize = pageSize <= 0 ? 50 : pageSize;

        //    Expression<Func<CustomerProfile, Boolean>> result = null;
        //    result = x => true;

        //    foreach (var paraItem in paramConditions)
        //    {
        //        Expression<Func<CustomerProfile, Boolean>> expr = x => x.CMND == paraItem.Value;
        //        result = ExpressionExtension<CustomerProfile>.AndAlso(result, expr);
        //    }

        //    var items = _unitOfWork.GetRepository<CustomerProfile>().Query(result);
        //    items.Skip((currentPage - 1) * pageSize).Take(pageSize);
        //    _log.Log(LogElasticType.Info, string.Empty, "Lấy dl ok");
        //    return items.ToList();
        //}

    }
}
