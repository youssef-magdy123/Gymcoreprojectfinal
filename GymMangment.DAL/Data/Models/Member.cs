using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.Models
{
    public class Member : GymUser
    {
        public static string name { get; set; } = string.Empty;
        public string? photo { get; set; }

        #region relationships
        public HealthRecord healthRecord { get; set; } = default!;
        public ICollection<Membership> memberships { get; set; } = new List<Membership>();
        public ICollection<Booking> bokking { get; set; } = new List<Booking>();
        #endregion
    }
}
