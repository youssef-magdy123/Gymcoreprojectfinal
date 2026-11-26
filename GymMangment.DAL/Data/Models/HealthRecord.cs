using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.Models
{
    public class HealthRecord: baseEntity
    {
        public decimal height { get; set; }
        public decimal weight { get; set; }
        public string notes { get; set; }
        public string bloodType { get; set; }

        #region relationships
        public Member member { get; set; }
        public int memberId { get; set; }
        #endregion
    }
}
