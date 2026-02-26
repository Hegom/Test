using API.Domain;

namespace API.Interfaces
{
    public interface IApprovalService
    {
        List<string> DetermineApprovers(InvoiceRequest invoice);

    }
}
