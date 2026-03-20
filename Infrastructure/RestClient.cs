public class RestClient : IRestClient
{
    private readonly HttpClient _httpClient;

    public RestClient()
    {
        // use Dependency Injection to get HttpClient
    }

    public async Task<T> GetAsync<T>(string url)
    {
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<T>(content);
    }
}