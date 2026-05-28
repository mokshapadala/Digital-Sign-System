using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace DigitalSign.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public ApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;

            _httpClient.BaseAddress =
                new Uri(_config["ApiSettings:BaseUrl"]);
        }

        // ================= POST =================
        public async Task<T> PostAsync<T>(string url, object data)
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }

            if (typeof(T) == typeof(object))
                return default;

            var result = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(result,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // ================= GET WITH AUTH =================
        public async Task<T> GetWithAuthAsync<T>(string url, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }

            return await response.Content.ReadFromJsonAsync<T>(
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }

        // ================= POST WITH AUTH =================
        public async Task<T> PostWithAuthAsync<T>(string url, object data, string token)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url);

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            request.Content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(data),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(request);

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                if (string.IsNullOrWhiteSpace(result))
                    result = $"Error: {response.StatusCode}";

                throw new Exception(result);
            }

            if (typeof(T) == typeof(string))
            {
                return (T)(object)result;
            }

            return System.Text.Json.JsonSerializer.Deserialize<T>(result);
        }
    }
}