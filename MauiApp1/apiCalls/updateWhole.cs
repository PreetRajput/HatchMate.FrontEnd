using models.Dtos;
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
        public string auth_token= "auth_token";
        public updateWhole()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://192.168.1.12:5000/") };


            

        }
        public async Task<bool> updateDocument(UserAppRelatedInfoDto user)
        {

            string token = await SecureStorage.GetAsync(auth_token);
           
                // Only at initialization, before any requests
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"/api/Users/{user.Id}", user);
            return response.IsSuccessStatusCode;
        }
    }
}
