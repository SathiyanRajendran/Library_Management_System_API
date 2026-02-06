using Library_Management_System.Exceptions;
using Library_Management_System.Models;
using Library_Management_System.Services.Interfaces;
using Library_Management_System.UOW.Implementations;
using Library_Management_System.UOW.Interaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Security.Claims;
using System.Text;

namespace Library_Management_System.Services.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _uow;
        public TokenService(IConfiguration configuration, IUnitOfWork uow)
        {
            _configuration = configuration;
            _uow = uow;
        }
        public async Task<string> GenerateTokenAsync(User user)
        {
            var role = await _uow.Roles
                        .GetRoleWithPermissionsAsync(user.Role);
            if (role == null)
                throw new NotFoundException("Role not found");
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, role.Name),
                //REMOVE hardcoded permission claims
                //new Claim("permission", "Book.Read"),
                //new Claim("permission", "Book.Manage"),

            };

            //Dynamic Permission mapping with claims
            foreach(var rp in role.RolePermissions)
            {
                claims.Add(new Claim("permission", rp.Permission.Name));
            }

            var keyValue = _configuration["JwtSettings:Key"];
            if (string.IsNullOrWhiteSpace(keyValue))
                throw new InvalidOperationException("JWT signing key is missing");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"])
            );
           


            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(_configuration["JwtSettings:ExpiryMinutes"])
                ),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
