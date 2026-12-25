using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.Models
{
    public class Membership:baseEntity
    {
        public Member member { get; set; } = null!;
        public int memberId { get; set; }
        public Plan plan { get; set; } = null!;
        public int planId { get; set; }

        //public DateTime startDate { get; set; }
        // start date is createdat from baseEntity
        public string status => endDate > DateTime.Now ? "Active" : "Expired";
        public bool isActive => endDate > DateTime.Now;
        public DateTime endDate { get; set; }
    }
}
