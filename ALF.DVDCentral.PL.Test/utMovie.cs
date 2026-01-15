namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utMovie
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

        var entities = dc.tblMovies;

        Assert.AreEqual(expected, entities.Count());
    }

    [TestMethod]
    public void LoadIdTest()
    {
        tblMovie entity = dc.tblMovies.Where(p => p.Id == 2).FirstOrDefault()!;
        Assert.IsNotNull(entity);
    }

    [TestMethod]
    public void InsertTest()
    {
        int expected = 1;

        tblMovie entity = new tblMovie();
        entity.Title = "Test";
        entity.Description = "Test";
        entity.FormatId = 1;
        entity.DirectorId = 1;
        entity.RatingId = 1;
        entity.Cost = 9.99;
        entity.InStkQty = 5;
        entity.ImagePath = "Test";
        entity.Id = -1;

        dc.tblMovies.Add(entity);

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void DeleteTest()
    {
        int expected = 1;
        tblMovie entity = dc.tblMovies.FirstOrDefault(p => p.Id == 2)!;
        dc.tblMovies.Remove(entity);
        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void UpdateTest()
    {
        int expected = 1;

        tblMovie entity = dc.tblMovies.FirstOrDefault(p => p.Id == 2)!;
        entity.Description = "Test";

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }
}
