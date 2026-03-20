public class IdempotencyService : IIdempotencyService
{
    private HashSet<string> _processedRequests = new();


    public bool IsProcessed(string requestId)
    {
        return _processedRequests.Contains(requestId);
    }

    public void MarkProcessed(string requestId)
    {
        _processedRequests.Add(requestId);
    }
}