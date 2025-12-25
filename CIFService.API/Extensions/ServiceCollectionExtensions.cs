using CIFService.Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace CIFService.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection InitAuthJwt(this IServiceCollection services, IConfiguration configuration)
        {
            // configure strongly typed settings objects
            var jwtTokenConfig = configuration.GetSection("AppSettings").Get<AppSettings>();

            //var appSettingSection = configuration.GetSection("AppSettings:Secret").Value;

            var key = Encoding.ASCII.GetBytes(jwtTokenConfig.Secret);

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = true;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtTokenConfig.Issuer,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidAudience = jwtTokenConfig.Audience,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

            //services.AddAuthorization(options =>
            //{
            //    options.AddPolicy("Bearer", new AuthorizationPolicyBuilder()
            //        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
            //        .RequireAuthenticatedUser().Build());
            //});

            //services.AddHttpContextAccessor();
            return services;
        }

        public static IServiceCollection InitRedisCache(this IServiceCollection services, IConfiguration configuration)
        {
            var redisConnection = configuration["Redis:ConnectionString"] + ",defaultDatabase=" + configuration["Redis:DefaultDatabase"];
            services.AddDistributedRedisCache(options => // config redis cache server
            {
                options.Configuration = redisConnection;
                options.InstanceName = configuration["Redis:InstanceName"];
            });

            services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnection));
            return services;
        }

        public static IServiceCollection InitSwagger(this IServiceCollection services, IConfiguration configuration)
        {
            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "CIFService API",
                    Description = "F88 CIFService API",
                    //TermsOfService = new Uri("https://example.com/terms"),
                    Contact = new OpenApiContact
                    {
                        Name = "Công ty cổ phần F88",
                        Email = string.Empty,
                        Url = new Uri("https://f88.vn"),
                    },
                    //License = new OpenApiLicense
                    //{
                    //    Name = "Use under LICX",
                    //    Url = new Uri("https://f88.vn"),
                    //}
                });

                var securityScheme = new OpenApiSecurityScheme
                {
                    Name = "JWT Authentication",
                    Description = "Enter JWT Bearer token **_only_**",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer", // must be lower case
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference
                    {
                        Id = JwtBearerDefaults.AuthenticationScheme,
                        Type = ReferenceType.SecurityScheme
                    }
                };
                c.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {securityScheme, new string[] { }}
                });

                //c.DocumentFilter<SwaggerSecurityRequirementsDocumentFilter>();

                // Set the comments path for the Swagger JSON and UI.
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                //c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
                //c.IncludeXmlComments(GetXmlCommentsPath());
                AddSwaggerXml(c);

            });

            return services;
        }

        private static void AddSwaggerXml(Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions c)
        {
            var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml");
            foreach (var xmlFile in xmlFiles)
            {
                c.IncludeXmlComments(xmlFile,true);
            }
        }
        private static string GetXmlCommentsPath()
        {
            return System.String.Format(@"{0}\bin\CIFService.Api.XML", System.AppDomain.CurrentDomain.BaseDirectory);
        }

    }

    //public class SwaggerSecurityRequirementsDocumentFilter : IDocumentFilter
    //{
    //    public void Apply(SwaggerDocument document, DocumentFilterContext context)
    //    {
    //        document.Security = new List<IDictionary<string, IEnumerable<string>>>()
    //        {
    //            new Dictionary<string, IEnumerable<string>>()
    //            {
    //                { "Bearer", new string[]{ } },
    //                { "Basic", new string[]{ } },
    //            }
    //        };
    //    }
    //}
}
