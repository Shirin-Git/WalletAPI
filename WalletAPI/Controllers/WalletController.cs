using Microsoft.AspNetCore.Mvc;
using WalletAPI.DTOs;
using WalletAPI.Services;

namespace WalletAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController : ControllerBase
    {
        private readonly WalletService _walletService;

        public WalletController(WalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateWallet(CreateWalletDto dto)
        {
            try
            {
                var wallet = await _walletService.CreateWallet(dto);
                return Ok(wallet);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("credit")]
        public async Task<IActionResult> CreditWallet(CreditWalletDto dto)
        {
            try
            {
                var wallet = await _walletService.CreditWallet(dto);

                return Ok(new
                {
                    wallet.WalletId,
                    wallet.Name,
                    wallet.Balance
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("debit")]
        public async Task<IActionResult> DebitWallet(DebitWalletDto dto)
        {
            try
            {
                var wallet = await _walletService.DebitWallet(dto);

                return Ok(new
                {
                    wallet.WalletId,
                    wallet.Name,
                    wallet.Balance
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer(TransferWalletDto dto)
        {
            try
            {
                await _walletService.Transfer(dto);

                return Ok(new
                {
                    message = "Transfer successful."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
        [HttpGet("{walletId}")]
        public async Task<IActionResult> GetWallet(Guid walletId)
        {
            var wallet = await _walletService.GetWallet(walletId);

            if (wallet == null)
            {
                return NotFound(new
                {
                    message = "Wallet not found."
                });
            }

            return Ok(wallet);
        }
        [HttpGet("{walletId}/transactions")]
        public async Task<IActionResult> GetTransactionHistory(Guid walletId)
        {
            var transactions = await _walletService.GetTransactionHistory(walletId);

            return Ok(transactions);
        }
    }
}