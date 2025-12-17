namespace WebApplication1.Models
{
    public class Session
    {
        public int Id { get; set; }
        public int CoachId { get; set; }
        public int ClassTypeId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Capacity { get; set; }
        public string? Description { get; set; }

        public CoachProfile Coach { get; set; }
        public ClassType ClassType { get; set; }
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
    }
}
