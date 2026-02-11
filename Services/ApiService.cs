using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using CustomerSupportWPF.Models;
using Newtonsoft.Json;

namespace CustomerSupportWPF.Services
{
    /// <summary>
    /// Core API service for making HTTP requests
    /// </summary>
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private string? _jwtToken;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7084/api/");
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        /// <summary>
        /// Set the JWT token for authenticated requests
        /// </summary>
        public void SetAuthToken(string token)
        {
            _jwtToken = token;
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        /// <summary>
        /// Clear the JWT token (logout)
        /// </summary>
        public void ClearAuthToken()
        {
            _jwtToken = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        /// <summary>
        /// GET request
        /// </summary>
        public async Task<T?> GetAsync<T>(string endpoint)
        {
            try
            {
                var response = await _httpClient.GetAsync(endpoint);
                
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    throw new UnauthorizedAccessException("Session expired. Please login again.");
                }

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleErrorResponse(content);
                    return default;
                }

                return JsonConvert.DeserializeObject<T>(content);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Network error. Please check your connection and ensure the API is running.", ex);
            }
        }

        /// <summary>
        /// POST request with body
        /// </summary>
        public async Task<T?> PostAsync<T>(string endpoint, object data)
        {
            try
            {
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(endpoint, content);

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    throw new UnauthorizedAccessException("Session expired. Please login again.");
                }

                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleErrorResponse(responseContent);
                    return default;
                }

                return JsonConvert.DeserializeObject<T>(responseContent);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Network error. Please check your connection and ensure the API is running.", ex);
            }
        }

        /// <summary>
        /// POST request returning raw string (for GUID responses)
        /// </summary>
        public async Task<string> PostAsync(string endpoint, object data)
        {
            try
            {
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(endpoint, content);

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    throw new UnauthorizedAccessException("Session expired. Please login again.");
                }

                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleErrorResponse(responseContent);
                    return string.Empty;
                }

                return responseContent.Trim('"');
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Network error. Please check your connection and ensure the API is running.", ex);
            }
        }

        /// <summary>
        /// PUT request
        /// </summary>
        public async Task<string> PutAsync(string endpoint, object? data = null)
        {
            try
            {
                HttpContent? content = null;
                if (data != null)
                {
                    var json = JsonConvert.SerializeObject(data);
                    content = new StringContent(json, Encoding.UTF8, "application/json");
                }

                var response = await _httpClient.PutAsync(endpoint, content ?? new StringContent(""));

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    throw new UnauthorizedAccessException("Session expired. Please login again.");
                }

                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleErrorResponse(responseContent);
                    return string.Empty;
                }

                return responseContent.Trim('"');
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Network error. Please check your connection and ensure the API is running.", ex);
            }
        }

        /// <summary>
        /// DELETE request
        /// </summary>
        public async Task<string> DeleteAsync(string endpoint)
        {
            try
            {
                var response = await _httpClient.DeleteAsync(endpoint);

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    throw new UnauthorizedAccessException("Session expired. Please login again.");
                }

                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleErrorResponse(responseContent);
                    return string.Empty;
                }

                return responseContent.Trim('"');
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Network error. Please check your connection and ensure the API is running.", ex);
            }
        }

        /// <summary>
        /// Handle error responses from the API
        /// </summary>
        private void HandleErrorResponse(string content)
        {
            try
            {
                var errorResponse = JsonConvert.DeserializeObject<ApiErrorResponse>(content);
                if (errorResponse?.Errors != null && errorResponse.Errors.Count > 0)
                {
                    var errorMessages = string.Join("\n", errorResponse.Errors.ConvertAll(e => e.ErrorMessage));
                    throw new Exception(errorMessages);
                }
            }
            catch (JsonException)
            {
                // If JSON parsing fails, throw the raw content
                throw new Exception(content);
            }

            throw new Exception("An unknown error occurred.");
        }
    }
}
