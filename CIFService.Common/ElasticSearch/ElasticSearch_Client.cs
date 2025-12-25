using Elasticsearch.Net;
using Microsoft.Extensions.Options;
using Nest;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace CIFService.Common.ElasticSearch
{
    public class ElasticSearch_Client<T> where T : class, new()
    {
        public ElasticClient _client;
        public ElasticSearch_Client(string host, string user, string pass)
        {
            var indexName = typeof(T).Name.ToLower();

            var node = new Uri(host);
            var settings = new ConnectionSettings(node)
              .DefaultIndex(indexName)
              //.(typeName)
              .ThrowExceptions(alwaysThrow: true) // I like exceptions
              .PrettyJson() // Good for DEBUG
              .RequestTimeout(TimeSpan.FromSeconds(300))
              .BasicAuthentication(user, pass);

            _client = new ElasticClient(settings);
        }

        public async Task InsertMulti(List<T> lstItem)
        {
            if (lstItem.Count == 0)
            {
                return;
            }
            var fieldKey = lstItem[0].GetType().GetProperties().FirstOrDefault(p => p.CustomAttributes.Any(attr => attr.AttributeType == typeof(System.ComponentModel.DataAnnotations.KeyAttribute)));
            if (fieldKey == null)
            {
                return;
            }

            try
            {
                var maxRowInTime = 10000;
                var countMax = Math.Ceiling((double)lstItem.Count / maxRowInTime);

                for (int i = 0; i < countMax; i++)
                {
                    var lstDataInput = lstItem.Skip(i * maxRowInTime).Take(maxRowInTime).ToList();
                    var lstValueKeys = lstDataInput.Select(c => fieldKey.GetValue(c)).ToList();

                    // Get data exists in elasticSearch
                    var data = await _client.SearchAsync<T>(s => s
                        .Query(q => q
                            .Terms(t => t
                                .Field(new Field(typeof(T).GetProperty(fieldKey.Name))).Terms(lstValueKeys)
                            )
                        )
                        .From(0).Take(maxRowInTime)
                    );

                    //List id remove from list insert
                    var dataExistsCanRemove = data.Documents.ToList().Select(c => fieldKey.GetValue(c)).ToList();

                    //data removed key exists
                    var dataInsert = lstDataInput.Where(c => !dataExistsCanRemove.Contains(fieldKey.GetValue(c))).ToList();
                    if (dataInsert.Count > 0)
                    {
                        await _client.IndexManyAsync<T>(dataInsert);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task UpdateMulti(List<T> lstItem)
        {
            try
            {
                if (lstItem.Count == 0)
                {
                    return;
                }

                var bulkResponse = await _client.BulkAsync(b => b
                    .UpdateMany(lstItem, (bu, d) => bu.Doc(d))
                );
            }
            catch (Exception ex)
            {

                throw;
            }


            //var fieldKey = lstItem[0].GetType().GetProperties().FirstOrDefault(p => p.CustomAttributes.Any(attr => attr.AttributeType == typeof(System.ComponentModel.DataAnnotations.KeyAttribute)));
            //var maxRowInTime = 10000;
            //var countMax = Math.Ceiling((double)lstItem.Count / maxRowInTime);

            //for (int i = 0; i < countMax; i++)
            //{
            //    var lstDataInput = lstItem.Skip(i * maxRowInTime).Take(maxRowInTime).ToList();

            //    var bulkResponse = await _client.BulkAsync(b => b
            //        .UpdateMany(lstDataInput, (bu, d) => bu.Doc(d))
            //    );
            //}
        }

        public async Task DeleteMulti(List<object> lstItem)
        {
            try
            {
                var item = new T();
                var fieldKey =item.GetType().GetProperties().FirstOrDefault(p => p.CustomAttributes.Any(attr => attr.AttributeType == typeof(System.ComponentModel.DataAnnotations.KeyAttribute)));
                if (fieldKey == null)
                {
                    return;
                }

                var maxRowInTime = 10000;
                var countMax = Math.Ceiling((double)lstItem.Count / maxRowInTime);

                for (int i = 0; i < countMax; i++)
                {
                    var lstDataInput = lstItem.Skip(i * maxRowInTime).Take(maxRowInTime).ToList();

                    await _client.DeleteByQueryAsync<T>(s => s
                        .Query(q => q
                            .Terms(t => t
                                .Field(new Field(typeof(T).GetProperty(fieldKey.Name))).Terms(lstDataInput)
                            )
                        ).Refresh(true)
                    );
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            
        }
    }
}