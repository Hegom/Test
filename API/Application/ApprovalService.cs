using API.Domain;
using API.Interfaces;

namespace API.Application
{
    public class ApprovalService : IApprovalService
    {
        public List<string> DetermineApprovers(InvoiceRequest invoice)
        {
            // A Rule Engine could work here, but for this exercise I keep it simple.

            // Business rules are intentionally simple for this exercise,
            // but could be extracted to a more flexible structure if they grow.

            if (invoice == null)
            {
                throw new ArgumentNullException(nameof(invoice));
            }

            var approvers = invoice.Amount
                    switch
            {
                < 1000 => new List<string> { "Manager" },
                < 10000 => new List<string> { "Manager", "Director" },
                _ => new List<string> { "Manager", "Director", "VP" }
            };

            if (invoice.IsPreferredVendor)
            {
                approvers.Remove("Manager");
            }

            return approvers;
        }
    }
}
