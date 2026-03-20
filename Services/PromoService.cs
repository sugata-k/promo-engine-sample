public class PromoService : IPromoService
{
    private readonly IPromotionRepository _repo;
    private readonly IEventPublisher _publisher;
    private readonly IIdempotencyService _idempotency;

    public PromoService()
    {
        // Use Dependency Injection
    }

    public async Task<List<PromoResult>> ConsumePromotionsAsync(List<OrderRequest> orders)
    {
        var results = new List<PromoResult>();

        foreach (var order in orders)
        {
            // Idempotency check
            if (_idempotency.IsProcessed(order.RequestId))
            {
                results.Add(new PromoResult(order.OrderId, "Already Processed"));
                continue;
            }

            var promo = await _repo.GetPromotion(order.PromoCode);

            if (promo == null || promo.IsConsumed)
            {
                results.Add(new PromoResult(order.OrderId, "Invalid or Already Used"));

                await _publisher.PublishAsync(new FailedPromoEvent
                {
                    OrderId = order.OrderId,
                    PromoCode = order.PromoCode,
                    Reason = "Invalid or consumed Promo",
                    FailedAt = DateTime.UtcNow
                });

                continue;
            }
            

            var success = await _repo.TryConsumePromotion(promo.Id);

            if (success)
            {
                results.Add(new PromoResult(order.OrderId, "Success"));
                _idempotency.MarkProcessed(order.RequestId);
            }
            else
            {
                results.Add(new PromoResult(order.OrderId, "Error Consuming Promo"));

                await _publisher.PublishAsync(new FailedPromoEvent
                {
                    OrderId = order.OrderId,
                    PromoCode = order.PromoCode,
                    Reason = "Error consuming Promo",
                    FailedAt = DateTime.UtcNow
                });
            }
        }

        return results;
    }
}