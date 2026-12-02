# ClassBridge (CB-Skool)

Community and course platform for Egyptian teachers. Blazor Web App (.NET 10, interactive server rendering), ASP.NET Core Identity, EF Core on SQL Server.

The product spec and the screen list (P1 to X5) are the planning documents; the build order is in the screen list.

## Run it

1. Install the .NET 10 SDK and SQL Server Express (the default connection string uses the instance `localhost\SQLEXPRESS02`, database `CBSK`; change `ConnectionStrings:DefaultConnection` in `appsettings.json`).
2. Create the first migration once, from the `CB-Skool` folder:
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add Initial
   ```
3. `dotnet run`. In Development the app applies migrations at startup.

Password-reset emails are only written to the console log until a real sender replaces `DevEmailSender`.

## What exists (build step 1)

| Screen | Route | File |
| --- | --- | --- |
| P1 Landing | `/` | `Components/Pages/Home.razor` |
| P2 Login | `/login` | `Components/Account/Login.razor` |
| P3 Register (student, teacher) | `/register` | `Components/Account/Register.razor` |
| P4 Parent first visit | `/parent/claim` | `Components/Account/ParentClaim.razor` |
| P5 Forgot password | `/forgot-password` | `Components/Account/ForgotPassword.razor` |
| P6 Reset password | `/reset-password` | `Components/Account/ResetPassword.razor` |
| A1 My groups (placeholder) | `/groups` | `Components/Pages/Groups.razor` |
| R1 Parent dashboard (placeholder, lists linked children) | `/parent` | `Components/Pages/Parent/ParentHome.razor` |

## How it works

- **Accounts:** one `AppUser` per person with an `AccountType` (Teacher, Student, Parent). The type is also a claim in the cookie; policies `Member` and `Parent` use it.
- **Student registration** creates the student, then finds or creates the parent account for the parent phone number (unclaimed, no password) and links them in `StudentParentLink`, with a `ChildLinked` notification for the parent. All in one transaction (`Services/RegistrationService.cs`).
- **Parent first visit** (`/parent/claim`): the parent enters the phone number, sets a password and the required email, and is signed in.
- **Login** takes an email or an Egyptian mobile number.
- **Phone numbers** are stored as `+20…` (`Services/PhoneNumbers.cs`). Only Egyptian mobiles (010, 011, 012, 015) are accepted for now.
- **Language:** Arabic by default, English by the switch in the top bar (`/culture` endpoint and cookie). Texts live in `Services/Loc.cs`; Arabic uses Bootstrap's RTL stylesheet.
- **Forms** on the account pages are static server-rendered forms, because signing in needs the HTTP response. Keep interactive components for later screens.

## Not done yet

Teacher-side screens, groups, courses and everything after step 1 of the build order. The code was written without a .NET SDK available, so the first `dotnet build` may need small fixes.
