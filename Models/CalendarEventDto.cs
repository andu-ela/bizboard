public class CalendarEventDto
{
    public string Title { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime? End { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Color { get; set; } = "#3788d8";
}
