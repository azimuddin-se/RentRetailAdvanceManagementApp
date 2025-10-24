using System.Text.Json;
using System.Text;
using RentRetailManagement.API.IService;
using RentRetailManagement.BLL.Entity;

namespace RentRetailManagement.API.Service
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest data)
        {
            var response = await _httpClient.PostAsJsonAsync(url, data);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API Error: {response.StatusCode} - {error}");
            }

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        public async Task<TResponse> GetAsync<TResponse>(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode(); // Throws if status is not 2xx

                // This is the line that is likely failing in your original code
                return await response.Content.ReadFromJsonAsync<TResponse>();
            }
            catch (HttpRequestException ex)
            {
                // Handle non-success status codes (404, 500, etc.)
                Console.WriteLine($"HTTP Request Error: {ex.Message}");
                return default(TResponse); // Or throw a custom exception
            }
            catch (System.Text.Json.JsonException ex)
            {
                // Handle bad JSON or type mismatch
                Console.WriteLine($"JSON Deserialization Error: {ex.Message}");
                return default(TResponse); // Or throw
            }
            catch (Exception ex)
            {
                // Handle other errors
                Console.WriteLine($"Generic Error in GetAsync: {ex.Message}");
                return default(TResponse); // Or throw
            }
        }
        public async Task<bool> ValidateAdminLoginAsync(string StaffId, string password)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "http://hrisapi.prangroup.com:8083/v1/Login/UserValidation");
            request.Headers.Add("S_KEYL", "RxsJ4LQdkVFTv37rYfW9b6");
            request.Headers.Add("Authorization", "Basic YXV0aDoxMlByYW5AMTIzNDU2JA==");

            var json = JsonSerializer.Serialize(new { UserName = StaffId, Password = password });
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return false;

            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return result?.successCode == "2000";
        }
    }
}
