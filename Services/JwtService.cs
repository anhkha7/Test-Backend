using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ProductAPI.Services
{
    public class JwtService
    {
        private readonly string _secretKey = "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
        private readonly string _issuer = "ProductAPI";
        private readonly string _audience = "ProductClient";

        public string GenerateToken(string username, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim("role", role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.Now.AddHours(24),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GetSecretKey() => _secretKey;
        public string GetIssuer() => _issuer;
        public string GetAudience() => _audience;
    }
}