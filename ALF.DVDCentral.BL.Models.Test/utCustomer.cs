namespace ALF.DVDCentral.BL.Models.Test;

[TestClass]
public class utCustomer
{
    [TestMethod]
    public void TestMethod1()
    {
        Customer customer = new Customer();
        Assert.IsNotNull(customer);
    }
}
