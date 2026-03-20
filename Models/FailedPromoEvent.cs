public class FailedPromoEvent
{
    public string OrderId { get; set; }
    public string PromoCode { get; set; }
    public string Reason { get; set; }
    public DateTime FailedAt { get; set; }
}