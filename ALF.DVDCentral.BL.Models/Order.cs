using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL.Models
{
    public class Order
    {
        public int Id { get; set; }
        [DisplayName("Customer Id")]
        public int CustomerId { get; set; }
        [DisplayName("Date Ordered")]
        public DateTime OrderDate { get; set; }
        [DisplayName("Date Shipped")]
        public DateTime ShipDate { get; set; }
        [DisplayName("User Id")]
        public int UserId { get; set; }
        public List<OrderItem> OrderItems { get; set; } 
    }
}
