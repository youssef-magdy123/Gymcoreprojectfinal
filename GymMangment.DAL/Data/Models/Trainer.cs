using GymMangment.DAL.Data.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.Models
{
    public class Trainer: GymUser
    {
       public specialstis specialstis { get; set; }
        //hiredate => createdat from baseEntity
        #region relationships
        public ICollection<Session> sessions { get; set; } = default!;
        #endregion
    }
}
