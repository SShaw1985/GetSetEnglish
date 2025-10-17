## Google Calendar Integration Setup (Service Account)

Follow these steps to enable Google Calendar for the app using a Service Account.

### 1) Create a Google Cloud project
- Go to Google Cloud Console (`https://console.cloud.google.com/`).
- Create a new project or select an existing one.

### 2) Enable the Calendar API
- In your project, open APIs & Services → Library.
- Search for "Google Calendar API" and click Enable.

### 3) Create a Service Account
- Go to IAM & Admin → Service Accounts → Create Service Account.
- Give it a name (e.g., "AllSet Calendar SA"), click Create and Continue.
- Grant minimal roles (you can skip roles here; sharing the calendar provides access). Finish.
- Open the service account → Keys → Add key → Create new key → JSON. Download the JSON file.

Important: Treat the JSON as a secret. Do not commit real credentials to source control.

### 4) Share the target calendar with the Service Account
- Open Google Calendar (`https://calendar.google.com`).
- Hover the calendar → Settings and sharing.
- Under "Share with specific people or groups", add the service account email (the one ending with `iam.gserviceaccount.com`).
- Grant "Make changes to events" permission.

### 5) Configure the app
- Place the downloaded JSON into the app at `Resources/Raw/google-service-account.json` (or another path you prefer).
- In `MauiProgram.cs`, set the options:
  - `CalendarId`: the calendar email (or `primary` if using a user calendar with delegation).
  - `ServiceAccountAssetPath`: if you changed the JSON path.
  - `ImpersonateUser` (optional): for Google Workspace domain-wide delegation. Set to a user who owns or can edit the calendar.

### 6) Domain-wide delegation (optional; Workspace only)
If you need the Service Account to act on behalf of a user across your domain:
- In the service account details, enable "Enable G Suite Domain-wide Delegation" (may appear as "Domain-wide delegation").
- Note the Client ID.
- Go to Admin Console → Security → Access and Data Control → API Controls → Domain-wide delegation.
- Add a new API client with the Service Account Client ID and scopes:
  - `https://www.googleapis.com/auth/calendar`
- In the app options, set `ImpersonateUser` to a user with calendar access.

### 7) Test
- Build and run the app.
- Ensure your `CalendarId` is correct and the service account has access.
- The app should list events and allow creating bookings.

### Notes & Troubleshooting
- 403/insufficientPermissions: Verify the calendar is shared with the service account or delegation is configured.
- 404/notFound: Check `CalendarId` spelling or whether the account can see that calendar.
- Timezones: Events are created with local device times; update if you need a specific timezone.
- Security: Use secure storage or environment variables for secrets in production; the included JSON path is for development convenience.





