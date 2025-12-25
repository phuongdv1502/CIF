using CIFService.Entities;
using CIFService.Entities.Models;
using CIFService.Entities.Models.Request;
using CIFService.Entities.Models.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Business
{
    public interface ICustomerFileBusiness
    {
        public bool Add(CustomerFile item);
        public bool Update(CustomerFile item);
        public bool UpdateOrCreate(FileRequest item);
        public bool Delete(long id);
        public CustomerFile Get(long id);
        public IEnumerable<CustomerFileResponse> GetCustomerFiles(string cifCode, string folderCode);
        public IEnumerable<CustomerFile> GetByCustomerID(long customerId);
        //public IEnumerable<CustomerFile> GetAll();
        public IEnumerable<CustomerFile> GetPaging(out int totalPage, Dictionary<string, string> conditions, int currentPage = 0, int pageSize = 50);
        public IEnumerable<CustomerFileByFolderCodesResponse> GetCustomerFileByListFolderCode(CustomerFileByFolderCodeRequest request);

    }
}
