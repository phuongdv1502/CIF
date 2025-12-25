using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Sinks.Elasticsearch;
using System;

namespace CIFService.Business.Extensions
{
    public static class RegisterElasticsearchExtention
    {
        public static IHostBuilder RegisterElasticsearch(this IHostBuilder host)
        {
            return host.UseSerilog((context, configuration) =>
            {
                configuration
                    .Enrich.FromLogContext()
                    .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(context.Configuration["Elasticsearch:Url"]))
                    {
                        IndexFormat = $"{context.Configuration["Elasticsearch:DefaultIndex"]}-{DateTime.Now:yyyy-MM-dd}",
                        AutoRegisterTemplate = true,
                        NumberOfShards = 2,
                        NumberOfReplicas = 1,
                        ModifyConnectionSettings = x => x.BasicAuthentication(context.Configuration["Elasticsearch:Username"], context.Configuration["Elasticsearch:Password"])
                    })
                    .ReadFrom.Configuration(context.Configuration);
            });
        }
    }
}
