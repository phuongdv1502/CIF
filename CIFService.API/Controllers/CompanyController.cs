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
    //[Authorize]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {

        private readonly ILogger<CompanyController> _logger;
        private readonly ICompanyBusiness _companyBusiness;
        private readonly AppSettings _appSetting;

        public CompanyController(ILogger<CompanyController> logger, ICompanyBusiness companyBusiness)
        {
            _logger = logger;
            _companyBusiness = companyBusiness;
        }


        /// <summary>
        /// Creates a Company.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /Company/Add
        ///     {
        ///        
        ///     }
        ///
        /// </remarks>
        /// <param name="item"></param>
        /// <returns>A true/false</returns>
        /// <response code="true">Returns the newly created item</response>
        /// <response code="false">If the item is null</response>            
        [HttpPost]
        public JsonResult Add(Company item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }

            var result = _companyBusiness.Add(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }
        /// <summary>
        /// Creates a Company.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /Company/Update
        ///     {
        ///        
        ///     }
        ///
        /// </remarks>
        /// <param name="item"></param>
        /// <returns>A true/false</returns>
        /// <response code="true">Returns the newly created item</response>
        /// <response code="false">If the item is null</response>            
        [HttpPut("{id}")]
        public JsonResult Update(int id, Company item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }
            item.ID = id;
            var result = _companyBusiness.Update(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }
        /// <summary>API xóa thông tin Company</summary>
        /// <param name="id">Mã ID của Company</param>
        /// <remarks>
        /// Dùng để xóa Company
        /// </remarks>
        /// <returns>Trạng thái thành công hay không thành công</returns>
        [HttpDelete("{id}")]
        public JsonResult Delete(int id)
        {
            if (id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _companyBusiness.Get(id);
            if (item != null)
            {
                item.Status = 0;
                var result = _companyBusiness.Update(item);
                if (result)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
                }
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));
            }
            else
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));
            }

        }
        //[HttpDelete("{id}")]
        //public JsonResult Delete(int id)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));
        //    }

        //    var result = _companyBusiness.Delete(id);
        //    if (result)
        //    {
        //        Response.StatusCode = (int)HttpStatusCode.OK;
        //        return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
        //    }
        //    Response.StatusCode = (int)HttpStatusCode.OK;
        //    return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        //}

        //[AllowAnonymous]
        [HttpGet("Get")]
        public JsonResult Get(int id)
        {
            if (id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _companyBusiness.Get(id);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
    }
}
