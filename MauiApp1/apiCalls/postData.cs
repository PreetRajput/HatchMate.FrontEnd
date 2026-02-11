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
            _httpClient = new HttpClient { BaseAddress = new Uri("http://192.168.1.34:5000/") };
        }
        public async Task<bool> addUserInfo(UserAppRelatedInfoDto user)
        {
            string token =  await SecureStorage.GetAsync("auth_token");
            if (!string.IsNullOrEmpty(token))
            {
                Console.WriteLine("asdasdas");
                Console.WriteLine(token);
                // Only at initialization, before any requests
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            HttpResponseMessage response = await  _httpClient.PostAsJsonAsync("api/users", user);
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine(response.StatusCode);
            Console.WriteLine(body);
            return response.IsSuccessStatusCode;
        }

    }
}
