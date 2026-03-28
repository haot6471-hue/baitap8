using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace BookFormApp.Helpers
{
    public static class ApiHelper
    {
        private const string BaseUrl = "http://localhost:9999/api";
        private static readonly HttpClient client = new HttpClient();

        public static async Task<System.Collections.Generic.List<T>> GetAsync<T>(string endpoint)
        {
            var res = await client.GetStringAsync(BaseUrl + "/" + endpoint);
            return JsonConvert.DeserializeObject<System.Collections.Generic.List<T>>(res)
                   ?? new System.Collections.Generic.List<T>();
        }

        public static async Task<T> GetByIdAsync<T>(string endpoint, int id)
        {
            var res = await client.GetStringAsync(BaseUrl + "/" + endpoint + "/" + id);
            return JsonConvert.DeserializeObject<T>(res);
        }

        public static async Task<string> PostFormAsync(string endpoint, MultipartFormDataContent form)
        {
            var res = await client.PostAsync(BaseUrl + "/" + endpoint, form);
            return await res.Content.ReadAsStringAsync();
        }

        public static async Task<string> PutAsync<T>(string endpoint, T data)
        {
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await client.PutAsync(BaseUrl + "/" + endpoint, content);
            return await res.Content.ReadAsStringAsync();
        }

        public static async Task<string> DeleteAsync(string endpoint)
        {
            var res = await client.DeleteAsync(BaseUrl + "/" + endpoint);
            return await res.Content.ReadAsStringAsync();
        }
    }
}