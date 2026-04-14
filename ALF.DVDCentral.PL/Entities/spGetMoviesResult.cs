

namespace ALF.DVDCentral.PL.Entities
{
    public class spGetMoviesResult : IEntity
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = null!;

        public Guid FormatId { get; set; }

        public Guid DirectorId { get; set; }

        public Guid RatingId { get; set; }

        public double Cost { get; set; }

        public int InStkQty { get; set; }

    }
}
