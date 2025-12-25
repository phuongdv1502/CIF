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
    public class CustomerContactController : ControllerBase
    {

        private readonly ILogger<CustomerContactController> _logger;
        private readonly ICustomerContactBusiness _customerContactBusiness;
        private readonly AppSettings _appSetting;

        public CustomerContactController(ILogger<CustomerContactController> logger, ICustomerContactBusiness customerContactBusiness)
        {
            _logger = logger;
            _customerContactBusiness = customerContactBusiness;
        }



        /// <summary>
        /// Creates a CustomerContact.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerContact/Add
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
        public JsonResult Add(CustomerContact item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }

            var result = _customerContactBusiness.Add(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }
        /// <summary>
        /// Creates a CustomerContact.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerContact/Update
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
        public JsonResult Update(int id, CustomerContact item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }
            item.ID = id;
            var result = _customerContactBusiness.Update(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }
        ///// <summary>API xóa thông tin CustomerContact</summary>
        ///// <param name="id">Mã ID của CustomerContact</param>
        ///// <remarks>
        ///// Dùng để xóa CustomerContact
        ///// </remarks>
        ///// <returns>Trạng thái thành công hay không thành công</returns>
        ///// 
        [HttpDelete("{id}")]
        public JsonResult Delete(int id)
        {
            if (id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerContactBusiness.Get(id);
            if (item != null)
            {
                item.Status = 0;
                var result = _customerContactBusiness.Update(item);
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

        //    var result = _customerContactBusiness.Delete(id);
        //    if (result)
        //    {
        //        Response.StatusCode = (int)HttpStatusCode.OK;
        //        return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
        //    }
        //    Response.StatusCode = (int)HttpStatusCode.OK;
        //    return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        //}

        /// <summary>Lấy thông tin số điện thoại theo ID khách hàng</summary>
        /// <param name="id">Mã ID của CustomerContact</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        /// 
        //[AllowAnonymous]
        [HttpGet("Get")]
        public JsonResult Get(int id)
        {
            if(id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerContactBusiness.Get(id);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
        /// <summary>Lấy thông tin số điện thoại theo ID khách hàng</summary>
        /// <param name="customerID">Mã ID của khách hàng</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        /// 
        [HttpGet("GetByCustomerId")]
        public JsonResult GetByCustomerId(long customerID)
        {
            var items = _customerContactBusiness.GetByCustomerID(customerID);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, items));
        }

        
    }
}
