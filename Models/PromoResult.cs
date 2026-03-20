public class PromoResult
{
    public string OrderId { get; set; }
    public string Status { get; set; }

    public PromoResult(string orderId, string status)
    {
        OrderId = orderId;
        Status = status;
    }
}