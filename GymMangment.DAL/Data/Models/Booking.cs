using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.Models
{
    public class Booking : baseEntity
    {
        public Member member { get; set; } = null!;
        public int memberId { get; set; }
        public Session session { get; set; } = null!;
        public int sessionId { get; set; }

        //public DateTime bokkingDate =>createdat
        public bool isAttended { get; set; }

    }
}
