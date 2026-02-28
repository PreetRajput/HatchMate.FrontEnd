using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Diagnostics;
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
            _httpClient = new HttpClient { BaseAddress = new Uri("http://192.168.1.35:5000/") };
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
            Debug.WriteLine($"[ApiService] GetPetAsync -> {(int)response.StatusCode} {body}");
            if (!response.IsSuccessStatusCode) return null;
            return JsonSerializer.Deserialize<PetNameDto>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Post user
        public async Task<bool> PostUserAsync(UserAppRelatedInfoDto user)
        {
            var response = await _httpClient.PostAsJsonAsync("api/users", user);
            return response.IsSuccessStatusCode;
        }

        // Post task
        public async Task<bool> PostTaskAsync(TaskListDto task)
        {
            try
            {
                foreach (var item in task.Tasks)
                {
                    Console.WriteLine("ummmm :", item);
                }
                var response = await _httpClient.PostAsJsonAsync("api/task", task);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return false;
            }

        }

        // Retrieve user tasks
        public async Task<List<TaskItemDto>?> RetrieveUserTasksAsync()
        {
            return  await _httpClient.GetFromJsonAsync<List<TaskItemDto>?>("api/task");
        }

        public async Task<bool> UpdateTaskToCompletedAsync(TasksIdDto dto)
        {
            var response = await _httpClient.PatchAsJsonAsync("api/task", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTaskAsync(Guid id)
        {
            var res = await _httpClient.DeleteAsync($"api/task/{id}");
            return res.IsSuccessStatusCode;
        }
    }
}
