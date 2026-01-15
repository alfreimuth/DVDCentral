namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utCustomer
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
        int expected = 5;

        var entities = dc?.tblCustomers;

        Assert.AreEqual(expected, entities?.Count());
    }

    [TestMethod]
    public void LoadIdTest()
    {
        tblCustomer entity = dc?.tblCustomers.Where(p => p.Id == 2).FirstOrDefault()!;
        Assert.IsNotNull(entity);
    }

    [TestMethod]
    public void InsertTest()
    {
        int expected = 1;

        tblCustomer entity = new tblCustomer();
        entity.FirstName = "Test";
        entity.LastName = "Test";
        entity.UserId = 1;
        entity.Address = "Test";
        entity.City = "Test";
        entity.State = "TS";
        entity.Zip = "12345";
        entity.Phone = "123-456-7890";
        entity.Id = -1;

        dc.tblCustomers.Add(entity);

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void DeleteTest()
    {
        int expected = 1;
        tblCustomer entity = dc.tblCustomers.FirstOrDefault(p=>p.Id==2)!;
        dc.tblCustomers.Remove(entity);
        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void UpdateTest()
    {
        int expected = 1; 

        tblCustomer entity = dc.tblCustomers.FirstOrDefault(p => p.Id == 2)!;
        entity.FirstName = "Test";

        int actual = dc.SaveChanges();

        Assert.AreEqual(expected, actual);
    }
}
