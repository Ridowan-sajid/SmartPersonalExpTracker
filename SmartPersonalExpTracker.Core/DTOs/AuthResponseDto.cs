using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPersonalExpTracker.Core.DTOs
{
    public class AuthResponseDto
    {
        public Guid UserID { get; set; }
        public string? Full_name { get; set; }
        public string? Email { get; set; }
        public string? Default_curreny { get; set; }
        public string? Gender { get; set; }
        public string Token { get; set; } = string.Empty;
    }
}
