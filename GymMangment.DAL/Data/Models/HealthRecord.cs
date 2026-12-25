using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.Models
{
    public class HealthRecord: baseEntity
    {
        public decimal height { get; set; }
        public decimal weight { get; set; }
        public string notes { get; set; } = string.Empty;
        public string bloodType { get; set; } = string.Empty;

        #region relationships
        public Member member { get; set; } = null!;
        public int memberId { get; set; }
        #endregion
    }
}
