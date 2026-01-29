namespace ALF.DVDCentral.PL.Entities
{
    // Interface is like a contract. You promise to have it's properties when used.
    public interface IEntity
    {
        Guid Id { get; set; }
    }
}
