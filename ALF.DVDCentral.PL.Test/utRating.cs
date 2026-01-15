namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utRating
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

        var entities = dc.tblRatings;

        Assert.AreEqual(expected, entities.Count());
    }

    [TestMethod]
    public void LoadIdTest()
    {
        tblRating entity = dc.tblRatings.Where(p => p.Id == 2).FirstOrDefault()!;
        Assert.IsNotNull(entity);
    }

    [TestMethod]
    public void InsertTest()
    {
        int expected = 1;

        tblRating entity = new tblRating();
        entity.Description = "Test";
        entity.Id = -1;

        dc.tblRatings.Add(entity);

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void DeleteTest()
    {
        int expected = 1;
        tblRating entity = dc.tblRatings.FirstOrDefault(p => p.Id == 2)!;
        dc.tblRatings.Remove(entity);
        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void UpdateTest()
    {
        int expected = 1;

        tblRating entity = dc.tblRatings.FirstOrDefault(p => p.Id == 2)!;
        entity.Description = "Test";

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }
}
