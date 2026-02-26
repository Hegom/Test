using API.Domain;
using API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/invoices")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IApprovalService _approvalService;

        public InvoicesController(IApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        [HttpPost("determine-approvers")]
        public ActionResult<InvoiceResponse> DetermineApprovers([FromBody] InvoiceRequest invoice)
        {
            var approvers = _approvalService.DetermineApprovers(invoice);

            if (invoice == null)
                return BadRequest("Invoice is required");

            if (invoice.Amount < 0)
                return BadRequest("Amount must be positive");

            return Ok(new InvoiceResponse
            {
                Approvers = approvers
            });
        }
    }
}
