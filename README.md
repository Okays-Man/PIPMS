# Property Insurance Policy Management System (PIPMS)

A robust, enterprise-grade web application built with **.NET 10**, strictly adhering to **Clean Architecture** and **Domain-Driven Design (DDD)** principles. It manages Property Insurance policies, integrates deeply with the Google Maps API for interactive location-based analytics, and utilizes advanced design patterns like CQRS, Transactional Outbox, and Distributed Caching.

---

## Technologies & Architecture

### Backend & Core Architecture
- **.NET 10.0 SDK** & **ASP.NET Core MVC** (Razor Views)
- **Clean Architecture & DDD**: Strongly typed Value Objects (`Address`, `Money`, `Coordinates`, `PolicyPeriod`) and isolated Aggregate Roots (`Policy`).
- **MediatR (CQRS Pattern)**: Separation of Commands and Queries. Features a custom MediatR pipeline (`CachingBehavior` and `CacheInvalidationBehavior`) to automate declarative caching logic.
- **Entity Framework Core 10**: Uses SQL Server Provider, Interceptors, Fluent API mappings, and Concurrency Tokens (`RowVersion`).
- **ASP.NET Core Identity**: Custom user/role management (`AppUser`, `AppRole`) utilizing `Guid` primary keys.

### Caching, Resilience, & Background Processing
- **StackExchange.Redis**: Distributed caching implementation.
- **Cache Stampede Prevention**: Bounded striped locking (`SemaphoreSlim` pool) prevents cache stampedes under high concurrent load.
- **Tag-Based Cache Invalidation**: Employs Redis Sorted Sets to group related cache keys (e.g., all policies or specific lookup tables) to invalidate entire logical groups efficiently.
- **Transactional Outbox Pattern**: A custom `DbTransactionInterceptor` captures domain events (`PolicyCreatedEvent`, etc.) within the same database transaction. 
- **Background Workers**: `OutboxBackgroundService` processes events reliably with `UPDLOCK, READPAST` SQL hints, while `OutboxPurgeBackgroundService` cleans up stale data.

### Infrastructure, UI & Security
- **Rate Limiting**: Global IP-based window limiters and strict endpoint policies (e.g., `ClearCacheLimiter`).
- **Correlation ID Tracking**: Custom `CorrelationIdMiddleware` for end-to-end request tracing via Serilog.
- **Serilog**: Structured file logging (info, warning, error) rolling daily.
- **Frontend**: Bootstrap 5, Bootstrap Icons, Chart.js, and Google Maps JS API.

---

## Architectural & System Assumptions

### 1. Policy Snapshotting (Immutability of Historical Records)
- **Assumption:** Historical policy records must remain immutable even if reference data changes.
- **Implementation:** When a policy is created or revised, the *current names* of related lookup entities (e.g., Province, District, Property Type, Risk Type) are captured and stored as snapshots within **Value Objects** (e.g., `RiskSnapshot`, `PropertyDetails`, `Address`) inside the `Policy` aggregate. This ensures that if a municipality or risk type is renamed in the future, the integrity of the historical printed policy remains 100% intact.

### 2. Geographic & Currency Assumptions
- **Default Currency**: Assumed to be Nepalese Rupees (NPR) as defined in `Money.DefaultCurrency`.
- **Geographic Context**: Seed data targets Nepal (default map center: Lat `27.7172`, Lng `85.3240`). Hierarchical relationships strictly enforce that a Province contains a District, which contains a Municipality.

### 3. Domain & Validation Rules
- **Financial Validation**: The premium amount cannot be negative and must be strictly less than the total Sum Insured. Both values must share matching currencies.
- **Temporal Rules**: Policies cannot start prior to the year 2000. Renewals (`Policy.Renew()`) enforce that new policy periods cannot overlap with existing active terms.
- **Physical Property Rules**: The property's year built must fall between 1800 and the current year + 1.
- **Deletion Integrity**: A Province/District cannot be deleted if child entities reference it.

### 4. Concurrency & Scalability
- **Horizontal Scaling capability**: The `OutboxBackgroundService` uses row-level locking hints (`UPDLOCK, READPAST`) which allow multiple instances of the application to run simultaneously without double-processing domain events.

### 5. Identity & Access Control
- **Pre-Seeded Accounts**: A default admin role and user (`admin@pipms.com` with password `admin`) are pre-seeded upon database migration.
- **Administrative Privileges**: Only logged-in users with the `Admin` role can access the `/Auth/Register` path to create new user accounts.

---

##  Setup Instructions

### 1. Prerequisites
- **SDK**: .NET 10.0 SDK installed.
- **Database**: SQL Server 2019+ running locally or remotely.
- **Caching **: Redis instance running on `localhost:6379`. 
- **Docker (For Testing Purposes)**: Required to be running locally if you plan to execute the integration test suite, as the tests use Testcontainers to dynamically spin up an isolated MS SQL Server container.

### 2. Database Configuration & Migrations
Ensure the connection string in `Web/appsettings.json` points to your active SQL Server instance.

Apply the database migrations to create the schema and seed the initial data:
```bash
dotnet ef database update --project Infrastructure/Infrastructure.csproj --startup-project Web/Web.csproj
```
*(Note: Applying migrations will automatically run `AppDbContext.DataSeeding.cs` to set up initial locations, property types, policies, and the default administrator).*

### 3. Generate Database Script
If you require a raw `.sql` script containing the schema and seed data for direct execution on a database server, run the following command from the root directory:
```bash
dotnet ef migrations script -o DatabaseScript.sql --project Infrastructure/Infrastructure.csproj --startup-project Web/Web.csproj
```
This will generate a `DatabaseScript.sql` file in your root folder.

### 4. Set the Startup Project to Web
To ensure the application runs, migrates, and debugs correctly, the startup project must be set to the **Web** project.

* **Using Visual Studio**:
  Right-click the **Web** project in the Solution Explorer and select **Set as StartUp Project**.
* **Using JetBrains Rider**:
  In the run configurations dropdown at the top right of the interface, select **Web** (or **Web: https**) as the active configuration.
* **Using VS Code**:
  Ensure your `.vscode/launch.json` is configured to target `Web.csproj` for debugging, or execute commands from the `Web` directory.
* **Using .NET CLI (Alternative)**:
  Instead of running commands from the root with paths, you can navigate directly into the Web project directory:
  ```bash
  cd Web
  dotnet run
  ```
### 5. Configure the Google Maps API Key
The application requires a valid Google Maps API Key (with Maps JavaScript API and Places API enabled). Configure this securely using the .NET Secret Manager.

Run the following command from the project root:
```bash
dotnet user-secrets set "GoogleMaps:ApiKey" "YOUR_GOOGLE_MAPS_API_KEY" --project Web/Web.csproj
```

### 6. Run the Application
Start the web project:
```bash
dotnet run --project Web/Web.csproj
```
The application will be accessible at `https://localhost:7064` (or HTTP `http://localhost:5062`).

#### Default Administrator Credentials:
- **Email**: `admin@pipms.com`
- **Password**: `admin`

---

##  Testing

To execute the test suite (which includes Integration Tests utilizing Docker-based Testcontainers):
```bash
dotnet test
```
*Note: Docker Desktop must be running on your machine for the Integration Tests to succeed, as they spin up a temporary SQL Server container.*

***
