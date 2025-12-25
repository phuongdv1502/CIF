using CIFService.Business;
using CIFService.Common;
using CIFService.Common.Response;
using CIFService.Entities;
using CIFService.Entities.Models.Request;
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
    public class CustomerBankController : ControllerBase
    {

        private readonly ILogger<CustomerBankController> _logger;
        private readonly ICustomerBankBusiness _customerBankBusiness;
        private readonly AppSettings _appSetting;

        public CustomerBankController(ILogger<CustomerBankController> logger, ICustomerBankBusiness customerBankBusiness)
        {
            _logger = logger;
            _customerBankBusiness = customerBankBusiness;
        }


        /// <summary>
        /// Creates a CustomerBank.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerBank/Add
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
        public JsonResult Add(CustomerBank item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }

            var result = _customerBankBusiness.Add(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }

        /// <summary>
        /// Creates a CustomerBank.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerBank/Update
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
        public JsonResult Update(int id, CustomerBank item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }
            item.ID = id;
            var result = _customerBankBusiness.Update(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }

        /// <summary>
        /// Update or Create a CustomerBank.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerBank/UpdateOrCreate
        ///     {
        ///        
        ///     }
        ///
        /// </remarks>
        /// <param name="item"></param>
        /// <returns>A true/false</returns>
        /// <response code="true">Returns the newly created item</response>
        /// <response code="false">If the item is null</response>         
        [HttpPost("UpdateOrCreate")]
        public JsonResult UpdateOrCreate(BankRequest item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }

            var result = _customerBankBusiness.UpdateOrCreate(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }

        ///// <summary>API xóa thông tin CustomerBank</summary>
        ///// <param name="id">Mã ID của CustomerBank</param>
        ///// <remarks>
        ///// Dùng để xóa CustomerBank
        ///// </remarks>
        ///// <returns>Trạng thái thành công hay không thành công</returns>
        [HttpDelete("{id}")]
        public JsonResult Delete(int id)
        {
            if (id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerBankBusiness.Get(id);
            if (item != null)
            {
                item.Status = 0;
                var result = _customerBankBusiness.Update(item);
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

        //    var result = _customerBankBusiness.Delete(id);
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
        // GET api/customerbank/id
        public JsonResult Get(long id)
        {
            if(id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerBankBusiness.Get(id);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
        /// <summary>Lấy thông tin ngân hàng theo CIFCODE</summary>
        /// <param name="cifCode">Mã ID của khách hàng</param>
        /// <remarks>
        /// Dùng cho tra cứu tài khoản ngân hàng theo cifCode
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        /// 
        [AllowAnonymous]
        [HttpGet("GetByCifCode")]
        // GET api/customerbank/id
        public JsonResult GetByCifCode(string cifCode)
        {
            if (string.IsNullOrEmpty(cifCode))
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerBankBusiness.GetByCifCode(cifCode);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
        /// <summary>Lấy thông tin ngân hàng theo ID khách hàng</summary>
        /// <param name="customerID">Mã ID của khách hàng</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        /// 
        [HttpGet("GetByCustomerId")]
        public JsonResult GetByCustomerId(long customerID)
        {
            var items = _customerBankBusiness.GetByCustomerID(customerID);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, items));
        }

        
    }
}
