using models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MauiApp1.apiCalls
{
    internal class retrieveData
    {
        public readonly HttpClient _httpClient;
        public const string auth_token = "auth_token";
        public retrieveData()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://192.168.1.12:5000/") };
        }
        public async Task<UserTasks> retrieveUserTasks()
        {
            string token = await SecureStorage.GetAsync(auth_token);
            string guidString= await SecureStorage.GetAsync("id");

            Guid userId = Guid.Parse(guidString);
                _httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                HttpResponseMessage response = await _httpClient.GetAsync($"api/Users/{userId}");
                
            if (!response.IsSuccessStatusCode)
                return null; // or handle error

            

            return response;
        }

    }
}
