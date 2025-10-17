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


### 4) Share the target calendar with the Service Account
- Open Google Calendar (`https://calendar.google.com`).
- Hover the calendar → Settings and sharing.
- Under "Share with specific people or groups", add the service account email (the one ending with `iam.gserviceaccount.com`).
- Grant "Make changes to events" permission.
