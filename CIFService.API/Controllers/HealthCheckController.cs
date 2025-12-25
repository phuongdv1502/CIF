using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CIFService.API.Controllers
{
    [Route("api/health-checks")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Check()
        {

            return Ok(DateTime.Now);
        }
    }
}
