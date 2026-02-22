using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using models.Dtos;

namespace MauiApp1.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _httpClient;

        public AuthApiService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5000/") };
        }

        public async Task<UserAuthResponseDto?> GetTokenAsync(UserEmailDto user)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/github-login", user);
                var content = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"[AuthApiService] GetTokenAsync failed: {(int)response.StatusCode} {content}");
                    return null;
                }

                var dto = JsonSerializer.Deserialize<UserAuthResponseDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return dto;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AuthApiService] Exception: {ex}");
                return null;
            }
        }
    }
}
