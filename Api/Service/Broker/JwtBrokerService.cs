using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EmployeeLeaveRequestSystem.Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Model.Enum;
using Api.Model.Contract;

namespace EmployeeLeaveRequestSystem.Api.Service.Broker.JwtBrokerService
{
    public class JwtBrokerService(IHttpContextAccessor httpContextAccessor) : IJwtBrokerService
    {
        private const string JwtKey = "this-is-a-very-secret-key-at-least-32-characters!";
        private const string JwtIssuer = "employee-leave-request-system";
        private const string JwtAudience = "employee-leave-request-system-client";

        public string GenerateToken(int employeeId, RoleEnum role)
        {
            SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(JwtKey));
            SigningCredentials credentials = new(securityKey, SecurityAlgorithms.HmacSha256);

            Claim[] claims =
            [
                new Claim("employeeId", employeeId.ToString()),
                new Claim("role", role.ToString())
            ];

            JwtSecurityToken token = new(
                issuer: JwtIssuer,
                audience: JwtAudience,
                claims: claims,
                expires: DateTime.Now.AddHours(24),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public TokenPayload GetPayloadFromHttpContext()
        {
            string? authorization = httpContextAccessor?.HttpContext?.Request?.Headers.Authorization.FirstOrDefault();

            if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer "))
                throw new InvalidOperationException("Authorization header missing or malformed");

            string tokenString = authorization["Bearer ".Length..].Trim();
            JsonWebToken token = new(tokenString);

            Claim employeeIdClaim = token.Claims.FirstOrDefault(c => c.Type == "employeeId") ?? throw new InvalidOperationException("Employee ID claim not found in token");
            Claim roleClaim = token.Claims.FirstOrDefault(c => c.Type == "role") ?? throw new InvalidOperationException("Role claim not found in token");

            return new TokenPayload
            {
                EmployeeId = int.Parse(employeeIdClaim.Value),
                Role = roleClaim.Value
            };
        }
    }
}
