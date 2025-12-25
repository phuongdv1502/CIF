using CIFService.Business.IBusiness;
using CIFService.Common;
using CIFService.Common.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CIFService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {

        private readonly ILogger<AuthController> _logger;

        private readonly AppSettings _appSetting;
        private readonly ILOSBusiness _iLOSBusiness;

        public AuthController(ILogger<AuthController> logger, IOptions<AppSettings> appSetting, ILOSBusiness lOSBusiness)
        {
            _logger = logger;
            _appSetting = appSetting.Value;
            _iLOSBusiness = lOSBusiness;
        }


        [HttpPost("token")]
        public ActionResult GetToken([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(ResponseFactory.GetResponse(ConstantResponseCode.INVALID_INPUT, ConstantResponseMessage.INVALID_INPUT));
            }
            //Check user here
            if (!request.UserName.Equals("api") || !request.Password.Equals("123456"))
            {
                return Unauthorized("Không tìm thấy thông tin người dùng trong hệ thống");
            }

            // symmetric security key
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_appSetting.Secret));

            // signing credentials
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256Signature);

            //User, role and permision
            var role = "BasicUser";
            var claims = new[]
            {
                new Claim(ClaimTypes.Name,request.UserName),
                new Claim(ClaimTypes.Role, role)
            };

            // create token
            var shouldAddAudienceClaim = string.IsNullOrWhiteSpace(claims?.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Aud)?.Value);
            var jwtToken = new JwtSecurityToken(
                _appSetting.Issuer,
                shouldAddAudienceClaim ? _appSetting.Audience : string.Empty,
                //claims,
                expires: DateTime.Now.AddMinutes(_appSetting.MinuteExpiredToken),
                signingCredentials: signingCredentials);

            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);

            return Ok(accessToken);
        }
        [HttpGet]
        public async Task<bool> UpdateLos()
        {
            return await _iLOSBusiness.UpdateProfileToLos(new Entities.Models.Request.SyncCifUpdateCustomerRequestModel());
        }

    }

    public class LoginRequest
    {
        [Required]
        [JsonPropertyName("username")]
        public string UserName { get; set; }

        [Required]
        [JsonPropertyName("password")]
        public string Password { get; set; }
    }
}
