using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1.apiCalls
{
    internal class updateWhole
    {
        public readonly HttpClient _httpClient;
        public updateWhole()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://192.168.1.12:5000/") };


            

        }
        public async Task<bool> updateDocument(userDetails user)
        {
            string token = Preferences.Get("auth_token", string.Empty);
            if (!string.IsNullOrEmpty(token))
            {
                Console.WriteLine("yayyyyyyyyyyyyYYYYYYYAUIOASDIUASHD");
                // Only at initialization, before any requests
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"/api/Users/{user.id}", user);
            return response.IsSuccessStatusCode;
        }
    }
}
