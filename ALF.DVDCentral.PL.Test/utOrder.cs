namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utOrder : utBase<tblOrder>
{
    [TestMethod]
    public void LoadOrdersTest()
    {
        LoadTest(3);
    }

    [TestMethod]
    public void LoadIdTest()
    {
        var item = base.LoadTest()!.FirstOrDefault();
        tblOrder entity = dc?.tblOrders.Where(p => p.Id == item!.Id).FirstOrDefault()!;
        Assert.AreEqual(item?.Id, entity.Id);
    }

    [TestMethod]
    public void InsertTest()
    {
        tblOrder entity = new tblOrder();
        entity.CustomerId = base.LoadTest().FirstOrDefault()!.CustomerId;
        entity.OrderDate = DateTime.Now;
        entity.ShipDate = DateTime.Now.AddDays(5);
        entity.UserId = base.LoadTest().FirstOrDefault()!.UserId;

        Assert.AreEqual(1, InsertTest(entity));
    }

    [TestMethod]
    public void DeleteTest()
    {
        tblOrder entity = base.LoadTest().FirstOrDefault(e => e.OrderDate.Year == 2017)!;

        dc.tblOrders.Remove(entity);
        int result = DeleteTest(entity);
        Assert.AreNotEqual(0, result);
    }

    [TestMethod]
    public void UpdateTest()
    {
        tblOrder entity = base.LoadTest().FirstOrDefault(e => e.ShipDate == base.LoadTest().FirstOrDefault()!.ShipDate)!;

        entity.ShipDate = DateTime.Now;

        int result = UpdateTest(entity);

        Assert.IsGreaterThan(0, result);
    }
}
