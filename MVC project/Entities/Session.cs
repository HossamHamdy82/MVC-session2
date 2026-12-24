using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_project.Entities
{
    public class Session : BaseEntity
    {
        [ForeignKey(nameof(Trainer))]
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        [NotMapped]
        public string Status => StartTime > DateTime.Now ? "Upcoming" : EndTime > DateTime.Now ? "Ongoing" : "Completed";
    }
    
}
