using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.IServices;
using ApiPanelRodriguezZapata.Settings;
using Domain.Users;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ApiPanelRodriguezZapata.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSetting _jwt;

        public TokenService(IOptions<JwtSetting> jwt)
        {
            _jwt = jwt.Value;
        }

        public TimeSpan MaxSession => TimeSpan.FromHours(_jwt.MaxSessionHours);

        public (string Token, DateTime ExpiresAt) CreateToken(User user, DateTime sessionStart)
        {
            var expiresAt = new[] { DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes), sessionStart + MaxSession }.Min();
            var claims = new[]
            {
                new Claim("sub", user.Id.ToString()),
                new Claim("email", user.Email),
                new Claim("name", string.Join(" ", new[] { user.FirstName, user.MiddleName, user.LastName, user.SecondLastName }.Where(x => !string.IsNullOrWhiteSpace(x)))),
                new Claim("tv", user.TokenVersion.ToString()),
                new Claim("sat", new DateTimeOffset(sessionStart, TimeSpan.Zero).ToUnixTimeSeconds().ToString())
            };
            var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims, expires: expiresAt, signingCredentials: credentials);
            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }

        public string CreateActionToken(User user, string purpose, TimeSpan lifetime)
        {
            var claims = new[]
            {
                new Claim("sub", user.Id.ToString()),
                new Claim("email", user.Email),
                new Claim("tv", user.TokenVersion.ToString())
            };
            var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(_jwt.Issuer, ActionAudience(purpose), claims, expires: DateTime.UtcNow.Add(lifetime), signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public ActionToken? ReadActionToken(string token, string purpose)
        {
            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _jwt.Issuer,
                ValidateAudience = true,
                ValidAudience = ActionAudience(purpose),
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.FromSeconds(30)
            };

            try
            {
                var principal = new JwtSecurityTokenHandler { MapInboundClaims = false }.ValidateToken(token, parameters, out _);
                var id = int.Parse(principal.FindFirst("sub")!.Value);
                var email = principal.FindFirst("email")!.Value;
                var version = int.Parse(principal.FindFirst("tv")!.Value);
                return new ActionToken { UserId = id, Email = email, TokenVersion = version };
            }
            catch (Exception ex) when (ex is SecurityTokenException or ArgumentException or FormatException or NullReferenceException)
            {
                return null;
            }
        }

        private string ActionAudience(string purpose) => $"{_jwt.Audience}:{purpose}";
    }
}
