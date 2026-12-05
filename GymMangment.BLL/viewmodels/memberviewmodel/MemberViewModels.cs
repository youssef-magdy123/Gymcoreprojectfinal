using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.BLL.viewmodels.memberviewmodel
{
    public class MemberViewModels
    {
        public int Id { get; set; }
        public string? photo { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phonenumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;

    }
}
