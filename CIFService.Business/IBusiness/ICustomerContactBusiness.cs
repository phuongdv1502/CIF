using CIFService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Business
{
    public interface ICustomerContactBusiness
    {
        public bool Add(CustomerContact item);
        public bool Update(CustomerContact item);
        public bool Delete(long id);
        public CustomerContact Get(long id);
        public IEnumerable<CustomerContact> GetAll();
        public IEnumerable<CustomerContact> GetPaging(out int totalPage, string conditions, int currentPage = 0, int pageSize = 50);
        public IEnumerable<CustomerContact> GetByCustomerID(long customerId);
    }
}
