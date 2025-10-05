namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utMovie
{
    protected DVDCentralEntities dc;
    protected IDbContextTransaction transaction;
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
    public void LoadTest()
    {
        int expected = 5;

        var entities = dc.tblMovies;

        Assert.AreEqual(expected, entities.Count());
    }

    [TestMethod]
    public void LoadIdTest()
    {
        tblMovie entity = dc.tblMovies.Where(p => p.Id == 2).FirstOrDefault()!;
        Assert.IsNotNull(entity);
    }
}
