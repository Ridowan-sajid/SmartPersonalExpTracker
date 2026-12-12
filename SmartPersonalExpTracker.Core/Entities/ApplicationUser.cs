using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPersonalExpTracker.Core.Entities
{
    public class ApplicationUser
    {
        public Guid UserID { get; set; }
        public string? Full_name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Default_curreny { get; set; }
        public string? Gender { get; set; }
        public DateTime createdAt { get; set; }= DateTime.Now;
    }
}
