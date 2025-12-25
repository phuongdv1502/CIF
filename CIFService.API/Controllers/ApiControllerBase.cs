using CIFService.Business.Filters;
using CIFService.Entities.Models.JWT;
using Microsoft.AspNetCore.Mvc;

namespace CIFService.API.Controllers
{
    public class ApiControllerBase : ControllerBase
    {
        protected Payload GetPayload()
        {
            var isAuthen = System.Net.Http.Headers.AuthenticationHeaderValue.TryParse(Request.Headers["Authorization"], out System.Net.Http.Headers.AuthenticationHeaderValue value);
            if (isAuthen)
            {
                Payload payload = JwtManager.GetPayload(value);
                payload.tokenDevice = Request.Headers["TokenDevice"];
                return payload;
            }
            return null;
        }
    }
}
