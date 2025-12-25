using RestSharp;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CIFService.Business.PartnerHelper.Model
{
    public class RestApiManager
    {
        public static IRestResponse Send(string url, Method httpMethod,
                                    IEnumerable<RequestInput> requestHeader = null,
                                    IEnumerable<RequestInput> requestParameters = null,
                                    ParameterType parameterType = ParameterType.QueryString,
                                    RequestBody requestBody = null,
                                    string partnerName = "",
                                    string pathCertFile = "",
                                    string passCerfFile = "")
        {
            var request = new RestRequest();
            request.Method = httpMethod;

            if (requestBody != null && (request.Method == Method.POST || request.Method == Method.PUT))
            {
                request.Body = requestBody;
            }

            if (requestHeader != null)
            {
                foreach (var item in requestHeader)
                {
                    request.AddHeader(item.Name, item.Value.ToString());
                }
            }

            if (requestParameters != null)
            {
                foreach (var param in requestParameters)
                {
                    request.AddParameter(param.Name, param.Value, parameterType);
                }
            }

            IRestResponse response = new RestResponse()
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest
            };

            //_log.Information($"RestApiManager_Request: {url} {Environment.NewLine} {Newtonsoft.Json.JsonConvert.SerializeObject(requestBody)}");

            if (!string.IsNullOrEmpty(url))
            {
                var client = new RestClient(url);
                client.RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

                if (!string.IsNullOrEmpty(pathCertFile))
                {
                    X509Certificate2 certificate = new X509Certificate2(pathCertFile, passCerfFile);
                    client.ClientCertificates = new X509CertificateCollection() { certificate };
                }

                response = client.Execute(request);
            }

            //_log.Information($"RestApiManager_Send ({partnerName}): {url} {Environment.NewLine} StatusCode: {response.StatusCode} {Environment.NewLine} Parameters: {Newtonsoft.Json.JsonConvert.SerializeObject(requestParameters)} {Environment.NewLine} Body: {Newtonsoft.Json.JsonConvert.SerializeObject(requestBody)} {Environment.NewLine} Response: {response.Content}");

            return response;
        }
    }
}
