namespace WalletAPI.Models
{
    public class Transaction
    {
        public Guid TransactionId { get; set; }
        public Guid WalletId { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }= string.Empty;
        public string ReferenceId {  get; set; }=string.Empty;
        public DateTime CreditedAt { get; set; }
        public Wallet? Wallet { get; set; }


    }
}
