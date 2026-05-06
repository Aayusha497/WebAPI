using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace SEM2WebAPI.Services
{
    public class JwtService(IConfiguration config)
    {
        public string GenerateToken() // creates token after successful login and returns it to the client, so that the client can use this token for subsequent requests to access protected resources
        {
            string secretKey = config["JWT:SecretKey"]!;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var tokenObj = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"], //yo vaneko kasko lagi banako vaera infromation dine ho, optional but dida ramro huncha for security power
                claims: [],
                signingCredentials: signingCredentials,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(config["Jwt:ExpiresInMinutes"])) //.now vaneko local time ho,  standard time garauna .utcnow 

                ); // object create garesi object vitra data halne
            string token = new JwtSecurityTokenHandler().WriteToken(tokenObj);
            return token;
        }
    }
}
