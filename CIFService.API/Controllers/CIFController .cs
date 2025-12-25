using AutoMapper;
using CIFService.API.Controllers;
using CIFService.Business;
using CIFService.Business.IBusiness;
using CIFService.Common;
using CIFService.Common.Response;
using CIFService.Common.Utils;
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
using System.Threading.Tasks;

namespace CIFService.Api.Controllers
{
    ///<summary>Quản lý thông tin tổng thể</summary>
    [ApiController]
    //[Authorize]
    [Route("api/[controller]")]
    public class CIFController : ApiControllerBase
    {

        private readonly ILogger<CIFController> _logger;
        private readonly ICIFBusiness _cifBusiness;
        private readonly AppSettings _appSetting;
        private readonly IMapper _mapper;

        public CIFController(ILogger<CIFController> logger, ICIFBusiness cifBusiness, IMapper mapper)
        {
            _logger = logger;
            _cifBusiness = cifBusiness;
            _mapper = mapper;
        }

        /// <summary>Tra cứu thông tin theo mã CIF</summary>
        /// <param name="cifCode">Mã cif của khách hàng</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        [AllowAnonymous]
        [HttpGet("GetByCifCode")]
        public JsonResult GetByCifCode(string cifCode)
        {
            if (string.IsNullOrEmpty(cifCode))
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));

            var item = _cifBusiness.GetByCifCode(cifCode);

            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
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
        [HttpGet("Filter")]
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

            var item = _cifBusiness.Filter(cifCode, identifyCode, identifyType, customerName, birthday);
            _logger.LogInformation("okokokok");
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));

        }

        /// <summary>
        /// Tạo thông tin hồ sơ khách hàng.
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
        /// <param name="item"></param>
        /// <returns>A true/false</returns>
        /// <response code="true">Returns the newly created item</response>
        /// <response code="false">If the item is null</response>      
        [AllowAnonymous]
        [HttpPost("Add")]
        public JsonResult Add(CIFRequest item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }
            var result = _cifBusiness.Add(item);
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_ADDED, new
            {
                Name = item.profile.Name,
                Birthday = item.profile.Birthday,
                Phone = item.profile.PrimaryPhone,
                Data = result.CIFCODE,
                CompanyId = result.CompanyId,
                Message = ConstantResponseMessage.MSG_RECORD_ADDED
            }));
        }

        /// <summary>
        /// Cập nhật thông tin hồ sơ khách hàng.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerProfile/Update
        ///     {
        ///        
        ///     }
        ///
        /// </remarks>
        /// <param name="item"></param>
        /// <returns>A true/false</returns>
        /// <response code="true">Returns the newly created item</response>
        /// <response code="false">If the item is null</response>    
        [AllowAnonymous]
        [HttpPost("Update")]
        public JsonResult Update(CIFRequest item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }
            var result = _cifBusiness.Update(item);
            Response.StatusCode = (int)HttpStatusCode.OK;
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.RECORD_UPDATED, new
            {
                Name = item.profile.Name,
                Birthday = item.profile.Birthday,
                Phone = item.profile.PrimaryPhone,
                Data = result.CIFCODE,
                CompanyId = result.CompanyId,
                Message = ConstantResponseMessage.MSG_RECORD_UPDATED
            }));
        }

        /// <summary>
        /// Cập nhật hoặc tạo mới thông tin hồ sơ khách hàng.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /CustomerProfile/UpdateOrCreate
        ///     {
        ///        
        ///     }
        ///
        /// </remarks>
        /// <param name="item"></param>
        /// <returns>A true/false</returns>
        /// <response code="true">Returns the newly created item</response>
        [AllowAnonymous]
        [HttpPost("UpdateOrCreate")]
        public JsonResult UpdateOrCreate(CIFRequest item)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT, ModelState));
            }

            var result = _cifBusiness.UpdateOrCreate(item);
            Response.StatusCode = (int)HttpStatusCode.OK;
            string message = "";
            string message2 = "";
            if (result.Action == "INSERT")
            {
                message = ConstantResponseMessage.RECORD_ADDED;
                message2 = ConstantResponseMessage.MSG_RECORD_ADDED;
            }
            if (result.Action == "UPDATE")
            {
                message = ConstantResponseMessage.RECORD_UPDATED;
                message2 = ConstantResponseMessage.MSG_RECORD_UPDATED;
            }
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, message, new
            {
                Data = result.CIFCODE,
                CompanyId = result.CompanyId,
                Message = message2
            }));
        }
        /// <summary>History</summary>
        [AllowAnonymous]
        [HttpGet("History")]
        public JsonResult History(string cifCode)
        {
            var item = _cifBusiness.History(cifCode);
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
        [HttpGet("SearchCustomerMultiKey")]
        public async Task<List<SearchCustomerResponseModel>> SearchCustomerMultiKey([FromQuery] SearchCustomerRequestModel request) => await _cifBusiness.SearchCustomerMultiKey(request);
        [HttpGet("GetByToken")]
        public JsonResult GetByToken(string cifCode)
        {
            var payload = GetPayload();
            if ((payload == null || string.IsNullOrEmpty(payload.username)) && string.IsNullOrEmpty(cifCode))
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.MSG_CIFCODE_NOTFOUND, ModelState));
            var cifCodeParam = payload != null && !string.IsNullOrEmpty(payload.username) ? payload.username : cifCode;
            var result = _cifBusiness.GetByTokenCifCode(cifCodeParam);
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, result));
        }
        [HttpGet("search-customer-moblie")]
        public async Task<IEnumerable<SearchCustomerMobileItem>> SearchCustomerMobile([FromQuery] SearchCustomerMobileRequest request) => await _cifBusiness.SearchCustomerMobile(request);
        /// <summary>
        /// Lấy số điện thoại chính của Kh theo Cifcode
        /// </summary>
        /// <param name="cifCode"></param>
        /// <returns></returns>
        [HttpGet("SearchPrimaryPhone")]
        public JsonResult SearchPrimaryPhoneByCifCode(string cifCode)
        {
            var item = _cifBusiness.SearchPrimaryPhoneByCifCode(cifCode);
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, item));
        }
        /// <summary>Tra cứu thông tin hồ sơ khách hàng</summary>
        /// <param name="identifyCode">Mã định danh</param>
        /// <param name="identifyType">Loại giấy tờ: 0: tất cả; 1: CMND; 2: CCCD; 3: Hộ chiếu; 4: GPLX; 5: Giấy tờ quân đội</param>
        /// <param name="CustomerName">Tên khách hàng</param>
        /// <param name="Birthday">Ngày sinh (dd/MM/yyyy)</param>
        /// <param name="ContactCode">Số điện thoại</param>
        /// <param name="Account">Số tài khoản ngân hàng</param>
        /// <param name="ClientType">Loại khách hàng</param>
        /// <param name="phone">SĐT chính khách hàng</param>
        /// <param name="cifCode">Mã khách hàng</param>
        /// <remarks>
        /// Dùng cho tra cứu theo từng hồ sơ
        /// </remarks>
        /// <returns>Thông tin hồ sơ của khách hàng</returns>
        [HttpGet("Search")]
        public JsonResult Search([FromQuery] SearchRequest request)
        {
            if (!string.IsNullOrEmpty(request.Birthday) && !request.Birthday.Contains("/") || (string.IsNullOrEmpty(request.IdentifyCode) 
                && string.IsNullOrEmpty(request.CustomerName) && string.IsNullOrEmpty(request.Account) 
                && string.IsNullOrEmpty(request.ClientType) && string.IsNullOrEmpty(request.Phone) && string.IsNullOrEmpty(request.CifCode)))
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));
            }
            request.IdentifyCode = Utils.RemoveSpecialCharacters(request.IdentifyCode);
            request.CustomerName = Utils.RemoveSpecialCharacters(request.CustomerName);
            request.Account = Utils.RemoveSpecialCharacters(request.Account);
            request.ClientType = Utils.RemoveSpecialCharacters(request.ClientType);
            request.Phone = !string.IsNullOrEmpty(request.Phone) ? Utils.RemoveSpecialCharacters(request.Phone.Trim()) : request.Phone;
            request.CifCode = !string.IsNullOrEmpty(request.CifCode) ? Utils.RemoveSpecialCharacters(request.CifCode.Trim()) : request.CifCode;

            var items = _cifBusiness.Search(request.IdentifyCode, request.IdentifyType, request.CustomerName, request.Birthday, request.Account, request.ClientType, request.Phone, request.CifCode);
            _logger.LogInformation("okokokok");
            return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.SUCCESS, ConstantResponseMessage.SUCCESS, items));
        }
        [HttpPost("Verify")]
        public CIFVerifyResponse Verify(VerifyRequestModel item)
        {
            var verifyModel = new VerifyModel()
            {
                profile = _mapper.Map<CustomerProfileVerifyModel>(item.profile),
                companies = new List<CompanyVerifyModel>()
            };
            if (item.companies != null)
            {
                verifyModel.companies = _mapper.Map<List<CompanyVerifyModel>>(item.companies);
            }
            return _cifBusiness.CifVerifyUpdateOrCreate(verifyModel);
        }

        [HttpPost("get-list-customer-daily")]
        public async Task<List<CifIntoCCMResponseModel>> GetListCustomerForCCM([FromBody] List<string> lstCif) => await _cifBusiness.GetListCustomerByTime(lstCif);

    }
}
