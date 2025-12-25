using CIFService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Business
{
    public interface ItbltestBusiness
    {
        public ResultBase GetById(long Id);
        public ResultBase GetByName(string Name);
        public bool Add(tbltest item);
    }
}
