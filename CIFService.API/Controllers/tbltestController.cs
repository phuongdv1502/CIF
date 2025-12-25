using CIFService.Business;
using CIFService.Common;
using CIFService.Common.Response;
using CIFService.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net;


namespace CIFService.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class testController : ControllerBase
    {

        private readonly ILogger<testController> _logger;
        private readonly ItbltestBusiness _testBusiness;
        private readonly AppSettings _appSetting;

        public testController(ILogger<testController> logger, ItbltestBusiness testBusiness, IOptions<AppSettings> appSetting)
        {
            _logger = logger;
            _testBusiness = testBusiness;
            _appSetting = appSetting.Value;
        }

        [HttpGet("GetById")]
        public JsonResult Get(long Id)
        {
            if(Id < 0)
                throw new Exception("Log lỗi ở đây");

            var item = _testBusiness.GetById(Id);
            _logger.LogInformation("Log trong API theo controller");

            return new JsonResult(item);
        }

        [AllowAnonymous]
        [HttpGet("Start")]
        public JsonResult Start()
        {
            var item = "CIFService.API";

            return new JsonResult(item);
        }

        [HttpGet("GetByName")]
        public JsonResult GetByName(string name)
        {
            var item = _testBusiness.GetByName(name);
            _logger.LogInformation("Log trong API theo controller");
            return new JsonResult(item);
        }

        /// <summary>
        /// Creates a TestItem.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /test/Add
        ///     {
        ///        "Name": "abc",
        ///        "Age": 10
        ///     }
        ///
        /// </remarks>
        /// <param name="item"></param>
        /// <returns>A true/false</returns>
        /// <response code="true">Returns the newly created item</response>
        /// <response code="false">If the item is null</response>            
        [HttpPost("Add")]
        public JsonResult Add(tbltest item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));
            }
            //tbltest item = new tbltest() { Name = "xxx", Age = 25 };
            var result = _testBusiness.Add(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }
    }
}
