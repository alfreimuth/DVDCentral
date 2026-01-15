namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utMovieGenre
{
    protected DVDCentralEntities dc;
    protected IDbContextTransaction? transaction;
    [TestInitialize]
    public void Initialize()
    {
        dc = new DVDCentralEntities();
        transaction = dc.Database.BeginTransaction();
    }

    [TestCleanup]
    public void Cleanup()
    {
        transaction.Rollback();
        transaction.Dispose();
        transaction = null;
    }

    [TestMethod]
    public void InsertTest()
    {
        int expected = 1;

        tblMovieGenre entity = new tblMovieGenre();
        entity.MovieId = 1;
        entity.GenreId = 1;

        dc.tblMovieGenres.Add(entity);

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void DeleteTest()
    {
        int expected = 1;
        tblMovieGenre entity = dc.tblMovieGenres.FirstOrDefault(p => p.Id == 2)!;
        dc.tblMovieGenres.Remove(entity);
        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }
}
