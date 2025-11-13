using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace jwt_crud_api.TokenProvider
{
    public static class TokenGenerator
    {
        public static string GenerateToken(string email)
        {
            string secret = "Excursion-Student-Refund-Baked-Heritage7-Silent-Rejoice-Rambling";
            string issuer = "API Backend";
            string audience = "API Users";
            var securityKey = Encoding.UTF8.GetBytes(secret);
            var signingKey = new SymmetricSecurityKey(securityKey);

            var claims = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Email, email)
            });

            var tokenDescription = new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Audience = audience,
                Subject = claims,
                SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
                Expires = DateTime.UtcNow.AddMinutes(30)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescription);
            return tokenHandler.WriteToken(token);


        }
    }
}
