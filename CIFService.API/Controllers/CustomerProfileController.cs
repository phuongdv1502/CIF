using CIFService.Business;
using CIFService.Common;
using CIFService.Common.Response;
using CIFService.Common.Utils;
using CIFService.Entities;
using CIFService.Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;


namespace CIFService.Api.Controllers
{
    [ApiController]
    //[Authorize]
    [Route("api/")]
    public class CustomerProfileController : ControllerBase
    {

        private readonly ILogger<CustomerProfileController> _logger;
        private readonly ICustomerProfileBusiness _customerProfileBusiness;
        private readonly AppSettings _appSetting;

        public CustomerProfileController(ILogger<CustomerProfileController> logger, ICustomerProfileBusiness customerProfileBusiness)
        {
            _logger = logger;
            _customerProfileBusiness = customerProfileBusiness;
        }

        /// <summary>
        /// Creates a CustomerProfile.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerProfile/Add
        ///     {
        ///        
        ///     }
        ///
        /// </remarks>
        /// <param name="item">CustomerProfile</param>
        /// <returns>Trả về mã CIFCODE</returns>
        /// <response code="true">Returns the newly created item</response>
        /// <response code="false">If the item is null</response>            
        [HttpPost("[controller]")]
        public JsonResult Add(CustomerProfile item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }
            string CIFCODE = "";
            var result = _customerProfileBusiness.Add(out  CIFCODE, item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED, new
                {
                    Data = CIFCODE
                }));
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
        [HttpPut("[controller]/{id}")]
        public JsonResult Update(int id, CustomerProfile item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }
            item.ID = id;
            var result = _customerProfileBusiness.Update(item);
            if (result)
            {
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
            }
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        }
        ///// <summary>API xóa thông tin CustomerProfile</summary>
        ///// <param name="id">Mã ID của CustomerProfile</param>
        ///// <remarks>
        ///// Dùng để xóa CustomerProfile
        ///// </remarks>
        ///// <returns>Trạng thái thành công hay không thành công</returns>
        [HttpDelete("[controller]/{id}")]
        public JsonResult Delete(int id)
        {
            if (id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerProfileBusiness.Get(id);
            if(item!=null)
            {
                item.Status = 0;
                var result = _customerProfileBusiness.Update(item);
                if (result)
                {
                    Response.StatusCode = (int)HttpStatusCode.OK;
                    return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
                }
                Response.StatusCode = (int)HttpStatusCode.OK;
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));
            } else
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

        //    var result = _customerProfileBusiness.Delete(id);
        //    if (result)
        //    {
        //        Response.StatusCode = (int)HttpStatusCode.OK;
        //        return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED));
        //    }
        //    Response.StatusCode = (int)HttpStatusCode.OK;
        //    return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.RECORD_ADDED_FAIL, ConstantResponseMessage.RECORD_ADDED_FAIL));

        //}


        //[AllowAnonymous]
        [HttpGet("[controller]/Get")]
        public JsonResult Get(long id)
        {
            if(id < 0)
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerProfileBusiness.Get(id);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }

        /// <summary>Lấy thông tin hồ sơ theo CIF code khách hàng</summary>
        /// <param name="cifCode">Mã CIF code của khách hàng</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        /// 
        [HttpGet("[controller]/GetByCifCode")]
        public JsonResult GetByCifCode(string cifCode)
        {
            if (string.IsNullOrEmpty(cifCode))
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerProfileBusiness.GetByCifCode(cifCode);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
        /// <summary>Lấy danh sách phân trang hồ sơ khách hàng</summary>
        /// <param name="conditionsSearch">Model điều kiện tìm kiếm </param>
        /// <param name="currentPage">Trang muốn hiển thị</param>
        /// <param name="pageSize">Số bản ghi của trang</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Trả về danh sách CustomerProfile</returns>
        [HttpPost("[controller]/GetPaging")]
        public JsonResult GetPaging(SearhCustomerProfileModel conditionsSearch, int currentPage = 1, int pageSize = 50)
        {
            
            int totalPage = 0;
            var items = _customerProfileBusiness.GetPaging(out totalPage, conditionsSearch);
            _logger.LogInformation("okokokok");
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS,  new
            {
                Total = totalPage,
                Data = items
            }));
        }
        /// <summary>Tra cứu thông tin hồ sơ khách hàng theo điều điện</summary>
        /// <param name="identifyCode">Mã định danh</param>
        /// <param name="identifyType">Loại giấy tờ: 0: tất cả; 1: CMND; 2: CCCD; 3: Hộ chiếu; 4: GPLX; 5: Giấy tờ quân đội</param>
        /// <param name="CustomerName">Tên khách hàng</param>
        /// <param name="Birthday">Ngày sinh (dd/MM/yyyy)</param>
        /// <param name="ContactCode">Số điện thoại</param>
        /// <param name="Account">Số tài khoản ngân hàng</param>
        /// <param name="ClientType">Loại khách hàng</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        [HttpGet("[controller]/GetByIdentity")]
        public JsonResult GetByIdentity(string identifyCode, string identifyType="0", string CustomerName="", string Birthday="", string ContactCode = "", string Account="", string ClientType = "")
        {
            if (!string.IsNullOrEmpty(Birthday) && !Birthday.Contains("/") || (string.IsNullOrEmpty(identifyCode) && string.IsNullOrEmpty(CustomerName) && string.IsNullOrEmpty(ContactCode) && string.IsNullOrEmpty(Account) && string.IsNullOrEmpty(ClientType)))
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));
            }    
                

            if (string.IsNullOrEmpty(identifyCode)) identifyCode = string.Empty;
            if (string.IsNullOrEmpty(identifyType)) identifyType = "0";
            if (string.IsNullOrEmpty(CustomerName)) CustomerName = string.Empty;
            if (string.IsNullOrEmpty(Birthday)) Birthday = string.Empty;
            if (string.IsNullOrEmpty(ContactCode)) ContactCode = string.Empty;
            if (string.IsNullOrEmpty(Account)) Account = string.Empty;
            if (string.IsNullOrEmpty(ClientType)) ClientType = string.Empty;

            identifyCode = Utils.RemoveSpecialCharacters(identifyCode);
            CustomerName = Utils.RemoveSpecialCharacters(CustomerName);
            ContactCode = Utils.RemoveSpecialCharacters(ContactCode);
            Account = Utils.RemoveSpecialCharacters(Account);
            ClientType = Utils.RemoveSpecialCharacters(ClientType);

            var items = _customerProfileBusiness.GetByIdentity(identifyCode, identifyType, CustomerName, Birthday,  ContactCode,  Account, ClientType);
            _logger.LogInformation("okokokok");
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, items));
        }
        /// <summary>Tra cứu thông tin</summary>
        /// <param name="cifCode">Mã CIF</param>
        /// <param name="identifyCode">Mã định danh</param>
        /// <param name="identifyType">Loại giấy tờ: Tham chiếu mã code với MasterData</param>
        /// <param name="customerName">Tên khách hàng</param>
        /// <param name="birthday">Ngày sinh (dd/MM/yyyy)</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        [HttpGet("v1/[controller]/Filter")]
        public JsonResult Filter(string cifCode, string identifyCode, string identifyType, string customerName, string birthday)
        {
            if (string.IsNullOrEmpty(cifCode) && string.IsNullOrEmpty(identifyCode))
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));
            }

            if (string.IsNullOrEmpty(cifCode)) cifCode = string.Empty;
            if (string.IsNullOrEmpty(identifyCode)) identifyCode = string.Empty;
            if (string.IsNullOrEmpty(identifyType)) identifyType = string.Empty;
            if (string.IsNullOrEmpty(customerName)) customerName = string.Empty;
            if (string.IsNullOrEmpty(birthday)) birthday = string.Empty;

            identifyCode = Utils.RemoveSpecialCharacters(identifyCode);
            customerName = Utils.RemoveSpecialCharacters(customerName);

            var item = _customerProfileBusiness.Filter(cifCode, identifyCode, identifyType, customerName, birthday);
            _logger.LogInformation("okokokok");
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
        /// <summary>Tra cứu thông tin</summary>
        /// <param name="keyword">CMND, CCCD, Hộ Chiếu, hoặc số điện thoại, mã số thuế, hoặc tài khoản ngân hàng</param>
        /// <param name="customerName">Tên khách hàng</param>
        /// <param name="birthday">Ngày sinh (dd/MM/yyyy)</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        [HttpGet("v2/[controller]/Filter")]
        public JsonResult FilterV2(string keyword, string customerName, string birthday)
        {
            if (string.IsNullOrEmpty(keyword) && string.IsNullOrEmpty(customerName))
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));
            }

            if (string.IsNullOrEmpty(keyword)) keyword = string.Empty;
            if (string.IsNullOrEmpty(customerName)) customerName = string.Empty;
            if (string.IsNullOrEmpty(birthday)) birthday = string.Empty;

            keyword = Utils.RemoveSpecialCharacters(keyword);
            customerName = Utils.RemoveSpecialCharacters(customerName);

            var item = _customerProfileBusiness.FilterV2(keyword, customerName, birthday);
            _logger.LogInformation("okokokok");
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
        /// <summary>Lấy thông tin hồ sơ theo số điện thoại khách hàng</summary>
        /// <param name="phone">Số điện thoại của khách hàng</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        /// 
        [HttpGet("[controller]/GetByPhone")]
        public JsonResult GetByPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _customerProfileBusiness.GetByPhone(phone);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
    }
}
