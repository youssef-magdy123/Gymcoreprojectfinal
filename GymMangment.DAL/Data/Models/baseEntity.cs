
using System;

namespace GymMangment.DAL.Data.Models
{
    public abstract class baseEntity
    {
        public int Id { get; set; }
        public DateTime createdat { get; set; }
        public DateTime updatedat { get; set; }
    }
}
