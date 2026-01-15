namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utOrderItem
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

        var entities = dc.tblOrderItems;

        Assert.AreEqual(expected, entities.Count());
    }

    [TestMethod]
    public void InsertTest()
    {
        int expected = 1;

        tblOrderItem entity = new tblOrderItem();
        entity.OrderId = 1;
        entity.Quantity = 1;
        entity.MovieId = 1;
        entity.Cost = 9.99;

        dc.tblOrderItems.Add(entity);

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void DeleteTest()
    {
        int expected = 1;
        tblOrderItem entity = dc.tblOrderItems.FirstOrDefault(p => p.Id == 2)!;
        dc.tblOrderItems.Remove(entity);
        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void UpdateTest()
    {
        int expected = 1;

        tblOrderItem entity = dc.tblOrderItems.FirstOrDefault(p => p.Id == 2)!;
        entity.Cost = 10;

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }
}
