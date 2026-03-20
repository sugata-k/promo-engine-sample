interface IIdempotencyService
{
    Task<bool> IsProcessed(string requestId);
    Task MarkProcessed(string requestId);
}