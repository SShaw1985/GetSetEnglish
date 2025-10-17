using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using System.Linq;

namespace AllSet.Services
{
    public interface IGoogleCalendarService
    {
        Task<IReadOnlyList<CalendarSlot>> GetAvailableSlotsAsync(DateTime from, DateTime to, CancellationToken ct = default);
        Task<string> CreateBookingAsync(CalendarSlot slot, string studentName, string? notes, string? attendeeEmail = null, CancellationToken ct = default);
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
            try
            {
                // Since the file is configured as MauiAsset with LogicalName, we can access it directly by filename
                var fileName = Path.GetFileName(options.ServiceAccountAssetPath);
                using var stream = await FileSystem.OpenAppPackageFileAsync(fileName);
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
            catch (Exception ex)
            {
                // Log the exception properly instead of just storing in a variable
                System.Diagnostics.Debug.WriteLine($"Failed to create Google Calendar client: {ex.Message}");
                throw new InvalidOperationException($"Failed to initialize Google Calendar service: {ex.Message}", ex);
            }
        }

        public async Task<IReadOnlyList<CalendarSlot>> GetAvailableSlotsAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            try
            {
                // Generate potential time slots (e.g., hourly slots from 9 AM to 5 PM)
                var potentialSlots = GeneratePotentialSlots(from, to);
                
                // Get existing bookings/events
                var existingEvents = await GetExistingEventsAsync(from, to, ct);
                
                // Filter out slots that overlap with existing bookings
                var availableSlots = potentialSlots.Where(slot => 
                    !existingEvents.Any(booking => IsSlotOverlapping(slot, booking))).ToList();
                
                return availableSlots;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to get available slots: {ex.Message}");
                throw new InvalidOperationException($"Failed to retrieve calendar slots: {ex.Message}", ex);
            }
        }

        private List<CalendarSlot> GeneratePotentialSlots(DateTime from, DateTime to)
        {
            var slots = new List<CalendarSlot>();
            
            // Define business hours (9 AM to 5 PM)
            var businessStartHour = 9;
            var businessEndHour = 17;
            
            // Generate slots for each day in the range
            for (var date = from.Date; date <= to.Date; date = date.AddDays(1))
            {
                // Skip weekends (optional - remove if you want weekend slots)
                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    continue;
                
                // Generate hourly slots within business hours
                for (var hour = businessStartHour; hour < businessEndHour; hour++)
                {
                    var slotStart = date.AddHours(hour);
                    var slotEnd = slotStart.AddHours(1);
                    
                    // Only include slots that fall within the requested time range
                    if (slotStart >= from && slotEnd <= to)
                    {
                        slots.Add(new CalendarSlot
                        {
                            Id = string.Empty, // Will be set when booking is created
                            Start = slotStart,
                            End = slotEnd,
                            Teacher = "Available Teacher", // You might want to make this configurable
                        });
                    }
                }
            }
            
            return slots;
        }

        private async Task<List<CalendarSlot>> GetExistingEventsAsync(DateTime from, DateTime to, CancellationToken ct)
        {
            using var service = await CreateClientAsync(ct);
            var req = service.Events.List(options.CalendarId);
            req.TimeMin = from;
            req.TimeMax = to;
            req.SingleEvents = true;
            req.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

            var events = await req.ExecuteAsync(ct);
            var bookedSlots = new List<CalendarSlot>();
            
            if (events.Items != null)
            {
                foreach (var ev in events.Items)
                {
                    if (ev.Start?.DateTime == null || ev.End?.DateTime == null)
                        continue;

                    bookedSlots.Add(new CalendarSlot
                    {
                        Id = ev.Id ?? string.Empty,
                        Start = ev.Start.DateTime.Value,
                        End = ev.End.DateTime.Value,
                        Teacher = ev.Organizer?.DisplayName ?? ev.Organizer?.Email ?? "Teacher",
                    });
                }
            }
            
            return bookedSlots;
        }

        private static bool IsSlotOverlapping(CalendarSlot potentialSlot, CalendarSlot bookedSlot)
        {
            // Check if the potential slot overlaps with the booked slot
            // Two slots overlap if one starts before the other ends
            return potentialSlot.Start < bookedSlot.End && potentialSlot.End > bookedSlot.Start;
        }

        public async Task<string> CreateBookingAsync(CalendarSlot slot, string studentName, string? notes, string? attendeeEmail = null, CancellationToken ct = default)
        {
            try
            {
                using var service = await CreateClientAsync(ct);
                
                // Create attendees list
                var attendees = new List<EventAttendee>();
                
                // Add the service account as an attendee (organizer)
                if (!string.IsNullOrWhiteSpace(options.ImpersonateUser))
                {
                    attendees.Add(new EventAttendee
                    {
                        Email = options.ImpersonateUser,
                        DisplayName = "Teacher",
                        Organizer = true
                    });
                }
                
                // Add the student as an attendee if email is provided
                if (!string.IsNullOrWhiteSpace(attendeeEmail))
                {
                    attendees.Add(new EventAttendee
                    {
                        Email = attendeeEmail,
                        DisplayName = studentName,
                        ResponseStatus = "needsAction" // Student needs to respond
                    });
                }
                
                var newEvent = new Event
                {
                    Summary = $"Lesson with {studentName}",
                    Description = notes,
                    Start = new EventDateTime { DateTime = slot.Start },
                    End = new EventDateTime { DateTime = slot.End },
                    Attendees = attendees,
                    // Set reminders for both attendees
                    Reminders = new Event.RemindersData
                    {
                        UseDefault = false,
                        Overrides = new List<EventReminder>
                        {
                            new EventReminder { Method = "email", Minutes = 24 * 60 }, // 24 hours before
                            new EventReminder { Method = "popup", Minutes = 15 } // 15 minutes before
                        }
                    }
                };

                var insertReq = service.Events.Insert(newEvent, options.CalendarId);
                
                // Send notifications to attendees
                insertReq.SendNotifications = true;
                
                var created = await insertReq.ExecuteAsync(ct);
                return created.Id ?? string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to create booking: {ex.Message}");
                throw new InvalidOperationException($"Failed to create calendar booking: {ex.Message}", ex);
            }
        }

        public async Task<IReadOnlyList<Booking>> GetMyBookingsAsync(CancellationToken ct = default)
        {
            try
            {
                using var service = await CreateClientAsync(ct);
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
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to get my bookings: {ex.Message}");
                throw new InvalidOperationException($"Failed to retrieve bookings: {ex.Message}", ex);
            }
        }
    }
}

