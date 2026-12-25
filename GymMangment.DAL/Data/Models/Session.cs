using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.Models
{
    public class Session:baseEntity
    {
        public string description { get; set; } = default!;
        public int capacity { get; set; }
        public DateTime startTime { get; set; }
        public DateTime endTime { get; set; }
        public Trainer trainer { get; set; } = default!;
        public int trainerId { get; set; }
        public Category category { get; set; } = default!;
        public int categoryId { get; set; }

        public ICollection<Booking> bokking { get; set; } = new List<Booking>();

    }
}
