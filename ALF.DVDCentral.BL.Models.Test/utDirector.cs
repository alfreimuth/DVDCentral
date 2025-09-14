namespace ALF.DVDCentral.BL.Models.Test;

[TestClass]
public class utDirector
{
    [TestMethod]
    public void TestMethod1()
    {
        Director director = new Director();
        Assert.IsNotNull(director);
    }
}
