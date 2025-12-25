using AutoMapper;
using CIFService.Common.Utils;
using CIFService.Entities;
using CIFService.Entities.Models.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Business.Mappings
{
    public class CustomerProfileProfile : Profile
    {
        public CustomerProfileProfile()
        {
            CreateMap<CustomerProfileRequestModel, CustomerProfile>();
            CreateMap<CustomerProfile, CustomerProfileRequestModel>();
            CreateMap<CustomerProfileVerifyRequestModel, CustomerProfileVerifyModel>().ForMember(x => x.Birthday, p => p.MapFrom(o => Utils.ConvertToDateTime(o.Birthday)))
                                                                                      .ForMember(x => x.IDDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.IDDate)))
                                                                                      .ForMember(x => x.CMNDDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.CMNDDate)))
                                                                                      .ForMember(x => x.GPLXDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.GPLXDate)))
                                                                                      .ForMember(x => x.PassportDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.PassportDate)))
                                                                                      .ForMember(x => x.OtherIDDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.OtherIDDate)));
            CreateMap<CompanyVerifyRequestModel, CompanyVerifyModel>().ForMember(x => x.IdentityDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.IdentityDate)));
        }
    }
}
