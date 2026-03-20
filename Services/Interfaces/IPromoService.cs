interface IPromoService
{
    Task<List<PromotionResult>> ConsumePromotionsAsync(List<OrderRequest> orders);
}