
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CIFService.Business;
using CIFService.Repositories;
using CIFService.Common;
using CIFService.Business.IBusiness;
using CIFService.Business.Business;
using CIFService.Repositories.Repository;
using CIFService.Business.PartnerHelper;
using Microsoft.AspNetCore.Http;

namespace CIFService.Business.Extensions
{
    public static class CIFServiceExtensions
    {
        public static IServiceCollection InitCIFComponent(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<Logging, Logging>();

            var connectString = configuration.GetConnectionString("DefaultConnection");
            services.AddScoped<CIFServiceDbContext>(_ =>
                new CIFServiceDbContext(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUnitOfWork, UnitOfWork<CIFServiceDbContext>>();
            //services.AddTransient<ItbltestBusiness, tbltestBusiness>();
            services.AddTransient<ICustomerProfileBusiness, CustomerProfileBusiness>();
            services.AddTransient<ICustomerBankBusiness, CustomerBankBusiness>();
            services.AddTransient<ICustomerFileBusiness, CustomerFileBusiness>();
            services.AddTransient<ICustomerFolderBusiness, CustomerFolderBusiness>();
            services.AddTransient<ICustomerContactBusiness, CustomerContactBusiness>();
            services.AddTransient<ICompanyBusiness, CompanyBusiness>();
            services.AddTransient<ICIFBusiness, CIFBusiness>();
            services.AddTransient<ILosHelper, LosHelper>();
            services.AddTransient<ILOSBusiness, LOSBusiness>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            return services;
        }
    }

}
