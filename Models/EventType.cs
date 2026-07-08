using System.ComponentModel.DataAnnotations;

namespace HRMSMVC.Models
{
    public class EventType
    {
        [Key]
        public int EventId { get; set; }
        public string EventName { get; set; }
        public string Color { get; set; }

    }
}
