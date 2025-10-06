using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;

namespace AllSet.Services
{
    public interface IGoogleCalendarService
    {
        Task<IReadOnlyList<CalendarSlot>> GetAvailableSlotsAsync(DateTime from, DateTime to, CancellationToken ct = default);
        Task<string> CreateBookingAsync(CalendarSlot slot, string studentName, string? notes, CancellationToken ct = default);
        Task<IReadOnlyList<Booking>> GetMyBookingsAsync(CancellationToken ct = default);
    }

    public sealed class GoogleCalendarService : IGoogleCalendarService
    {
        private readonly GoogleCalendarOptions options;

        public GoogleCalendarService(GoogleCalendarOptions options)
        {
            this.options = options;
        }

        private async Task<CalendarService> CreateClientAsync(CancellationToken ct)
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync(options.ServiceAccountAssetPath);
            using var mem = new MemoryStream();
            await stream.CopyToAsync(mem, ct);
            mem.Position = 0;

            GoogleCredential credential = GoogleCredential.FromStream(mem)
                .CreateScoped(CalendarService.Scope.Calendar);

            if (!string.IsNullOrWhiteSpace(options.ImpersonateUser))
            {
                credential = credential.CreateWithUser(options.ImpersonateUser);
            }

            var service = new CalendarService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "AllSet",
            });

            return service;
        }

        public async Task<IReadOnlyList<CalendarSlot>> GetAvailableSlotsAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            var service = await CreateClientAsync(ct);
            var req = service.Events.List(options.CalendarId);
            req.TimeMin = from;
            req.TimeMax = to;
            req.SingleEvents = true;
            req.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

            var events = await req.ExecuteAsync(ct);
            var slots = new List<CalendarSlot>();
            if (events.Items != null)
            {
                foreach (var ev in events.Items)
                {
                    if (ev.Start?.DateTime == null || ev.End?.DateTime == null)
                        continue;

                    slots.Add(new CalendarSlot
                    {
                        Id = ev.Id ?? string.Empty,
                        Start = ev.Start.DateTime.Value,
                        End = ev.End.DateTime.Value,
                        Teacher = ev.Organizer?.DisplayName ?? ev.Organizer?.Email ?? "Teacher",
                    });
                }
            }
            return slots;
        }

        public async Task<string> CreateBookingAsync(CalendarSlot slot, string studentName, string? notes, CancellationToken ct = default)
        {
            var service = await CreateClientAsync(ct);
            var newEvent = new Event
            {
                Summary = $"Lesson with {studentName}",
                Description = notes,
                Start = new EventDateTime { DateTime = slot.Start },
                End = new EventDateTime { DateTime = slot.End },
            };

            var insertReq = service.Events.Insert(newEvent, options.CalendarId);
            var created = await insertReq.ExecuteAsync(ct);
            return created.Id ?? string.Empty;
        }

        public async Task<IReadOnlyList<Booking>> GetMyBookingsAsync(CancellationToken ct = default)
        {
            var service = await CreateClientAsync(ct);
            var req = service.Events.List(options.CalendarId);
            req.TimeMin = DateTime.UtcNow.AddDays(-30);
            req.TimeMax = DateTime.UtcNow.AddDays(60);
            req.SingleEvents = true;
            req.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

            var events = await req.ExecuteAsync(ct);
            var items = new List<Booking>();
            if (events.Items != null)
            {
                foreach (var ev in events.Items)
                {
                    if (ev.Start?.DateTime == null || ev.End?.DateTime == null)
                        continue;

                    var slot = new CalendarSlot
                    {
                        Id = ev.Id ?? string.Empty,
                        Start = ev.Start.DateTime.Value,
                        End = ev.End.DateTime.Value,
                        Teacher = ev.Organizer?.DisplayName ?? ev.Organizer?.Email ?? "Teacher",
                    };

                    items.Add(new Booking
                    {
                        Id = ev.Id ?? string.Empty,
                        Slot = slot,
                        StudentName = ev.Summary ?? "",
                        Notes = ev.Description,
                    });
                }
            }
            return items;
        }
    }
}

