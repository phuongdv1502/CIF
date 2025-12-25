using CIFService.Entities.Models;
using CIFService.Entities.Models.Response;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CIFService.Business.IBusiness
{
    public interface ICustomerFolderBusiness
    {
        public Task<List<CustomerFolderResponse>> GetListFolder(string assetCategoryCode, int pawnId, string customerType);
    }
}
