using CIFService.Business.PartnerHelper.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CIFService.Business.PartnerHelper
{
    public interface ILosHelper
    {
        public Task<bool> SendLOS(RequestPartnerModel partnerModel);
        public Task<T> SendLOS<T>(RequestPartnerModel partnerModel, Action<T> action = null) where T : class;
    }
}
