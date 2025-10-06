namespace AllSet
{
    public sealed class CalendarSlot
    {
        public string Id { get; set; } = string.Empty;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Teacher { get; set; } = string.Empty;
        public string Display => $"{Start:ddd dd MMM, HH:mm} - {End:HH:mm} · {Teacher}";
    }

    public sealed class Booking
    {
        public string Id { get; set; } = string.Empty;
        public CalendarSlot Slot { get; set; } = new CalendarSlot();
        public string StudentName { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public string Display => $"{Slot.Display} · {StudentName}";
    }
}

