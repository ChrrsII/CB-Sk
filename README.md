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
| G1 Community | `/g/{slug}` | `Components/Pages/GroupPages/Community.razor` |
| G2 Post | `/g/{slug}/post/{id}` | `GroupPages/PostView.razor` |
| G3 Classroom | `/g/{slug}/classroom` | `GroupPages/Classroom.razor` |
| G4 Calendar | `/g/{slug}/calendar` | `GroupPages/Calendar.razor` |
| G5 Event | `/g/{slug}/calendar/{id}` | `GroupPages/EventView.razor` |
| G6 Members | `/g/{slug}/members` | `GroupPages/Members.razor` |
| G7 Map | `/g/{slug}/map` | `GroupPages/MemberMap.razor` |
| G8 About | `/g/{slug}/about` | `GroupPages/About.razor` |
| C1 Course | `/g/{slug}/classroom/{id}` (+ `/buy`) | `GroupPages/CourseHome.razor`, `CourseBuy.razor` |
| C2 Lesson | `…/lesson/{id}` | `GroupPages/LessonView.razor` |
| C3 Work list | `…/work` | `GroupPages/WorkList.razor` |
| C4 Assignment | `…/work/assignment/{id}` | `GroupPages/AssignmentView.razor` |
| C5 Take quiz | `…/work/quiz/{id}` | `GroupPages/QuizTake.razor` |
| C6 Quiz result | `…/work/quiz/{id}/result/{attemptId}` | `GroupPages/QuizResult.razor` |
| C7 Grades and reports | `…/grades` | `GroupPages/Grades.razor` |
| T1 Course editor | `…/classroom/{id}/edit` | `GroupPages/CourseEditor.razor` |
| T2 Lesson editor | `…/lesson/{id}/edit` | `GroupPages/LessonEditor.razor` |
| T3 Assignment editor | `…/work/assignment/new`, `/{id}/edit` | `GroupPages/WorkEditor.razor` |
| T4 Quiz editor | `…/work/quiz/new`, `/{id}/edit` (forms: `…/work/form/new`, `/{id}/edit`) | `GroupPages/QuizEditor.razor`, `WorkEditor.razor` |
| T5 Submissions | `…/work/{assignment|quiz|form}/{id}/submissions` (+ `/{id}/submissions.csv`) | `GroupPages/Submissions.razor`, `Services/StaffExports.cs` |
| T6 Grade | `…/work/submissions/{id}`, `…/work/attempts/{id}` | `GroupPages/GradeWork.razor` |
| T7 Gradebook | `…/classroom/{id}/gradebook` (+ `.csv`) | `GroupPages/Gradebook.razor` |
| T8 Weekly reports | `…/classroom/{id}/reports` | `GroupPages/Reports.razor`, `Services/ReportService.cs` |
| T9 Event editor | `/g/{slug}/calendar/new`, `/{id}/edit` | `GroupPages/EventEditor.razor` |
| T10 Attendance | `/g/{slug}/calendar/{id}/attendance` | `GroupPages/Attendance.razor` |
| R1 Parent dashboard | `Components/Pages/Parent/ParentHome.razor` |
| R2 Child performance | `Components/Pages/Parent/ChildCourse.razor` |
| R3 Weekly reports | `Components/Pages/Parent/ChildReports.razor` |
| R4 Child payments | `Components/Pages/Parent/ChildPayments.razor` |
| R5 Parent notifications | `Components/Pages/Parent/ParentNotifications.razor` |
| R6 Parent account | `Components/Pages/Parent/ParentAccount.razor` |
| R7 Linked children | `Components/Pages/Parent/ParentChildren.razor` |
| X1 Admin dashboard | `Components/Pages/Admin/AdminHome.razor` |
| X2 Users | `Components/Pages/Admin/AdminUsers.razor` |
| X3 Groups | `Components/Pages/Admin/AdminGroups.razor` |
| X4 Payments and fees | `Components/Pages/Admin/AdminPayments.razor` (CSV: `Services/AdminExports.cs`) |
| X5 Payment providers | `Components/Pages/Admin/AdminProviders.razor` |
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

### Notes on G1 to G8

- All group pages share `GroupPageBase` (finds the group and your role; non-members are sent to the About page) and `GroupHeader` (name and tabs).
- **Feed (G1, G2):** text posts with an optional link, up to 10 categories (staff-only ones marked 🔒), sorting (Default = pinned first then latest activity; Top = most likes), likes, one level of comments, report, edit, delete, pin. Ban deletes the member's posts and comments from the last 7 days. Images and files wait for file storage.
- **Classroom (G3):** create and reorder courses (Open, Buy now, Time unlock, Private). Buy now stays locked until course payments exist; the progress bar shows 0% until lessons exist (C screens).
- **Calendar (G4, G5):** month and list views, weeks start on Saturday, times in your own time zone. Repeating events (weekly, monthly) never end for now. Join meeting opens 15 minutes before the start. Staff see Attendance (tick who came) and Edit.
- **Members (G6):** parents are not listed. Only the Teacher can make or remove an Assistant; an Assistant can remove or ban Students only.
- **Map (G7):** shows members who tick "Show my city" in Settings. Pins come from a built-in list of Egyptian cities (`Services/EgyptCities.cs`); the map uses OpenStreetMap through Leaflet loaded from unpkg (`wwwroot/map.js`).
- **About (G8):** public. Cover, video (YouTube and Vimeo embed), rules and price come from the Group row; the group settings screen will edit them. Until then:

```sql
UPDATE Groups SET Rules = N'Be kind. No spam.', CoverUrl = N'https://example.com/cover.jpg', VideoUrl = N'https://www.youtube.com/watch?v=XXXX' WHERE Slug = 'math-1';
```

If you have not migrated since G9, the one migration after C1 to C7 covers G9, G1 to G8 and C1 to C7 together (see below).

### Notes on C1 to C7

- There is no teacher editor yet (T1 to T8), so course content is added with SQL for now (below). Students only see published courses, lessons and work.
- **Access:** Open, Time unlock (after the date), Buy now (after payment, through `/buy` and the payment provider, 10% fee as usual), Private (staff only). Staff preview everything but cannot turn work in.
- **Lessons:** video link (YouTube and Vimeo play inline, `.mp4` plays directly), text, file links, Mark complete, previous and next, comments. Drip: a lesson or module opens N days after the student joined.
- **Assignments:** text and/or a link (file and photo uploads come with file storage; students paste a Google Drive link). Resubmitting follows the item's rules (allow late, allow resubmit).
- **Quizzes:** choice questions are graded automatically. Short and long answers show "Waiting for grading" until the Teacher marks them (grading screen is T6). Timer, opening and closing times and attempts are enforced on the server. Answers save on every Save, Next and Previous.
- **Grades (C7):** raw scores and total points earned out of points possible for graded items. No weights and no combined percentage. Reports appear when their status is Sent (T8 will create and send them).

Sample content for the group `math-1` (replace the ids that the INSERTs return):

```sql
DECLARE @g int = (SELECT Id FROM Groups WHERE Slug = 'math-1');
INSERT INTO Courses (GroupId, Title, Description, Access, PriceMinor, SortOrder, IsPublished) VALUES (@g, N'Algebra', N'Term 1', 1, 0, 1, 1);
DECLARE @c int = SCOPE_IDENTITY();
INSERT INTO CourseModules (CourseId, Title, SortOrder) VALUES (@c, N'Unit 1', 1);
DECLARE @m int = SCOPE_IDENTITY();
INSERT INTO Lessons (CourseId, ModuleId, Title, VideoUrl, Body, SortOrder, IsPublished) VALUES (@c, @m, N'Lesson 1', N'https://www.youtube.com/watch?v=XXXX', N'Notes', 1, 1);
-- WorkItems.Type: 1 Assignment, 2 Quiz, 3 External form
INSERT INTO WorkItems (CourseId, Type, Title, Instructions, DueUtc, MaxScore, IsPublished, AllowLate, AllowResubmit, MaxAttempts, ShowAnswers, OneQuestionAtATime)
VALUES (@c, 1, N'Homework 1', N'Solve page 10', DATEADD(day, 7, SYSUTCDATETIME()), 10, 1, 1, 1, 1, 0, 0);
INSERT INTO WorkItems (CourseId, Type, Title, MaxScore, IsPublished, AllowLate, AllowResubmit, MaxAttempts, TimeLimitMinutes, ShowAnswers, OneQuestionAtATime)
VALUES (@c, 2, N'Quiz 1', 3, 1, 1, 1, 2, 10, 1, 0);
DECLARE @q int = SCOPE_IDENTITY();
-- QuestionType: 1 multiple choice, 2 multi-select, 3 true/false, 4 short, 5 long. CorrectAnswer is an option index ("1"), indexes ("0,2") or true/false.
INSERT INTO QuizQuestions (WorkItemId, Type, Text, Points, SortOrder, OptionsJson, CorrectAnswer) VALUES (@q, 1, N'2 + 2 = ?', 1, 1, N'["3","4","5"]', N'1');
INSERT INTO QuizQuestions (WorkItemId, Type, Text, Points, SortOrder, CorrectAnswer) VALUES (@q, 3, N'Zero is even', 1, 2, N'true');
INSERT INTO QuizQuestions (WorkItemId, Type, Text, Points, SortOrder) VALUES (@q, 4, N'Name a prime number', 1, 3);
```

After pulling, add one migration for everything since G9: `Add-Migration LearningScreens`, then `Update-Database`.

### Notes on T1 to T10 (teaching tools)

- For the Teacher and the Assistant only. Entry points: the course page (C1) shows an editor bar and the course's work list for staff; the classroom cards have Edit; the calendar has Add event; an event has Edit and Attendance. Only the Teacher sees Delete course.
- **Content links, no uploads:** video, files and photos are links until file storage exists (the lesson and assignment editors say so).
- **Notifications:** publishing an assignment, quiz or form tells students once (`WorkItems.NotifiedUtc`); items with a future publish time are announced by the background job. Grading and returning notify the student. Send reminder notifies students who have not submitted.
- **Quiz editor:** choice questions take the right option number (starting at 1); short and long answers are marked in T6. Changing questions after students attempted does not re-grade old attempts.
- **Gradebook (T7):** raw scores only, total earned out of possible for graded items. Scores of external forms are typed there. CSV export opens in Excel with Arabic names.
- **Weekly reports (T8):** the schedule (weekday, time, automatic or review) is per course. `Services/BackgroundJobs.cs` runs every minute on the web server: it prepares drafts at the chosen time, sends them when "automatic" is on, sends event reminders, and announces scheduled work. It only works on a single server and while the site is running. The report text counts lessons completed, work due that week with its status and score, and attendance. Sending notifies the student and the linked parent on the website only.
- **Events (T9, T10):** a time zone and a course limit ("everyone" or students of one course) can be set; a reminder is sent before the start. Attendance is Present or Absent per student for each occurrence of the event (the last 8 occurrences can be marked).
- The old inline Add event form and the Going-list attendance on the Event page were replaced by T9 and T10.

After pulling, add one migration for everything since C1 to C7: `Add-Migration TeachingTools`, then `Update-Database` (if you have not migrated since G9, one migration covers it all).

## Parent area and platform admin (R1-R7, X1-X5)

- Run a migration for the new columns and tables: `Add-Migration ParentAndAdmin`, then `Update-Database`.
- Make yourself a platform admin, then log in again:
  `UPDATE AspNetUsers SET IsPlatformAdmin = 1 WHERE Email = 'you@example.com';`
- A parent without an email sees only the email prompt (R6). Each parent page checks the child in the URL belongs to that parent.
- X5 switches providers on or off; in Production every provider is off until enabled there. Keys are stored encrypted.
- Payout requests are created from the earnings screen (S6, not built yet). For testing:
  `INSERT INTO PayoutRequests (GroupId, AmountMinor, Currency, AccountDetails, Status, RequestedUtc) VALUES (1, 50000, 'EGP', 'Vodafone Cash 010...', 1, SYSUTCDATETIME());`

## Fixes after first testing

- New migration: `Add-Migration AttachmentsAndPosting`, then `Update-Database` (adds the Attachments table and Group.PostPermission).
- Uploaded files are stored in `CB-Skool/App_Data/uploads` (not in git; back this folder up). Limits: 5 files per upload, 20 per item, 10 MB each. Served only to members who may see the post, lesson, assignment or hand-in (`Services/AttachmentEndpoints.cs`).
- Profile pictures: Settings > Account. Files in `CB-Skool/App_Data/avatars`, served at `/avatar/{userId}`; adds `AppUser.AvatarFile`, so it needs a migration too.
- Group settings (`/g/{slug}/settings`, owner only): who can start a new post.
- Quiz timer bug: the deadline was sent without a UTC marker, so the browser read it as local time and submitted at once. Fixed in `QuizTake.razor`.
- Login: an unclaimed parent account now gets its own message pointing to `/parent/claim`.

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
