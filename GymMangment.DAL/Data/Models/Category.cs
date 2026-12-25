using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.Models
{
    public class Category: baseEntity
    {
        public string categoryName { get; set; } = string.Empty;
        public ICollection<Session> sessions { get; set; } = new List<Session>();
    }
}
