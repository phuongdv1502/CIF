using CIFService.Entities;
using CIFService.Entities.Models.Request;
using CIFService.Entities.Models.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Business
{
    public interface ICustomerBankBusiness
    {
        public bool Add(CustomerBank item);
        public bool Update(CustomerBank item);
        public bool UpdateOrCreate(BankRequest item);
        public bool Delete(long id);
        public CustomerBank Get(long id);
        public IEnumerable<CustomerBankResponse> GetByCifCode(string cifCode);
        public IEnumerable<CustomerBank> GetAll();
        public IEnumerable<CustomerBank> GetPaging(out int totalPage, Dictionary<string, string> conditions, int currentPage = 0, int pageSize = 50);
        public IEnumerable<CustomerBank> GetByCustomerID(long customerId);
    }
}
