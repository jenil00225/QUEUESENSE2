# MY_CODING_STANDARD.md — QueueSense ASP.NET Web Forms Coding Standard

Derived directly from your reference project (`MCA_3_T-main`) and the existing QueueSense solution architecture. All contributors must follow these conventions without introducing external ORMs, MVC/Core migrations, or unnecessary frameworks.

---

## 1. Technology Stack & Project Layout

- **Framework:** ASP.NET Web Forms on `.NET Framework 4.8` (`C#`)
- **Database Access:** Pure ADO.NET (`System.Data`, `System.Data.SqlClient`) using `ConfigurationManager.ConnectionStrings["db"].ConnectionString`
- **Folder Structure:**
  - Root (`/`): Public & authentication `.aspx` / `.aspx.cs` pages, `Site.Master`, `Global.asax`, `Web.config`, Crystal `.rpt` templates, and shared `*_bl.cs` / helper `.cs` files
  - `/admin`: Admin portal `.aspx` / `.aspx.cs` pages
  - `/business`: Business operator `.aspx` / `.aspx.cs` pages
  - `/user`: Registered user `.aspx` / `.aspx.cs` pages
  - `/assets`: Shared CSS (`styles.css`), JS (`components.js`, `app.js`)
  - `/App_Data`: LocalDB `.mdf` / `.ldf`
  - `/Database/migrations`: Idempotent SQL schema upgrade scripts
  - `/image_upload`: Uploaded user, business, and category media

---

## 2. Business Logic (`*_bl.cs`) Rules

### Mandatory Three-Panel Business Logic Architecture
- **Exactly ONE Business Logic file per panel:**
  - **Business Panel (`business/*.aspx.cs`)** → `business_bl.cs`
  - **User Panel (`user/*.aspx.cs`)** → `user_bl.cs`
  - **Admin Panel (`admin/*.aspx.cs`)** → `admin_bl.cs`
- Never create per-page Business Logic files (`business_login_bl.cs`, `business_queue_bl.cs`, `user_profile_bl.cs`, `admin_users_bl.cs`, etc.) or separate table-level `*_bl.cs` files.
- Shared utility helpers remain separate (`app_security.cs`, `crystal_report_helper.cs`).

### Reference Pattern from `MCA_3_T-main/emp_bl.cs` (Hardened for Production)
From `emp_bl.cs`:
```csharp
public class emp_bl
{
    SqlConnection con;
    SqlDataAdapter da;
    DataSet ds;
    SqlCommand cmd;

    string s = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

    public SqlConnection getcon()
    {
        con = new SqlConnection(s);
        con.Open();
        return con;
    }

    public DataSet select() { ... }
    public DataSet selectbyid(int id) { ... }
    public void insert(...) { ... }
    public void update(...) { ... }
    public void delete(int id) { ... }
}
```

### QueueSense Standard Upgrades Applied on Top of `emp_bl.cs`
1. **Parameterized SQL Everywhere (`SqlParameter`):** Never concatenate user input into SQL strings.
2. **Proper Connection & Command Disposal (`using`):** Return/close connections cleanly inside `using (SqlConnection con = new SqlConnection(s))` inside BL methods (keeping `getcon()` compatible where Crystal Reports passes an open connection, closed via `using` / `finally`).
3. **IDOR Ownership Checks:** Every `selectbyId`, `update`, and `delete` invoked by a User or Business page must scope by `UserId` / `BusinessId`.
4. **Transactions for Concurrency:** Queue token generation uses `IsolationLevel.Serializable` / `UPDLOCK, HOLDLOCK` inside a `SqlTransaction` to avoid duplicate tokens.

---

## 3. Code-Behind (`.aspx.cs`) Standard

Matching `MCA_3_T-main` (`Add_Products.aspx.cs`, `Add_Category.aspx.cs`, `dashborad.aspx.cs`, `login.aspx.cs`):

- **Standard lifecycle helpers:**
  - `startcon()` — initializes the BL object (`emp = new ..._bl();`)
  - `fillGrid()` — binds `GridView` / `Repeater` from BL `select*()` methods
  - `fillText()` — populates form inputs for edit using `ViewState["id"]`
  - `clear()` — resets form inputs after insert/update
  - `imageUpload()` — validates extension (`.png`, `.jpg`, `.jpeg`, `.webp`), enforces size limit, generates safe filename in `~/image_upload/`
- **Button & Grid patterns:**
  - `GridView1_RowCommand` handles `cmd_edt` (sets `ViewState["id"]`, changes save button label, calls `fillText()`) and `cmd_dlt` / delete actions.
  - Zero inline `SqlConnection` / SQL strings inside `.aspx.cs` files; `.aspx.cs` handles UI validation, session checks, and calling BL methods.
  - Never emit raw `Response.Write("<script>alert(...)</script>")`; render feedback safely into encoded `<asp:Label>` status controls.

---

## 4. Security Standard

- **Passwords:** Always hashed using PBKDF2-SHA256 (`app_security.HashPassword` / `VerifyPassword`). Never store, compare, log, email, or bind plaintext passwords into UI controls.
- **No Hardcoded Credentials:** Admin accounts live in `Admins` SQL table (`app_security` + `register_bl`/`admin`), and SMTP credentials live in untracked `Web.Secrets.config` (`Web.config` `<appSettings file="Web.Secrets.config">`).
- **Role & Session Enforcement:** `Global.asax.cs` guards `~/admin/`, `~/business/`, `~/user/` with strict `no-cache, no-store, must-revalidate, private` headers. Login resets/rotates session state cleanly.
- **CSRF Protection:** Authenticated pages set `ViewStateUserKey` from the active session identifier (`app_security.ApplyCsrfProtection(this)`).
- **XSS Prevention:** All dynamic bindings in `.aspx` use `Server.HtmlEncode(...)` / `HttpUtility.HtmlEncode(...)`.

---

## 5. Crystal Reports & UI Standard

- **Crystal Reports:** `crystal_report_helper.ExportPdf(...)` writes the `.xml` XSD schema from SQL Server, validates `.rpt` existence, exports PDF via `ExportToHttpResponse`, and closes/disposes `ReportDocument` inside `finally`.
- **UI & Branding:** Keep QueueSense's clean `#F8FAFC` / `#FFFFFF` SaaS workspace and `#0F172A` responsive portal rail (User `#2563EB`, Business `#0D9488`, Admin `#4F46E5`) defined in `assets/css/styles.css` and `assets/js/components.js`. Avoid heavy shadows, glowing animations, or unrequested template rewrites.
