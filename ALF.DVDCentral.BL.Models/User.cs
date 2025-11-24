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
        public int Id { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName("Last Name")]
        public string LastName { get; set; }
        public string Password { get; set; }
        [DisplayName("User Id")]
        public string UserId { get; set; }
        public string FullName { get { return $"{LastName}, {FirstName}"; } }
    }
}
