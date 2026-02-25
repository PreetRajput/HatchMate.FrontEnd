using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using models.Dtos;

namespace MauiApp1.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private string? _token;
        private const string AuthKey = "auth_token";

        public ApiService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5000/") };
        }

        public async Task InitializeFromStorageAsync()
        {
            var token = await SecureStorage.GetAsync(AuthKey);
            if (!string.IsNullOrEmpty(token))
                SetToken(token);
        }

        public void SetToken(string token)
        {
            _token = token?.Trim().Trim('"');
            if (!string.IsNullOrEmpty(_token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
                _ = SecureStorage.SetAsync(AuthKey, _token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
        }

        public string? GetToken() => _token;

        // GetPet
        public async Task<PetNameDto?> GetPetAsync()
        {
            var response = await _httpClient.GetAsync("api/Users/pet");
            var body = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"[ApiService] GetPetAsync -> {(int)response.StatusCode} {body}");
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<PetNameDto>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Post user
        public async Task<bool> PostUserAsync(UserAppRelatedInfoDto user)
        {
            var response = await _httpClient.PostAsJsonAsync("api/users", user);
            var body = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"[ApiService] PostUserAsync -> {(int)response.StatusCode} {body}");
            return response.IsSuccessStatusCode;
        }

        // Post task
        public async Task<bool> PostTaskAsync(TaskListDto task)
        {
            var response = await _httpClient.PostAsJsonAsync("api/users/task", task);
            var body = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"[ApiService] PostTaskAsync -> {(int)response.StatusCode} {body}");
            return response.IsSuccessStatusCode;
        }

        // Retrieve user tasks
        public async Task<UserTasks?> RetrieveUserTasksAsync()
        {
            var response = await _httpClient.GetAsync("api/Users/me");
            var body = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"[ApiService] RetrieveUserTasksAsync -> {(int)response.StatusCode} {body}");
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<UserTasks>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Update user tasks
        public async Task<bool> UpdateUserInfoAsync(UserTasks user)
        {
            var response = await _httpClient.PatchAsJsonAsync("api/Users", user);
            var body = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"[ApiService] UpdateUserInfoAsync -> {(int)response.StatusCode} {body}");
            return response.IsSuccessStatusCode;
        }
    }
}
