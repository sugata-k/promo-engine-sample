public interface IPromoRepository
{
    Task<Promotion> GetPromo(string code);
    Task<bool> TryConsumePromo(string promoId);
}