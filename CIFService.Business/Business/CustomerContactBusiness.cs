using CIFService.Common;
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

namespace CIFService.Business
{
    public class CustomerContactBusiness : ICustomerContactBusiness
    {
        private readonly IUnitOfWork _unitOfWork;
        //private readonly IConnectionMultiplexer _multiplexer;
        //private readonly IDistributedCache _distributedCache;
        //private readonly IConfiguration _configuration;

        //public CustomerContactBusiness(IUnitOfWork unitOfWork, IConnectionMultiplexer multiplexer, IDistributedCache distributedCache, IConfiguration configuration)
        public CustomerContactBusiness(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            //_multiplexer = multiplexer;
            //_distributedCache = distributedCache;
            //_configuration = configuration;
        }

        public bool Add(CustomerContact item)
        {
            var ret = _unitOfWork.GetRepository<CustomerContact>().Add(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerContact");

            return true;
        }
        public bool Update(CustomerContact item)
        {
            var ret = _unitOfWork.GetRepository<CustomerContact>().Update(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerContact");

            return true;
        }
        public bool Delete(long id)
        {
            var ret = _unitOfWork.GetRepository<CustomerContact>().Delete(id);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_CustomerContact");

            return true;
        }
        public CustomerContact Get(long id)
        {
            //var keyCache = string.Format("CIF_CustomerContact_GetByCustomerID_{0}", customerId);
            //var item = _distributedCache.GetOrSetCacheAsync(keyCache, () => _unitOfWork.GetRepository<CustomerContact>().GetByCustomerID(customerId).FirstOrDefault(), _configuration);

            var item = _unitOfWork.GetRepository<CustomerContact>().Get(id);
            return item;
        }

        public IEnumerable<CustomerContact> GetAll()
        {
            var items = _unitOfWork.GetRepository<CustomerContact>().Query(x => 1 == 1);
            return items.ToList();
        }
        public IEnumerable<CustomerContact> GetPaging(out int totalPage, string conditions,  int currentPage = 0 , int pageSize = 50)
        {
            var items = _unitOfWork.GetRepository<CustomerContact>().QueryPaging(x => 1 == 1, currentPage, pageSize, out totalPage, string.Empty);
            return items.ToList();
        }
        public IEnumerable<CustomerContact> GetByCustomerID(long customerId)
        {
            var items = _unitOfWork.GetRepository<CustomerContact>().GetByCustomerID(customerId);
            return items.ToList();
        }
    }
}
