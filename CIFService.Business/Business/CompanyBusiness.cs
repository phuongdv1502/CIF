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
    public class CompanyBusiness : ICompanyBusiness
    {
        private readonly IUnitOfWork _unitOfWork;
        //private readonly IConnectionMultiplexer _multiplexer;
        //private readonly IDistributedCache _distributedCache;
        //private readonly IConfiguration _configuration;

        //public CompanyBusiness(IUnitOfWork unitOfWork, IConnectionMultiplexer multiplexer, IDistributedCache distributedCache, IConfiguration configuration)
        public CompanyBusiness(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            //_multiplexer = multiplexer;
            //_distributedCache = distributedCache;
            //_configuration = configuration;
        }

        public bool Add(Company item)
        {
            var ret = _unitOfWork.GetRepository<Company>().Add(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_Company");

            return true;
        }
        public bool Update(Company item)
        {
            var ret = _unitOfWork.GetRepository<Company>().Update(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_Company");

            return true;
        }
        public bool Delete(long id)
        {
            var ret = _unitOfWork.GetRepository<Company>().Delete(id);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            //delete all cache 
            //_multiplexer.DeleteAllCacheAsyn(_configuration, "CIF_Company");

            return true;
        }
        public Company Get(long id)
        {
            //var keyCache = string.Format("CIF_Company_GetByCustomerID_{0}", customerId);
            //var item = _distributedCache.GetOrSetCacheAsync(keyCache, () => _unitOfWork.GetRepository<Company>().GetByCustomerID(customerId).FirstOrDefault(), _configuration);

            var item = _unitOfWork.GetRepository<Company>().Get(id);
            return item;
        }

        public IEnumerable<Company> GetAll()
        {
            var items = _unitOfWork.GetRepository<Company>().Query(x=>1==1);
            return items.ToList();
        }
        public IEnumerable<Company> GetPaging(out int totalPage, string conditions,  int currentPage = 0 , int pageSize = 50)
        {
            var items = _unitOfWork.GetRepository<Company>().QueryPaging(x => 1 == 1, currentPage, pageSize, out totalPage, string.Empty);
            return items.ToList();
        }
        
    }
}
