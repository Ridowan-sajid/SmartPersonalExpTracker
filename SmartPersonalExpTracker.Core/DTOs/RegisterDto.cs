using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPersonalExpTracker.Core.DTOs
{
    public class RegisterDto
    {
        public string Full_name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Default_curreny { get; set; } = "BDT";
        public GenderOptions? Gender { get; set; }
    }
}
