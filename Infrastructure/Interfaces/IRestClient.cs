interface RestClient
{
    Task<HttpResponseMessage> GetAsync(string url);
    Task<HttpResponseMessage> PostAsync(string url, HttpContent content);
    // Add other HTTP methods as needed (PutAsync, DeleteAsync, etc.)
}