using HotelBookingDesktop.Interfaces;
using System.IdentityModel.Tokens.Jwt;

namespace HotelBookingDesktop.Extensions
{
    public class TokenStorage : ITokenStorage
    {
        private string? _token;
        private DateTimeOffset? _expiresAt;

        public void SetToken(string token)
        {
            _token = token;
            _expiresAt = ExtractExpiry(token);
        }

        public string? GetToken()
        {
            if (_token == null || _expiresAt == null || DateTimeOffset.UtcNow >= _expiresAt)
            {
                ClearToken();
                return null;
            }

            return _token;
        }

        public void ClearToken()
        {
            _token = null;
            _expiresAt = null;
        }

        private DateTimeOffset? ExtractExpiry(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var expUnix = jwt.Payload.Exp;

                return expUnix.HasValue
                    ? DateTimeOffset.FromUnixTimeSeconds(expUnix.Value)
                    : DateTimeOffset.UtcNow.AddHours(1);
            }
            catch
            {
                
                return DateTimeOffset.UtcNow.AddHours(1);
            }
        }
    }
}
