using CIFService.Common;
using CIFService.Common.SendMail.Model;
using CIFService.Entities;
using CIFService.Repositories;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CIFService.Business
{
    public class tbltestBusiness : ItbltestBusiness
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly SMTPServer _mSetting;

        public tbltestBusiness(IUnitOfWork unitOfWork, IOptions<SMTPServer> mSettings)
        {
            _unitOfWork = unitOfWork;
            _mSetting = mSettings.Value;
        }

        public bool Add(tbltest item)
        {
            var ret = _unitOfWork.GetRepository<tbltest>().Add(item);

            //Call this method for comit change to database
            _unitOfWork.Complete();

            return true;
        }

        public ResultBase GetById(long Id)
        {
            //int totalp = 0;
            //var lsttest = _unitOfWork.GetRepository<tbltest>().QueryPaging(c => 1 == 1, 1, 10, out totalp, "ID").ToList();

            var item = _unitOfWork.GetRepository<tbltest>().Get(Id);
            
            return new ResultBase()
            {
                data = item
            };
        }

        //public ResultBase GetByName(string Name)
        //{
        //    var items = _unitOfWork.GetRepository<tbltest>().GetByName<tbltest>(Name).ToList();

        //    return new ResultBase()
        //    {
        //        data = items
        //    };
        //}
    }
}
