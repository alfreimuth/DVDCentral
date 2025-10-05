namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utFormat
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
}
