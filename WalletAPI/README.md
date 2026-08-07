 # Wallet API

## Project Description

This is a Mini Wallet Backend System developed using ASP.NET Core Web API, C#, Entity Framework Core, and SQL Server.

The application allows users to:
- Create a wallet
- Credit money
- Debit money
- Transfer money between wallets
- Check wallet balance

The system validates user input, prevents duplicate transactions using Reference ID, prevents negative wallet balances, and uses database transactions to ensure safe wallet transfers.
 ## Technologies Used

- ASP.NET Core Web API (.NET 8)
- C#
- Entity Framework Core
- SQL Server
- Swagger (OpenAPI)
- Visual Studio 2022
 ## How to Run the Project

1. Clone the repository.
2. Open the solution in Visual Studio 2022.
3. Update the SQL Server connection string in appsettings.json.
4. Open *Package Manager Console*.
5. Run:

powershell
Update-Database


6. Press *F5* or click *Run*.
7. Swagger will open automatically in your browser.

 ## Database Setup

This project uses SQL Server with Entity Framework Core (Code First).

### Database Migration

Run the following command in the Package Manager Console:

powershell
Update-Database


This will create the database and all required tables.
 ## API List

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /api/Wallet/create | Create a new wallet |
| POST | /api/Wallet/credit | Credit money to a wallet |
| POST | /api/Wallet/debit | Debit money from a wallet |
| POST | /api/Wallet/transfer | Transfer money between wallets |
| GET | /api/Wallet/{walletId} | Get wallet balance |
 ## How Duplicate Transactions Are Handled

Every Credit, Debit, and Transfer request requires a unique Reference ID.

Before processing a transaction, the application checks whether the Reference ID already exists in the Transactions table.

If the Reference ID already exists, the request is rejected. This prevents duplicate transactions from being processed.
 ## How Concurrent Debit or Transfer Requests Are Handled

Wallet transfers are executed inside a database transaction.

If any part of the transfer fails, the entire transaction is rolled back. This ensures that sender and receiver balances remain consistent and prevents partial updates.
 ## How Negative Balance Is Prevented

Before performing a debit or transfer operation, the application checks whether the wallet has sufficient balance.

If the available balance is less than the requested amount, the transaction is rejected. This prevents negative wallet balances.
 ## Assumptions

- Each user can have only one wallet.
- Email address must be unique.
- Mobile number must be unique.
- Reference ID must be unique for every transaction.
- Initial balance is optional and defaults to zero if not provided.
- Transaction amount must always be greater than zero.

 ## Performance Optimization

- Entity Framework Core asynchronous methods are used.
- Database unique constraints are applied to Email, Mobile Number, and Reference ID.
- Only required database queries are executed.
- Database transactions are used for wallet transfers to ensure consistency.

 ## What Can Be Improved With More Time

- JWT Authentication and Authorization
- Logging using Serilog
- Unit and Integration Testing
- Redis caching for frequently accessed data
- Docker and Kubernetes deployment
- Rate limiting for API protection
- Pagination for transaction history
- Monitoring and health checks
 
## Swagger

After running the application, Swagger UI is available at:


https://localhost:<port>/swagger


Replace <port> with the port number used by your application