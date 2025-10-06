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
        public Task<IReadOnlyList<CalendarSlot>> GetAvailableSlotsAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            // Stub data
            var slots = Enumerable.Range(0, 10)
                .Select(i => new CalendarSlot
                {
                    Id = Guid.NewGuid().ToString(),
                    Start = DateTime.Now.AddHours(i + 1),
                    End = DateTime.Now.AddHours(i + 2),
                    Teacher = "María García",
                })
                .ToList();
            return Task.FromResult<IReadOnlyList<CalendarSlot>>(slots);
        }

        public Task<string> CreateBookingAsync(CalendarSlot slot, string studentName, string? notes, CancellationToken ct = default)
        {
            // Return fake confirmation id
            return Task.FromResult(Guid.NewGuid().ToString("N"));
        }

        public Task<IReadOnlyList<Booking>> GetMyBookingsAsync(CancellationToken ct = default)
        {
            var items = Enumerable.Range(0, 3).Select(i => new Booking
            {
                Id = Guid.NewGuid().ToString(),
                Slot = new CalendarSlot
                {
                    Id = Guid.NewGuid().ToString(),
                    Start = DateTime.Now.AddDays(i).AddHours(10),
                    End = DateTime.Now.AddDays(i).AddHours(11),
                    Teacher = "John Smith"
                },
                StudentName = "Student",
            }).ToList();
            return Task.FromResult<IReadOnlyList<Booking>>(items);
        }
    }
}

