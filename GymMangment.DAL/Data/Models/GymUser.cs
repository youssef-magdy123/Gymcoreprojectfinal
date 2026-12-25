using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using GymMangment.DAL.Data.Models.Enums;

namespace GymMangment.DAL.Data.Models
{
    public abstract class GymUser : baseEntity
    {
        public string Name { get; set; }=default!;  
        public string Email { get; set; } = default!;
        public string phone { get; set; } = string.Empty;
        public DateOnly Birthofdate { get; set; }
        public  userAddress Address { get; set; } = default!;
        public Gender Gender { get; set; } = default!;
        [Owned]
        public class userAddress
        {
            public string Country { get; set; } = string.Empty;
            public string City { get; set; } = string.Empty;
            public string Street { get; set; } = string.Empty;
            public string BuildingNumber { get; set; } = string.Empty;
        }
    }
}
