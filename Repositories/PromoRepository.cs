public class PromoRepository : IPromoRepository
{
    private readonly DbContext _context;
    private static readonly SemaphoreSlim _semaphore = new(1);

    public PromoRepository()
    {
        // inject DbContext
    }

    public async Task<Promo> GetPromo(string code)
    {
        return await _context.Promos.FirstOrDefaultAsync(p => p.Code == code);
    }


    public async Task<bool> TryConsumePromo(string promoId)
    {
        //  this is better handled with a distributed lock in a real-world scenario (e.g., Redis lock) to ensure atomicity across multiple instances of the service  
        await _semaphore.WaitAsync(); 
        try
        {
            var promo = await _context.Promos.FirstOrDefaultAsync(p => p.Id == promoId);

            if (promo == null || promo.IsConsumed)
                return false;

            promo.IsConsumed = true;
            await _context.SaveChangesAsync();
            return true;
        }
        finally
        {
            _semaphore.Release();
        }
    }
}