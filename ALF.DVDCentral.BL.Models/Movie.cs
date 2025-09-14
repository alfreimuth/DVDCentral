using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL.Models
{
    public class Movie
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int FormatId { get; set; }
        public int GenreId { get; set; }
        public int RatingId { get; set; }
        public float Cost { get; set; }
        public int InStkQty { get; set; }
        public string ImagePath { get; set; }
    }
}
