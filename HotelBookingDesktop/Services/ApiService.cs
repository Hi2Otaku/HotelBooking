using HotelBookingDesktop.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace HotelBookingDesktop.Services
{
    public class ApiService(IHttpClientFactory httpClientFactory, ITokenStorage tokenStorage) : IApiService
    {
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly ITokenStorage _tokenStorage = tokenStorage;

        private HttpClient CreateClient()
        {
            return _httpClientFactory.CreateClient("api");
        }

        public async Task<T> GetAsync<T>(string endpoint)
        {
            var client = CreateClient();
            AddAuthorizationHeader(ref client);
            var response = await client.GetAsync(endpoint);
            return await HandleResponse<T>(response);
        }

        public async Task<T> PostAsync<T>(string endpoint, object data)
        {
            var client = CreateClient();
            AddAuthorizationHeader(ref client);
            var response = await client.PostAsJsonAsync(endpoint, data);
            return await HandleResponse<T>(response);
        }

        public async Task<T> PutAsync<T>(string endpoint, object data)
        {
            var client = CreateClient();
            AddAuthorizationHeader(ref client);
            var response = await client.PutAsJsonAsync(endpoint, data);
            return await HandleResponse<T>(response);
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            var client = CreateClient();
            AddAuthorizationHeader(ref client);
            var response = await client.DeleteAsync(endpoint);
            return response.IsSuccessStatusCode;
        }

        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Request failed: {response.StatusCode} - {error}");
            }

            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                return default!;
            }

            var jsonResponse = await response.Content.ReadFromJsonAsync<T>();
            return jsonResponse ?? throw new InvalidOperationException("Response content is null");
        }

        private void AddAuthorizationHeader(ref HttpClient client)
        {
            var authToken = _tokenStorage.GetToken();

            if (!string.IsNullOrEmpty(authToken) && client.DefaultRequestHeaders.Authorization == null)
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
            }
        }
    }
}
