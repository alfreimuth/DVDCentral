namespace ALF.DVDCentral.BL.Models.Test;

[TestClass]
public class utRating
{
    [TestMethod]
    public void TestMethod1()
    {
        Rating rating = new Rating();
        Assert.IsNotNull(rating);
    }
}
