using Microsoft.EntityFrameworkCore;
using System.Linq;
using WalletAPI.Data;
using WalletAPI.DTOs;
using WalletAPI.Models;


namespace WalletAPI.Services
{
    public class WalletService
    {
        private readonly WalletDbContext _context;

        public WalletService(WalletDbContext context)
        {
            _context = context;
        }

        public async Task<Wallet> CreateWallet(CreateWalletDto dto)
        {
            if (await _context.Wallets.AnyAsync(w => w.Email == dto.Email))
                throw new Exception("Email already exists.");

            if (await _context.Wallets.AnyAsync(w => w.Mobile == dto.Mobile))
                throw new Exception("Mobile number already exists.");

            var wallet = new Wallet
            {
                WalletId = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                Mobile = dto.Mobile,
                Balance = dto.InitialBalance
            };

            _context.Wallets.Add(wallet);
            await _context.SaveChangesAsync();

            return wallet;
        }
        // adding credit wallet methode
        public async Task<Wallet> CreditWallet(CreditWalletDto dto)
        {
            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.WalletId == dto.WalletId);

            if (wallet == null)
                throw new Exception("Wallet not found.");

            if (dto.Amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            var existingTransaction = await _context.Transactions
                .AnyAsync(t => t.ReferenceId == dto.ReferenceId);

            if (existingTransaction)
                throw new Exception("ReferenceId already exists.");

            wallet.Balance += dto.Amount;

            var transaction = new Transaction
            {
                TransactionId = Guid.NewGuid(),
                WalletId = wallet.WalletId,
                Amount = dto.Amount,
                Type = "Credit",
                ReferenceId = dto.ReferenceId,
                CreditedAt = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);

            await _context.SaveChangesAsync();

            return wallet;
        }
        // adding debit wallet methode
        public async Task<Wallet> DebitWallet(DebitWalletDto dto)
        {
            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.WalletId == dto.WalletId);

            if (wallet == null)
                throw new Exception("Wallet not found.");

            if (dto.Amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            if (wallet.Balance < dto.Amount)
                throw new Exception("Insufficient balance.");

            var existingTransaction = await _context.Transactions
                .AnyAsync(t => t.ReferenceId == dto.ReferenceId);

            if (existingTransaction)
                throw new Exception("ReferenceId already exists.");

            wallet.Balance -= dto.Amount;

            var transaction = new Transaction
            {
                TransactionId = Guid.NewGuid(),
                WalletId = wallet.WalletId,
                Amount = dto.Amount,
                Type = "Debit",
                ReferenceId = dto.ReferenceId,
                CreditedAt = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);

            await _context.SaveChangesAsync();

            return wallet;
        }
        public async Task Transfer(TransferWalletDto dto)
        {
            // 1. Sender and receiver cannot be the same wallet
            if (dto.FromWalletId == dto.ToWalletId)
                throw new Exception("Cannot transfer to the same wallet.");

            // 2. Amount must be greater than zero
            if (dto.Amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            // 3. Reference ID must be unique
            if (await _context.Transactions.AnyAsync(
                t => t.ReferenceId == dto.ReferenceId))
            {
                throw new Exception("Reference ID already exists.");
            }

            // 4. Find sender wallet
            var fromWallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.WalletId == dto.FromWalletId);

            // 5. Find receiver wallet
            var toWallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.WalletId == dto.ToWalletId);

            if (fromWallet == null)
                throw new Exception("Sender wallet not found.");

            if (toWallet == null)
                throw new Exception("Receiver wallet not found.");

            // 6. Check sufficient balance
            if (fromWallet.Balance < dto.Amount)
                throw new Exception("Insufficient balance.");

            // 7. Start database transaction
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 8. Remove money from sender
                fromWallet.Balance -= dto.Amount;

                // 9. Add money to receiver
                toWallet.Balance += dto.Amount;

                // 10. Create debit transaction
                var debitTransaction = new Transaction
                {
                    TransactionId = Guid.NewGuid(),
                    WalletId = fromWallet.WalletId,
                    Amount = dto.Amount,
                    Type = "Debit",
                    ReferenceId = dto.ReferenceId,
                    CreditedAt = DateTime.UtcNow
                };

                // 11. Create credit transaction
                var creditTransaction = new Transaction
                {
                    TransactionId = Guid.NewGuid(),
                    WalletId = toWallet.WalletId,
                    Amount = dto.Amount,
                    Type = "Credit",
                    ReferenceId = dto.ReferenceId + "-CREDIT",
                    CreditedAt = DateTime.UtcNow
                };

                // 12. Add transactions to database
                _context.Transactions.Add(debitTransaction);
                _context.Transactions.Add(creditTransaction);

                // 13. Save everything
                await _context.SaveChangesAsync();

                // 14. Confirm the transaction
                await transaction.CommitAsync();
            }
            catch
            {
                // If anything fails, undo everything
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<Wallet?> GetWallet(Guid walletId)
        {
            return await _context.Wallets
                .FirstOrDefaultAsync(w => w.WalletId == walletId);
        }
        // transaction history methode
        public async Task<List<Transaction>> GetTransactionHistory(Guid walletId)
        {
            return await _context.Transactions
                .Where(t => t.WalletId == walletId)
                .OrderByDescending(t => t.CreditedAt)
                .ToListAsync();
        }
    }

}