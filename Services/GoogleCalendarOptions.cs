namespace AllSet.Services
{
    public sealed class GoogleCalendarOptions
    {
        public string CalendarId { get; set; } = string.Empty; // e.g. primary or a calendar address
        public string ServiceAccountAssetPath { get; set; } = "Resources/Raw/google-service-account.json";
        public string? ImpersonateUser { get; set; } // optional: user to impersonate for domain-wide delegation
    }
}





