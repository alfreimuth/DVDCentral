using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        [DisplayName("Order #")]
        public Guid OrderId { get; set; }
        public int Quantity { get; set; }
        [DisplayName("Movie Id")]
        public Guid MovieId { get; set; }
        [DisplayName("Movie Title")]
        public string Title { get; set; } = string.Empty;
        [DisplayName("Image")]
        public string ImagePath { get; set; } = string.Empty;
        [DisplayFormat(DataFormatString = "{0:C}")]
        public float Cost { get; set; }
    }
}
