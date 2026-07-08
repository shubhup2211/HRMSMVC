namespace HRMSMVC.Models
{
    public class EventList
    {
        public int EventListId { get; set; }
        public string Title { get; set; }

        public string Status { get; set; }
        public int EventId { get; set; }
        public DateTime Date { get; set; }
    }
}
