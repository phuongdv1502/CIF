using CIFService.Api.Extensions;
using CIFService.Business.Extensions;
using CIFService.Business.Filters;
using CIFService.Common;
using CIFService.Common.ElasticSearch;
using CIFService.Common.SendMail.Model;
using CIFService.Common.Utils;
using CIFService.Entities;
using CIFService.Entities.Models.Request;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace CIFService.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

			services.AddMvcCore().AddDataAnnotations();
            //services.AddCors(options =>
            //{
            //    options.AddPolicy("CorsPolicy", builder =>
            //    {
            //        builder.WithOrigins(Configuration["Cors:WithOrigin"])
            //            .AllowAnyHeader()
            //            .AllowAnyMethod()
            //            .AllowCredentials();
            //    });
            //});
            services.AddAutoMapper(cfg =>
            {
                cfg.CreateMap<CustomerProfile, CustomerProfileRequestModel>();
                cfg.CreateMap<CustomerProfileRequestModel, CustomerProfile>();
                cfg.CreateMap<CustomerProfileVerifyRequestModel, CustomerProfileVerifyModel>().ForMember(x => x.Birthday, p => p.MapFrom(o => Utils.ConvertToDateTime(o.Birthday)))
                                                                                      .ForMember(x => x.IDDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.IDDate)))
                                                                                      .ForMember(x => x.CMNDDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.CMNDDate)))
                                                                                      .ForMember(x => x.GPLXDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.GPLXDate)))
                                                                                      .ForMember(x => x.PassportDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.PassportDate)))
                                                                                      .ForMember(x => x.OtherIDDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.OtherIDDate)));
                cfg.CreateMap<CompanyVerifyRequestModel, CompanyVerifyModel>().ForMember(x => x.IdentityDate, p => p.MapFrom(o => Utils.ConvertToDateTime(o.IdentityDate)));

            }, Assembly.GetExecutingAssembly());
            services.AddCors();

            services.AddOptions();

            // configure strongly typed settings objects
            var appSettingSection = Configuration.GetSection("AppSettings");
            services.Configure<AppSettings>(appSettingSection);

            // configure strongly typed settings objects
            var SmtpServer = Configuration.GetSection("SMTPServer");
            services.Configure<SMTPServer>(SmtpServer);

            services.AddControllers();

            services.InitSwagger(Configuration);

            services.InitCIFComponent(Configuration);

            services.InitAuthJwt(Configuration);

            //services.InitRedisCache(Configuration);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseCors(x => x
            .AllowAnyMethod()
            .AllowAnyHeader()
            .SetIsOriginAllowed(origin => true) // allow any origin
            .AllowCredentials()); // allow credentials

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            //app.UseSwaggerUI(c =>
            //{
            //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CIFService API V1");
            //    c.RoutePrefix = string.Empty;
            //});

            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CIFService API V1"));

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.Use((context, next) =>
            {
                context.Request.EnableBuffering();
                return next();
            });

            //Custom logging error with all request
            app.ConfigureCustomExceptionMiddleware();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });


            //app.UseExceptionHandler(a => a.Run(async context =>
            //{
            //    var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
            //    var exception = exceptionHandlerPathFeature.Error;

            //    AppSettings settings = new AppSettings()
            //    {
            //        ELASTIC_USING = int.Parse(Configuration["AppSettings:ELASTIC_USING"]),
            //        ELASTIC_SEARCH_URL = Configuration["AppSettings:ELASTIC_SEARCH_URL"],
            //        ELASTIC_SEARCH_USERNAME = Configuration["AppSettings:ELASTIC_SEARCH_USERNAME"],
            //        ELASTIC_SEARCH_PASS = Configuration["AppSettings:ELASTIC_SEARCH_PASS"]
            //    };

            //    Logging.LogStatic(LogElasticType.Error, string.Empty,exception.Message, settings);
            //}));
        }
    }
}
