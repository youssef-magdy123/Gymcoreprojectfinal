using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.BLL.viewmodels.memberviewmodel
{
    public class MemberViewModels
    {
        public int Id { get; set; }
        public string? photo { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phonenumber { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }

    }
}
