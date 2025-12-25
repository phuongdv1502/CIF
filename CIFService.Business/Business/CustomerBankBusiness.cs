using CIFService.Common;
using CIFService.Common.SendMail.Model;
using CIFService.Entities;
using CIFService.Entities.Models.Request;
using CIFService.Entities.Models.Response;
using CIFService.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CIFService.Business
{
    public class CustomerBankBusiness : ICustomerBankBusiness
    {
        private readonly IUnitOfWork _unitOfWork;
        //private readonly IConnectionMultiplexer _multiplexer;
        //private readonly IDistributedCache _distributedCache;
        //private readonly IConfiguration _configuration;

        //public CustomerBankBusiness(IUnitOfWork unitOfWork, IConnectionMultiplexer multiplexer, IDistributedCache distributedCache, IConfiguration configuration)
        public CustomerBankBusiness(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            //_multiplexer = multiplexer;
            //_distributedCache = distributedCache;
            //_configuration = configuration;
        }

        public bool Add(CustomerBank item)
        {
            var ret = _unitOfWork.GetRepository<CustomerBank>().Add(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerBank");

            return true;
        }
        public bool Update(CustomerBank item)
        {
            var ret = _unitOfWork.GetRepository<CustomerBank>().Update(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerBank");

            return true;
        }
        public bool UpdateOrCreate(BankRequest item)
        {
            //Customer banks add
            if (item.CifCode != null && item.Banks.Count > 0)
            {
                var profile = _unitOfWork.GetRepository<CustomerProfile>().Query(c => c.CIFCODE == item.CifCode).FirstOrDefault();
                if(profile !=  null)
                {
                    foreach (var bank in item.Banks)
                    {
                        var isBank = _unitOfWork.GetRepository<CustomerBank>()
                            .Query(c => c.CustomerID == profile.ID && c.Account == bank.Account && c.BankCode == bank.BankCode)
                            .FirstOrDefault();
                        if (isBank != null)
                        {
                            bank.ID = isBank.ID;
                            bank.CustomerID = profile.ID;
                            _unitOfWork.GetRepository<CustomerBank>().Update(bank);
                            _unitOfWork.Complete();
                        }
                        else
                        {
                            bank.CustomerID = profile.ID;
                            _unitOfWork.GetRepository<CustomerBank>().Add(bank);
                            _unitOfWork.Complete();
                        }
                    }
                }
            }
            return true;
        }
        public bool Delete(long id)
        {
            var ret = _unitOfWork.GetRepository<CustomerBank>().Delete(id);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerBank");

            return true;
        }
        public CustomerBank Get(long id)
        {
            var item = _unitOfWork.GetRepository<CustomerBank>().Get(id);
            return item;
        }
        public IEnumerable<CustomerBankResponse> GetByCifCode(string cifCode)
        {
            List<CustomerBankResponse> datas = new List<CustomerBankResponse>();
            string[] cifCodeArr = cifCode.Split(",");
            foreach (var value in cifCodeArr) {
                CustomerBankResponse data = new CustomerBankResponse();
                CustomerProfile profile = _unitOfWork.GetRepository<CustomerProfile>().Query(x => x.CIFCODE == value && x.Status != 0).FirstOrDefault();
                var banks = _unitOfWork.GetRepository<CustomerBank>().Query(x => x.CustomerID == profile.ID && x.Status != 0).ToList();
                data.CifCode = value;
                data.Name = profile.Name;
                data.Phone = profile.Phone;
                data.Zalo = profile.Zalo;
                data.CustomerBanks = banks;
                datas.Add(data);
            }
            return datas;
        }
        public IEnumerable<CustomerBank> GetAll()
        {
            var items = _unitOfWork.GetRepository<CustomerBank>().Query(x=>1==1);
            return items.ToList();
        }
        public IEnumerable<CustomerBank> GetPaging(out int totalPage, Dictionary<string, string> conditions,  int currentPage = 0 , int pageSize = 50)
        {
            var items = _unitOfWork.GetRepository<CustomerBank>().QueryPaging(x => 1 == 1, currentPage, pageSize, out totalPage, string.Empty);
            items = items.Where(x => x.Account == conditions.FirstOrDefault().Value);
            return items.ToList();
        }
        public IEnumerable<CustomerBank> GetByCustomerID(long customerId)
        {
            var items = _unitOfWork.GetRepository<CustomerBank>().GetByCustomerID(customerId);
            return items.ToList();
        }
    }
}
