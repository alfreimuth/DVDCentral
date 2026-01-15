namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utDirector
{
    protected DVDCentralEntities? dc;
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

        var entities = dc.tblDirectors;

        Assert.AreEqual(expected, entities.Count());
    }

    [TestMethod]
    public void LoadIdTest()
    {
        tblDirector entity = dc.tblDirectors.Where(p => p.Id == 2).FirstOrDefault()!;
        Assert.IsNotNull(entity);
    }

    [TestMethod]
    public void InsertTest()
    {
        int expected = 1;

        tblDirector entity = new tblDirector();
        entity.FirstName = "Test";
        entity.LastName = "Test";
        entity.Id = -1;

        dc.tblDirectors.Add(entity);

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void DeleteTest()
    {
        int expected = 1;
        tblDirector entity = dc.tblDirectors.FirstOrDefault(p => p.Id == 2)!;
        dc.tblDirectors.Remove(entity);
        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void UpdateTest()
    {
        int expected = 1;

        tblDirector entity = dc.tblDirectors.FirstOrDefault(p => p.Id == 2)!;
        entity.FirstName = "Test";

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }
}
