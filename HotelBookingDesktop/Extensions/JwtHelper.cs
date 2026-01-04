using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace HotelBookingDesktop.Extensions
{
    public static class JwtHelper
    {
        public static JwtSecurityToken? ParseToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var handler = new JwtSecurityTokenHandler();

            try
            {
                return handler.ReadJwtToken(token);
            }
            catch
            {
                return null;
            }
        }

        public static string? GetClaim(string token, string claimType)
        {
            var jwt = ParseToken(token);
            return jwt?.Claims.FirstOrDefault(c => c.Type == claimType)?.Value;
        }

        public static IEnumerable<Claim> GetAllClaims(string token)
        {
            var jwt = ParseToken(token);
            return jwt?.Claims ?? Enumerable.Empty<Claim>();
        }

        public static bool IsAuthenticated(string token)
        {
            var jwt = ParseToken(token);
            if (jwt == null) return false;

            var expClaim = jwt.Claims.FirstOrDefault(c => c.Type == "exp")?.Value;
            if (expClaim == null) return false;

            if (long.TryParse(expClaim, out long expUnix))
            {
                var expTime = DateTimeOffset.FromUnixTimeSeconds(expUnix);
                return expTime > DateTimeOffset.UtcNow;
            }

            return false;
        }

        public static bool IsRole(string token, string role)
        {
            var jwt = ParseToken(token);
            if (jwt == null) return false;

            return jwt.Claims.Any(c =>
                (c.Type == ClaimTypes.Role || c.Type == "role") &&
                string.Equals(c.Value, role, StringComparison.OrdinalIgnoreCase));
        }

        public static DateTimeOffset? GetExpiration(string token)
        {
            var jwt = ParseToken(token);
            if (jwt == null) return null;

            var expClaim = jwt.Claims.FirstOrDefault(c => c.Type == "exp")?.Value;
            if (expClaim == null) return null;

            if (long.TryParse(expClaim, out long expUnix))
            {
                return DateTimeOffset.FromUnixTimeSeconds(expUnix);
            }

            return null;
        }

        public static string? GetUsername(string token)
        {
            return GetClaim(token, ClaimTypes.Name) ?? GetClaim(token, "name");
        }

        public static string? GetEmail(string token)
        {
            return GetClaim(token, ClaimTypes.Email) ?? GetClaim(token, "email");
        }

        public static string? GetUserId(string token)
        {
            return GetClaim(token, ClaimTypes.NameIdentifier) ?? GetClaim(token, "sub");
        }
    }
}
