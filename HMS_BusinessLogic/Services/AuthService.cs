using HMS_BusinessEntities.Entities.Security_Mgmt;
using HMS_BusinessEntities.Models.Security_Mgmt;
using HMS_BusinessLogic.Interfaces;
using HMS_DataAccess.UOW;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HMS_BusinessLogic.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _config;
        public AuthService(IUnitOfWork uow, IConfiguration config) {
            _uow = uow;
            _config = config;
        }

        public async Task<string?> LoginAsync(UserDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
                return null;

            var found = await _uow.Users.FindAsync(x => x.UserName == request.UserName);
            var user = found?.FirstOrDefault();
            if (user == null)
            {
                return null;
            }

            var hasher = new PasswordHasher<User>();
            var verifyResult = hasher.VerifyHashedPassword(user, user.Password, request.Password);
            if (verifyResult == PasswordVerificationResult.Success || verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                return CreateToken(user);
            }

            return null;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            var keyString = _config.GetSection("Jwt")["Key"];
            if (string.IsNullOrEmpty(keyString))
                throw new InvalidOperationException("Jwt:Key is not configured.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            var expiresInMinutesStr = _config.GetSection("Jwt")["ExpiresInMinutes"];
            int expiresInMinutes = 60;
            if (!string.IsNullOrEmpty(expiresInMinutesStr) && int.TryParse(expiresInMinutesStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedMinutes))
            {
                expiresInMinutes = parsedMinutes;
            }

            var issuer = _config.GetSection("Jwt")["Issuer"];
            var audience = _config.GetSection("Jwt")["Audience"];

            var now = DateTime.UtcNow;
            var expires = now.AddMinutes(expiresInMinutes);

            var jwt = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(jwt);
        }
    }
}
