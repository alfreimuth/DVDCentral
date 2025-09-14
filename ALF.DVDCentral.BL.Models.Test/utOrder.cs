namespace ALF.DVDCentral.BL.Models.Test;

[TestClass]
public class utOrder
{
    [TestMethod]
    public void TestMethod1()
    {
        Order order = new Order();
        Assert.IsNotNull(order);
    }
}
