namespace HRMSMVC.Models
{
    public class EventListCombine
    {
        public List<EventList>? EventCLists {  get; set; }
        public EventList EventList { get; set; }

        public List<EventType>? EventType { get; set; }
    }
}
