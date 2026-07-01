using BearingManagementApp.Shared;
using BearingManagementApp.Shared.Services;
using System.Net.Http.Json;

namespace BearingManagementApp.Server.Services
{
    public class BearingDataService(HttpClient httpClient) : IDataService
    {
        public async Task<IEnumerable<Bearing>> GetBearingsAsync()
        {
            var response = await httpClient.GetFromJsonAsync<IEnumerable<Bearing>>("api/bearings");
            return response ?? [];
        }

        public async Task<Bearing?> GetBearingAsync(Guid id)
        {
            return await httpClient.GetFromJsonAsync<Bearing>($"api/bearings/{id}");
        }

        public async Task<Bearing?> CreateBearingAsync(Bearing bearing)
        {
            var response = await httpClient.PostAsJsonAsync("api/bearings", bearing);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Bearing>();
        }

        public async Task<bool> UpdateBearingAsync(Bearing bearing)
        {
            var method = new HttpMethod("PATCH");
            var request = new HttpRequestMessage(method, $"api/bearings") { Content = JsonContent.Create(bearing) };
            var response = await httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteBearingAsync(Guid id)
        {
            var response = await httpClient.DeleteAsync($"api/bearings/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
