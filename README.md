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
| A1 My groups | `/groups` | `Components/Pages/Groups.razor` |
| A2 Profile | `/u/{userId}` | `Components/Pages/Profile.razor` |
| A3 Account settings | `/settings/account` | `Components/Pages/Settings/AccountSettings.razor` |
| A4 Notification settings | `/settings/notifications` | `Components/Pages/Settings/NotificationSettings.razor` |
| A5 Chat settings | `/settings/chat` | `Components/Pages/Settings/ChatSettings.razor` |
| A6 My payments (Student) | `/settings/payments` | `Components/Pages/Settings/MyPayments.razor` |
| A7 Create group (Teacher) | `/groups/new` | `Components/Pages/NewGroup.razor` |
| A8 Chat | `/chat` | `Components/Pages/Chat.razor` |
| A9 Notifications | `/notifications` | `Components/Pages/Notifications.razor` |
| A10 Search (people) | `/search` | `Components/Pages/Search.razor` |
| G9 Join or pay | `/g/{slug}/join` (+ `/join/return`, `/dev/pay/{id}`) | `Components/Pages/Join.razor`, `JoinReturn.razor`, `DevPay.razor` |
| R1 Parent dashboard (placeholder, lists linked children) | `/parent` | `Components/Pages/Parent/ParentHome.razor` |

## Step 2 (groups) so far: A1, A2, A3 and A7

After pulling, add a migration for the new tables and columns (Package Manager Console):
```
Add-Migration Groups
Update-Database
```
A Teacher can now create a group at `/groups/new`. To add a student to a group before the join screens exist (G9), or to create a group by hand, use SQL in SQL Server Object Explorer (New Query on the `CBSK` database). Replace the email with a registered teacher or student:
```sql
DECLARE @u nvarchar(450) = (SELECT Id FROM AspNetUsers WHERE Email = 'teacher@example.com');
INSERT INTO Groups (Slug, Name, Description, OwnerId, CreatedUtc)
VALUES ('math-1', N'Math Grade 1', N'Weekly lessons and homework', @u, SYSUTCDATETIME());
INSERT INTO GroupMembers (GroupId, UserId, Role, Status, JoinedUtc)
VALUES (SCOPE_IDENTITY(), @u, 1, 1, SYSUTCDATETIME());   -- Role 1 = Teacher, Status 1 = Active
```
Add a student to the same group with `Role` 3 (Student) and a second `INSERT INTO GroupMembers`. A teacher then sees the student's linked parent on the student's profile. Group links (`/g/{slug}`) lead nowhere until the group screens are built.

### Notes on A4 to A10

- **Chat (A8)** is one-to-one, text only (images need file storage). Teachers and assistants can chat with anyone in their groups, and any member can chat with them. Two students can chat only if the recipient chose "Everyone" for that group in A5. A blocked person cannot send. Parents never chat. Start a chat from a profile's Message button.
- **Live updates:** the bell (chat and notification counts in the top bar) and the chat page update instantly through `LiveEvents`, an in-memory signal that works on one server. For several servers, replace it with a SignalR hub and a backplane. The chat sound is `wwwroot/chat.js`.
- **Notifications (A9):** other screens create them with `NotificationService.AddAsync(...)`, which respects each user's A4 switches. Nothing creates member notifications until the later screens exist, so the list is empty for now. Opening one marks it read.
- **Payments (A6)** reads the `Payments` and `Subscriptions` tables, which the payment-provider step will fill. Cancel only sets the status for now. Saved payment methods and receipts come with the providers.
- **Search (A10)** searches people in your own groups. Posts and courses are added when those screens exist.
- **Time zones:** times show in the user's time zone from A3 (the `time_zone` claim; log in again once to get it).

After pulling, add a migration: `Add-Migration ChatBillingNotifications`, then `Update-Database`.

### Notes on G9 (join or pay)

- Students only. Free group: joins at once, or sends a request when `RequiresApproval` is on (the teacher gets a `JoinRequest` notification). Paid group: payment is the approval; the student becomes Active only when the provider confirms (`PaymentService.MarkPaidAsync`, called by the provider webhook later).
- The platform fee (10%) is stored on each payment when it is created. The student pays the listed price only.
- **No real provider yet.** In Development a sandbox provider sends you to `/dev/pay/{id}` to choose Paid or Failed. In Production no methods show until a real `IPaymentProvider` is registered in `Program.cs` (Instapay, Fawry, wallets, cards).
- Group pricing, approval and join questions will be set on the group settings screen. Until then, set them in SQL:

```sql
UPDATE Groups SET PriceType = 3, PriceMinor = 25000, Currency = N'EGP' WHERE Slug = 'math-1';  -- 1 Free, 2 Subscription, 3 OneTime; 25000 = 250.00
-- Subscription: PriceType = 2, BillingPeriod = 1 (Monthly) or 2 (Annual)
UPDATE Groups SET RequiresApproval = 1 WHERE Slug = 'math-1';  -- free groups only
INSERT INTO JoinQuestions (GroupId, Text, SortOrder) SELECT Id, N'What grade are you in?', 1 FROM Groups WHERE Slug = 'math-1';
```

After pulling, add a migration: `Add-Migration JoinAndPayments`, then `Update-Database`. Log in as a student and open `/g/math-1/join`.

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
