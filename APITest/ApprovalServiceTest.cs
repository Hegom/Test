using API.Application;
using API.Domain;

namespace APITest
{
    public sealed class ApprovalServiceTest
    {
        private readonly ApprovalService _service = new();

        [Theory]
        [InlineData(500, false, new[] { "Manager" })]
        [InlineData(5000, false, new[] { "Manager", "Director" })]
        [InlineData(15000, false, new[] { "Manager", "Director", "VP" })]
        [InlineData(500, true, new string[] { })]
        [InlineData(5000, true, new[] { "Director" })]
        [InlineData(15000, true, new[] { "Director", "VP" })]
        public void DetermineApprovers_ReturnsExpectedApprovers(decimal amount, bool isPreferredVendor, string[] expected)
        {
            var invoice = new InvoiceRequest { Amount = amount, IsPreferredVendor = isPreferredVendor };
            var result = _service.DetermineApprovers(invoice);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void DetermineApprovers_ThrowsOnNullInvoice()
        {
            Assert.Throws<ArgumentNullException>(() => _service.DetermineApprovers(null));
        }
    }
}