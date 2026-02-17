[assembly: DoNotParallelize]
namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utCustomer : utBase<tblCustomer>
{

    [TestMethod]
    public void LoadCustomersTest()
    {
        LoadTest(4);
    }

    [TestMethod]
    public void LoadIdTest()
    {
        var item = base.LoadTest()!.FirstOrDefault();
        tblCustomer entity = dc?.tblCustomers.Where(p => p.Id == item!.Id).FirstOrDefault()!;
        Assert.AreEqual(item?.Id, entity.Id);
    }

    [TestMethod]
    public void InsertTest()
    {

        tblCustomer entity = new tblCustomer();
        entity.FirstName = "Test";
        entity.LastName = "Test";
        entity.UserId = base.LoadTest().FirstOrDefault()!.UserId;
        entity.Address = "Test";
        entity.City = "Test";
        entity.State = "TS";
        entity.Zip = "12345";
        entity.Phone = "123-456-7890";

        Assert.AreEqual(1, InsertTest(entity));
    }

    [TestMethod]
    public void DeleteTest()
    {
        var entity = base.LoadTest().FirstOrDefault(e => e.FirstName == "Other")!;

        int result = DeleteTest(entity);
        Assert.AreNotEqual(0, result);
    }

    [TestMethod]
    public void UpdateTest()
    {
        tblCustomer entity = base.LoadTest().FirstOrDefault(e => e.FirstName == "Other")!;

        entity.FirstName = "Test";

        int result = UpdateTest(entity);

        Assert.IsGreaterThan(0, result);
    }
}
