namespace HotelBookingDesktop.Interfaces
{
    public interface ITokenStorage
    {
        string? GetToken();
        void SetToken(string token);
        void ClearToken();
    }
}
