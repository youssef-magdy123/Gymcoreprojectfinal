using GymMangment.DAL.Data.Dbcontext;
using GymMangment.DAL.Data.Models;
using GymMangment.DAL.Repository.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Repository
{
    public class SessionRepository : GenaricRepository<Session>, ISessionRepository
    {
        public SessionRepository(gymdbcontext dbcontext) : base(dbcontext)
        {
        }
    }
}
