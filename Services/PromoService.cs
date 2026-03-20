public class PromoService : IPromoService
{
    private readonly IPromotionRepository _repo;
    private readonly IIdempotencyService _idempotency;

    public PromoService()
    {
        // Use Dependency Injection
    }

    public async Task<List<PromotionResult>> ConsumePromotionsAsync(List<OrderRequest> orders)
    {
        var results = new List<PromotionResult>();

        foreach (var order in orders)
        {
            // Idempotency check
            if (_idempotency.IsProcessed(order.RequestId))
            {
                results.Add(new PromotionResult(order.OrderId, "Already Processed"));
                continue;
            }

            var promo = await _repo.GetPromotion(order.PromoCode);

            if (promo == null || promo.IsConsumed)
            {
                results.Add(new PromotionResult(order.OrderId, "Invalid or Already Used"));
                continue;
            }
            

            var success = await _repo.TryConsumePromotion(promo.Id);

            if (success)
            {
                results.Add(new PromotionResult(order.OrderId, "Success"));
                _idempotency.MarkProcessed(order.RequestId);
            }
            else
            {
                results.Add(new PromotionResult(order.OrderId, "Error Consuming Promo"));
            }
        }

        return results;
    }
}