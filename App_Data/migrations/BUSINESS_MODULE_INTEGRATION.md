# Business Module Integration Guide — Shared `business_bl.cs`

Per team rules, **`business_bl.cs`** is the **single shared Business Logic file** for the entire Business module. No extra `business_*_bl.cs` files were added, and `business/queue-management.aspx(.cs)` and all other `business/*.aspx(.cs)` / `admin/*.aspx(.cs)` pages were **not modified** so teammate work is preserved.

## New Database Columns & Tables (`App_Data/migrations/001_user_module_additive.sql`)
Run the idempotent migration script after backing up `App_Data/QueueSense.mdf` and `QueueSense_log.ldf`:
- `Business`: widened `Password NVARCHAR(255)`, added `IsQueuePaused BIT`, `QueuePausedReason NVARCHAR(250)`, `QueuePausedAt DATETIME`, `QueueUpdatedAt DATETIME`.
- `Queue`: added `UserId`, `UserEmail`, `BusinessId`, `TokenSource` (`'Online'` | `'WalkIn'`), `IsDemo`, `CreatedAt`, `CompletedAt`, `CancelledAt`, `CancelReason`, `CreatedByRole`, `LastNotifiedPosition`.
- New tables: `AdminAccounts`, `PasswordResetTokens`, `PasswordResetAttempts`, `QueueTokenSequence`, `EmailLogs`.

## Methods Ready for Business UI (`business_bl.cs`)

### 1. Walk-In Token Generation
```csharp
bool createWalkInToken(
    int businessId,
    string customerName,
    string serviceName,
    string staffUser,
    out int tokenId,
    out string tokenNumber,
    out string error)
```
- Uses the same atomic `QueueTokenSequence` transaction as online customer tokens (`T-101`, `T-102`, ...).
- Verifies business is `Active`, queue is not paused, and `serviceName` is an active service in `Counter`.
- Saves `TokenSource = 'WalkIn'`, `CreatedByRole = 'business'`, `IsDemo = 0`.

### 2. Queue Pause / Resume
```csharp
bool setQueuePaused(int businessId, bool isPaused, string reason, out string error)
```
- Updates `Business.IsQueuePaused`, `QueuePausedReason`, `QueuePausedAt`, `QueueUpdatedAt`.
- Automatically inserts user notifications for real customers currently in `Waiting` status.

### 3. Live Operational State
```csharp
DataRow getQueueOperationalState(int businessId)
```
Returns columns: `BusinessId`, `BusinessName`, `IsQueuePaused`, `QueuePausedReason`, `NowServingToken`, `NowServingService`, `WaitingCount`, `ActiveCounters`, `AvgServiceMinutes`, `EstimatedWaitMinutes`, `EstimatedWaitDisplay`, `ServicesSummary`.

### 4. Business-Side Status Updates & Notifications
```csharp
bool updateTokenStatusAndNotify(int tokenId, int businessId, string newStatus, string staffNote, out string error)
```
- Verifies the token belongs to `businessId`.
- Allowed statuses: `Waiting`, `Serving`, `Completed`, `Cancelled`.
- Records `CompletedAt` / `CancelledAt` / `CancelReason`.
- Sends in-app notifications + best-effort email for status change, queue position updates, and turn-approaching alerts (`position <= 2`).

### 5. Business Auth & Active Services
- `bool authenticateBusiness(string email, string plainPassword, out DataRow bizRow, out string statusError)` — PBKDF2-SHA256 verification with transparent upgrade of legacy plaintext rows and `Status == 'Active'` enforcement.
- `DataTable getBusinessActiveServices(int businessId, string businessName)` — active services from `Counter`.
- `bool isServiceAvailableForBusiness(int businessId, string businessName, string serviceName)`
- `void updatePasswordHash(int businessId, string passwordHash)`
