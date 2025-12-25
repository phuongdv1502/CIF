using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Tokens;

using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CIFService.Entities.Models.JWT;
using Newtonsoft.Json;
using System.Security.Cryptography;

namespace CIFService.Business.Filters
{
    public static class JwtManager
    {
        public const string Secret = "WVU5SE5tOHlhMmQ0U2tob2RYSnNkMGxJVW5sWlYyczk=";

        public static string GenerateToken(string username, int expireMinutes = 20)
        {
            var symmetricKey = Convert.FromBase64String(Secret);
            var tokenHandler = new JwtSecurityTokenHandler();

            var now = DateTime.Now;
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                        {
                            new Claim(ClaimTypes.Name, username)
                        }),

                Expires = now.AddMinutes(Convert.ToInt32(expireMinutes)),

                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetricKey), SecurityAlgorithms.HmacSha256Signature)
            };

            SecurityToken securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(securityToken);

            return token;
        }

        public static ClaimsPrincipal GetPrincipal(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

                if (jwtToken == null)
                    return null;

                var symmetricKey = Convert.FromBase64String(Secret);

                var validationParameters = new TokenValidationParameters()
                {
                    RequireExpirationTime = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(symmetricKey)
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out _);

                return principal;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static bool ValidateToken(string token, out string username)
        {
            username = null;

            var simplePrinciple = JwtManager.GetPrincipal(token);
            var identity = simplePrinciple?.Identity as ClaimsIdentity;

            if (identity == null)
                return false;

            if (!identity.IsAuthenticated)
                return false;

            var usernameClaim = identity.FindFirst(ClaimTypes.Name);
            username = usernameClaim?.Value;

            if (string.IsNullOrEmpty(username))
                return false;

            // More validate to check whether username exists in system

            return true;
        }

        /// <summary>
        /// Lấy thông tin từ token
        /// </summary>
        /// <param name="authorization"></param>
        /// <returns></returns>
        public static string GetInfoFromToken(System.Net.Http.Headers.AuthenticationHeaderValue authorization)
        {
            string dataRs = string.Empty;
            ValidateToken(authorization.Parameter, out dataRs);

            return dataRs;
        }

        public static Payload GetPayload(System.Net.Http.Headers.AuthenticationHeaderValue authorization, System.Net.Http.Headers.AuthenticationHeaderValue refreshToken = null)
        {
            try
            {
                string token = authorization.Parameter;
                string key1 = token.Split(".")[1];
                var payload = Base64UrlEncoder.Decode(key1);
                var result = JsonConvert.DeserializeObject<Payload>(payload);
                if (refreshToken != null)
                {
                    result.refreshtoken = refreshToken.Parameter;
                }

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static bool VerifyToken(string token)
        {
            try
            {
                string[] parts = token.Split(".");
                var header = parts[0];
                var payload = parts[1];
                var signature = parts[2];

                byte[] bytesToSign = Encoding.UTF8.GetBytes(string.Join(".", header, payload));
                byte[] secret = Encoding.UTF8.GetBytes(Secret);

                var alg = new HMACSHA256(secret);
                var hash = alg.ComputeHash(bytesToSign);

                var computedSignature = Convert.ToBase64String(hash);

                return signature == computedSignature;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static dynamic GetPayLoadByToken(string accessToken)
        {
            string payload = Base64UrlEncoder.Decode(accessToken.Split(".")[1]);
            return JsonConvert.DeserializeObject<dynamic>(payload);
        }

        public static Payload GetPayload(string token)
        {
            string key1 = token.Split(".")[1];
            var payload = Base64UrlEncoder.Decode(key1);
            return JsonConvert.DeserializeObject<Payload>(payload);
        }

    }
}
