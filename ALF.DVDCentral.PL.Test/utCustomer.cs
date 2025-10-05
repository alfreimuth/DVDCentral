namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utCustomer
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

        var entities = dc.tblCustomers;

        Assert.AreEqual(expected, entities.Count());
    }

    [TestMethod]
    public void LoadIdTest()
    {
        tblCustomer entity = dc.tblCustomers.Where(p => p.Id == 2).FirstOrDefault()!;
        Assert.IsNotNull(entity);
    }
}
