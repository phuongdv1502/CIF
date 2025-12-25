using CIFService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Business
{
    public interface ICompanyBusiness
    {
        public Company Get(long id);
        public IEnumerable<Company> GetAll();
        public IEnumerable<Company> GetPaging(out int totalPage, string conditions, int currentPage = 0, int pageSize = 50);
        public bool Add(Company item);
        public bool Update(Company item);
        public bool Delete(long id);
    }
}
