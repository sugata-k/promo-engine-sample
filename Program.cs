using Polly;
using Polly.Extensions.Http;
using Polly.Timeout;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddTransient<IIdempotencyService, IdempotencyService>();
builder.Services.AddScoped<IPromoService, PromoService>();
builder.Services.AddScoped<IPromotionRepository, PromotionRepository>();
builder.Services.AddSingleton<ISourceMappingService, SourceMappingService>();

builder.Services.AddHttpClient<IRestClient, RestClient>()
    .AddPolicyHandler(GetTimeoutPolicy())
    .AddPolicyHandler(GetRetryPolicy())
    .AddPolicyHandler(GetCircuitBreakerPolicy());

var app = builder.Build();

app.UseMiddleware<CustomSourceHeaderMiddleware>();

app.MapControllers();
app.Run();


//Timeout
static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy()
{
    return Policy.TimeoutAsync<HttpResponseMessage>(2);
}


//Retry
static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .Or<TimeoutRejectedException>()
        .WaitAndRetryAsync(3,retryAttempt => TimeSpan.FromMilliseconds(200 * Math.Pow(2, retryAttempt)));
}


//Circuit Breaker
static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .Or<TimeoutRejectedException>()
        .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));
}