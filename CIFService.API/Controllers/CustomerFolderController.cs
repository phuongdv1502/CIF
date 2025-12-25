using CIFService.Business.IBusiness;
using CIFService.Common;
using CIFService.Common.Response;
using CIFService.Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CIFService.API.Controllers
{
    [ApiController]
    //[Authorize]
    [Route("api/[controller]")]
    public class CustomerFolderController : ControllerBase
    {
        private readonly ILogger<CustomerFolderController> _logger;
        private readonly ICustomerFolderBusiness _customerFolderBusiness;

        public CustomerFolderController(
            ILogger<CustomerFolderController> logger,
            ICustomerFolderBusiness customerFolderBusiness
        )
        {
            _logger = logger;
            _customerFolderBusiness = customerFolderBusiness;
        }

        [HttpGet]
        public async Task<IActionResult> GetByCustomerId(string assetCategoryCode, int pawnId, string customerType)
        {
            if (assetCategoryCode == null || pawnId < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));
            var items = _customerFolderBusiness.GetListFolder(assetCategoryCode, pawnId, customerType);
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, items));
        }
    }
}
