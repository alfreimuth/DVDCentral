namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utOrder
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
        int expected = 3;

        var entities = dc.tblOrders;

        Assert.AreEqual(expected, entities.Count());
    }

    [TestMethod]
    public void LoadIdTest()
    {
        tblOrder entity = dc.tblOrders.Where(p => p.Id == 2).FirstOrDefault()!;
        Assert.IsNotNull(entity);
    }

    [TestMethod]
    public void InsertTest()
    {
        int expected = 1;

        tblOrder entity = new tblOrder();
        entity.CustomerId = 1;
        entity.OrderDate = DateTime.Now;
        entity.ShipDate = DateTime.Now.AddDays(5);
        entity.UserId = 1;

        dc.tblOrders.Add(entity);

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void DeleteTest()
    {
        int expected = 1;
        tblOrder entity = dc.tblOrders.FirstOrDefault(p => p.Id == 2)!;
        dc.tblOrders.Remove(entity);
        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void UpdateTest()
    {
        int expected = 1;

        tblOrder entity = dc.tblOrders.FirstOrDefault(p => p.Id == 2)!;
        entity.ShipDate = DateTime.Now;

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }
}
