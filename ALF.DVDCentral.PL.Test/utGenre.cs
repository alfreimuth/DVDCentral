namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utGenre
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
    public void LoadTest()
    {
        int expected = 5;

        var entities = dc.tblGenres;

        Assert.AreEqual(expected, entities.Count());
    }

    [TestMethod]
    public void LoadIdTest()
    {
        tblGenre entity = dc.tblGenres.Where(p => p.Id == 2).FirstOrDefault()!;
        Assert.IsNotNull(entity);
    }

    [TestMethod]
    public void InsertTest()
    {
        int expected = 1;

        tblGenre entity = new tblGenre();
        entity.Description = "Test";
        entity.Id = -1;

        dc.tblGenres.Add(entity);

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void DeleteTest()
    {
        int expected = 1;
        tblGenre entity = dc.tblGenres.FirstOrDefault(p => p.Id == 2)!;
        dc.tblGenres.Remove(entity);
        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void UpdateTest()
    {
        int expected = 1;

        tblGenre entity = dc.tblGenres.FirstOrDefault(p => p.Id == 2)!;
        entity.Description = "Test";

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }
}
