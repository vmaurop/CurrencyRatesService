# 💼 CurrencyRatesService Wallet API

A modular, strategy-driven ASP.NET Core Web API for managing user wallets, performing currency conversions, 
and adjusting balances using ECB exchange rates — backed by a background worker for automated rate syncing.


## 🧰 Tech Stack

- **Framework**: ASP.NET Core 8.0.4  
- **ORM**: Entity Framework Core 8.0.4  
- **Database**: SQL Server 8.0.4 (localdb for development)  
- **Currency Handling**: NMoneys  
- **Background Processing**: Hosted Worker Service (`IHostedService`) 
- **Testing**: xUnit, EF Core In-Memory, AspNetCore.Mvc.Testing
- **Tools**:   Tools: EF Core Tools 8.0.4
- **Architecture**: Clean separation across Core, Data, Gateway, WebApi, Worker, and Tests  

---

## 🚀 Getting Started

### 🔧 Prerequisites & Dependencies


- .NET 8.0.4 SDK  
- SQL Server  8.0.4 (localdb for development)
- Optional: Visual Studio 2022+

### 📦 Setup Instructions

1. **Restore dependencies**  
   ```bash
   dotnet restore
   ``` 

2. Open SQL Server Object Explorer in Visual Studio 

3. **Apply migrations**  
   ```bash
   dotnet ef database update --project CurrencyRatesService.Data
   ```
   (dotnet tool install --global dotnet-ef --version 8.0.4 if needed)

   or 
   if you're in Visual Studio, from Package Manager Console and run:

    ```powershell
   Update-Database -Project CurrencyRatesService.Data -StartupProject CurrencyRatesService.WebApi

   ```

3. **Run the API (includes background worker)**  
   ```bash
   dotnet run --project CurrencyRatesService.WebApi --launch-profile https
   ```
   Once running, open your browser and navigate to: https://localhost:7091/swagger


4. **Run tests**  
   ```bash
   dotnet test CurrencyRatesService.Tests
   ```
---

## 🧱 Project Structure

```
CurrencyRatesService/
├── CurrencyRatesService.sln             # Solution file
├── README.md                # Project documentation

├── CurrencyRatesService.Core/           # Domain models, strategies, helpers
├── CurrencyRatesService.Data/           # EF Core DbContext and migrations
├── CurrencyRatesService.Gateway/        # ECB rate gateway and interfaces
├── CurrencyRatesService.WebApi/         # API controllers and strategy wiring
├── CurrencyRatesService.Worker/         # Background service for syncing ECB rates
├── CurrencyRatesService.Tests/          # Unit tests
```

---

## ✨ Features

- **Wallet Management**: Create, update, and retrieve user wallets  
- **Currency Conversion**: Real-time conversion using ECB rates (EUR as base)  
- **Balance Adjustment Strategies**:
  - `add`: Add funds  
  - `subtract`: Subtract funds (with validation)  
  - `forcesubtract`: Force subtract even if balance is insufficient  
- **Currency Validation**: Centralized parsing via `CurrencyUtils` or model binders  
- **Background Sync**: Automated ECB rate updates via `CurrencyRatesService.Worker`  

---

## 🛎️ Background Worker: CurrencyRatesService.Worker

A hosted service that runs independently to keep exchange rates fresh.

- Fetches latest rates from ECB via `IEcbGateway`  
- Updates `ExchangeRates` table in `RatesDbContext`  
- Runs on a timed loop (e.g. min)  
- Logs sync activity for observability  

Registered in `Program.cs`:

```csharp
builder.Services.AddHostedService<RateSyncWorker>();
```

---

## 📡 API Endpoints
- `GET /api/Rates`  
  Get rates

- `POST /api/wallets`  
  Create or update a wallet

- `GET /api/wallets/{userId}`  
  Get all wallets for a user

- `GET /api/wallets/balance/{walletId}` 
  Get wallet balance, converted

- `POST /api/wallets/{walletId}/adjustbalance?amount=100&currency=USD&strategy=add`  
  Adjust wallet balance using a strategy

---

## 🧠 Strategy Pattern

Balance adjustments are handled via strategy classes:

```csharp
IWalletStrategy strategy = strategyName switch
{
    "add" => new AddFundsStrategy(),
    "subtract" => new SubtractFundsStrategy(),
    "forcesubtract" => new ForceSubtractFundsStrategy(),
    _ => throw new ArgumentException("Invalid strategy")
};
```

---

## 🧪 Testing: CurrencyRatesService.Tests

- Uses xUnit for unit testing  
- Mocks `IEcbGateway` for conversion logic  
- Tests strategy behavior and controller endpoints  
- Uses in-memory EF Core for isolated DB tests  

---

## 📘 Notes

- Currency conversion assumes EUR as base (ECB standard)  
- Strategies are stateless and injected per request  
- Worker service ensures conversion rates are always fresh  
