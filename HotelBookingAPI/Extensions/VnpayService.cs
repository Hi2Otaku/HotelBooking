using VNPAY.NET;
using VNPAY.NET.Models;

namespace HotelBookingAPI.Extensions
{
    public class VnpayService
    {
        private readonly IVnpay _vnpay;
        private readonly IConfiguration _configuration;

        private const string VnpaySection = "Vnpay";
        private readonly string tmnCode;
        private readonly string hashSecret;
        private readonly string baseUrl;
        private readonly string defaultCallbackUrl;

        public VnpayService(IVnpay vnpay, IConfiguration configuration, string? callbackUrl = null)
        {
            this._vnpay = vnpay;
            this._configuration = configuration;

            var configSection = _configuration.GetSection(VnpaySection);

            tmnCode = configSection["TmnCode"] ?? throw new ArgumentNullException("TmnCode is not configured in Vnpay settings.");
            hashSecret = configSection["HashSecret"] ?? throw new ArgumentNullException("HashSecret is not configured in Vnpay settings.");
            baseUrl = configSection["BaseUrl"] ?? throw new ArgumentNullException("BaseUrl is not configured in Vnpay settings.");
            defaultCallbackUrl = configSection["CallbackUrl"] ?? throw new ArgumentNullException("CallbackUrl is not configured in Vnpay settings.");

            _vnpay.Initialize(tmnCode, hashSecret, baseUrl, string.IsNullOrEmpty(callbackUrl) ? defaultCallbackUrl : callbackUrl);
        }

        public string GetPaymentUrl(PaymentRequest request)
        {
            return _vnpay.GetPaymentUrl(request);
        }

        public PaymentResult GetPaymentResult(IQueryCollection query)
        {
            return _vnpay.GetPaymentResult(query);
        }
    }

}
