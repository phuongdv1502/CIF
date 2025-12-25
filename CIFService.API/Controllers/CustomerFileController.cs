using CIFService.Business;
using CIFService.Common;
using CIFService.Common.Response;
using CIFService.Entities;
using CIFService.Entities.Models.Request;
using CIFService.Entities.Models.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;


namespace CIFService.Api.Controllers
{
    [ApiController]
    //[Authorize]
    [Route("api/[controller]")]
    public class CustomerFileController : ControllerBase
    {

        private readonly ILogger<CustomerFileController> _logger;
        private readonly ICustomerFileBusiness _customerFileBusiness;
        private readonly AppSettings _appSetting;

        public CustomerFileController(ILogger<CustomerFileController> logger, ICustomerFileBusiness customerFileBusiness)
        {
            _logger = logger;
            _customerFileBusiness = customerFileBusiness;
        }

        /// <summary>
        /// Creates a CustomerFile.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerFile/Add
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
        public JsonResult Add(CustomerFile item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }

            var result = _customerFileBusiness.Add(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }
        /// <summary>
        /// Creates a CustomerFile.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerFile/Update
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
        public JsonResult Update(int id, CustomerFile item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }
            item.ID = id;
            var result = _customerFileBusiness.Update(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }

        [HttpPost("UpdateOrCreate")]
        public JsonResult UpdateOrCreate(FileRequest item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }
            var result = _customerFileBusiness.UpdateOrCreate(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }
        ///// <summary>API xóa thông tin CustomerFile</summary>
        ///// <param name="id">Mã ID của CustomerFile</param>
        ///// <remarks>
        ///// Dùng để xóa CustomerFile
        ///// </remarks>
        ///// <returns>Trạng thái thành công hay không thành công</returns>
        [HttpDelete("{id}")]
        public JsonResult Delete(int id)
        {
            if (id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerFileBusiness.Get(id);
            if (item != null)
            {
                item.Status = 0;
                var result = _customerFileBusiness.Update(item);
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

        //    var result = _customerFileBusiness.Delete(id);
        //    if (result)
        //    {
        //        Response.StatusCode = (int)HttpStatusCode.OK;
        //        return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
        //    }
        //    Response.StatusCode = (int)HttpStatusCode.OK;
        //    return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        //}

        [AllowAnonymous]
        [HttpGet("Get")]
        public JsonResult Get(int id)
        {
            if(id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerFileBusiness.Get(id);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
        /// <summary>Lấy thông tin file hồ sơ theo ID khách hàng</summary>
        /// <param name="customerID">Mã ID của khách hàng</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        /// 
        [HttpGet("GetByCustomerId")]
        public JsonResult GetByCustomerId(long customerID)
        {
            var items = _customerFileBusiness.GetByCustomerID(customerID);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, items));
        }

        [HttpGet("GetPaging")]
        public JsonResult GetPaging(Dictionary<string, string> conditions, int currentPage = 0, int pageSize = 50)
        {
            int totalPage = 0;
            var items = _customerFileBusiness.GetPaging(out totalPage, conditions);
            _logger.LogInformation("okokokok");
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, items));
        }

        [HttpGet("GetCustomerFile")]
        public JsonResult GetCustomerFiles(string cifCode, string folderCode)
        {
            if (string.IsNullOrEmpty(cifCode) && string.IsNullOrEmpty(folderCode))
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));
            }
            _logger.LogInformation("okokokok");
            var items = _customerFileBusiness.GetCustomerFiles(cifCode, folderCode);
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, items));
        }
        [HttpPost("GetCustomerFileByFolderCode")]
        public IEnumerable<CustomerFileByFolderCodesResponse> GetCustomerFileByFolderCode(CustomerFileByFolderCodeRequest request)
        {
            var results = _customerFileBusiness.GetCustomerFileByListFolderCode(request);
            return results;
        }
    }
}
