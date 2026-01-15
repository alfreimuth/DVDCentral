namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utFormat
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
        transaction?.Rollback();
        transaction?.Dispose();
        transaction = null;
    }

    [TestMethod]
    public void LoadTest()
    {
        int expected = 3;

        var entities = dc.tblFormats;

        Assert.AreEqual(expected, entities.Count());
    }

    [TestMethod]
    public void LoadIdTest()
    {
        tblFormat entity = dc.tblFormats.Where(p => p.Id == 2).FirstOrDefault()!;
        Assert.IsNotNull(entity);
    }

    [TestMethod]
    public void InsertTest()
    {
        int expected = 1;

        tblFormat entity = new tblFormat();
        entity.Description = "Test";
        entity.Id = -1;

        dc.tblFormats.Add(entity);

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void DeleteTest()
    {
        int expected = 1;
        tblFormat entity = dc.tblFormats.FirstOrDefault(p => p.Id == 2)!;
        dc.tblFormats.Remove(entity);
        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void UpdateTest()
    {
        int expected = 1;

        tblFormat entity = dc.tblFormats.FirstOrDefault(p => p.Id == 2)!;
        entity.Description = "Test";

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }
}
