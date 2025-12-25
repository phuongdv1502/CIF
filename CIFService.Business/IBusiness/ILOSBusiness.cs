using CIFService.Entities.Models.Request;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CIFService.Business.IBusiness
{
    public interface ILOSBusiness
    {
        Task<bool> UpdateProfileToLos(SyncCifUpdateCustomerRequestModel request);
    }
}
