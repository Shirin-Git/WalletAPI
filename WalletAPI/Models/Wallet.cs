namespace WalletAPI.Models
{
    public class Wallet
    {
         public Guid WalletId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public decimal Balance { get; set; }

    }
}
