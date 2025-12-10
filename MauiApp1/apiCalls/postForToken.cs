using CommunityToolkit.Mvvm.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MauiApp1.apiCalls
{
    internal class postForToken
    {
        public readonly HttpClient _httpClient;
        public postForToken()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://192.168.1.12:5000/") };
        }
        public async Task<string> postEmail(string userData)
        {
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"api/auth/github-login", userData);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            string json = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);
            string token = doc.RootElement.GetProperty("token").GetString();
            return token;


        }


    }

}
