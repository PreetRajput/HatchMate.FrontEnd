using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json; // for PostAsJsonAsync
using System.Threading.Tasks;
using models.Dtos;
namespace MauiApp1.apiCalls
{
    internal class postData
    {
        public readonly HttpClient _httpClient;
        public postData()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://192.168.1.5:5000/") };
        }
        public async Task<bool> addUserInfo(UserAppRelatedInfoDto user)
        {
            string token = Preferences.Get("auth_token", string.Empty);
            if (!string.IsNullOrEmpty(token))
            {
                Console.WriteLine("yayyyyyyyyyyyyYYYYYYYAUIOASDIUASHD");
                // Only at initialization, before any requests
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            HttpResponseMessage response = await  _httpClient.PostAsJsonAsync("api/Users",user);
            return response.IsSuccessStatusCode;
        }

    }
}
