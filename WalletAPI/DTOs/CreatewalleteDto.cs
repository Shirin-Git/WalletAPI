using System.ComponentModel.DataAnnotations;

namespace WalletAPI.DTOs
{
    public class CreateWalletDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Mobile { get; set; } = string.Empty;

        public decimal InitialBalance { get; set; } = 0;
    }
}