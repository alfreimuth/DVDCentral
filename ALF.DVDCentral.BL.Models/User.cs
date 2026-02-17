using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL.Models
{
    public class User
    {
        public Guid Id { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set; } = string.Empty;
        [DisplayName("Last Name")]
        public string LastName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        [DisplayName("User Id")]
        public string UserId { get; set; } = string.Empty;
        [DisplayName("Image")]
        public string ImagePath { get; set; } = string.Empty;
        [DisplayName("Full Name")]
        public string FullName { get { return $"{LastName}, {FirstName}"; } }
    }
}
