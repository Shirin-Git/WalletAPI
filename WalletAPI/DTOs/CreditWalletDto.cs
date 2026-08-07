namespace WalletAPI.DTOs
{
    public class CreditWalletDto
    {
        public Guid WalletId { get; set; }
        public decimal Amount { get; set; }
        public string ReferenceId { get; set; } = string.Empty;
    }
}