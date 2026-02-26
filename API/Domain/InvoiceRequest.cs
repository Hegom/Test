namespace API.Domain
{
    public class InvoiceRequest
    {
        public decimal Amount { get; set; }
        public bool IsPreferredVendor { get; set; }
    }
}
