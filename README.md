# BloodLink MVC

## Run locally

From this directory, run `dotnet restore` and `dotnet run`. The app applies EF Core migrations on startup and creates `bloodlink.db` beside the project. The database is excluded from Git.

## Administrator account

Public registration supports Donor, Requester, and Hospital accounts. Administrator is intentionally not a public registration choice. To bootstrap an administrator, configure these environment variables before starting the app:

- `BLOODLINK_ADMIN_EMAIL`
- `BLOODLINK_ADMIN_PASSWORD`

The password must contain at least 8 characters, with an uppercase letter, lowercase letter, and digit. The bootstrap creates that account if it does not exist and assigns the Administrator role. Do not commit administrator credentials to source control.

## Identity flow

Registration stores users through ASP.NET Core Identity, assigns the selected role, and signs the new account in. Login uses Identity’s password verification and lockout. Dashboard access is based on the signed-in account’s role. Requesters can create and view their own saved blood requests.

## Current 50% milestone

- Identity profiles include editable full name, city, phone number, and blood group. Role assignment remains controlled by registration and authorization.
- Requester blood request reads and writes use the `IBloodRequestRepository` abstraction and its Dapper/SQLite implementation. Identity and schema migrations continue to use EF Core.
- The requester dashboard submits new requests with `fetch` and updates the request list without reloading. The endpoint validates the anti-forgery token and only accepts requests from the signed-in requester.
- Shared Razor layout sections are available for `Head`, `Styles`, `Header`, `Footer`, and `Scripts`.
- A generic EF Core `IRepository<T>` / `Repository<T>` provides common CRUD operations. Blood-request-specific reads and writes continue to use the Dapper repository.
- The requester dashboard can save and restore an unfinished request through ASP.NET Core session state for the current browser session.
- Donors see open requests compatible with their blood group and can respond that they are available. Requests are stored as accepted by that donor, and the requester receives an alert.
- SignalR alerts are sent to compatible donors; the donor request list also refreshes periodically as a fallback. The shared layout contains the reusable notifications view component.
- Requesters' recent blood-request lists use a short-lived in-memory cache, invalidated when a new request is created.
- Azure deployment is deferred; the app continues to use the local SQLite configuration.

The Dapper connection uses the same `DefaultConnection` SQLite setting as EF Core. Email delivery is not configured yet. Identity email-dependent pages render, but messages are not delivered; configure a real `IEmailSender` before enabling email confirmation, password reset, or email-change flows.
