namespace ALF.DVDCentral.BL.Models.Test;

[TestClass]
public class utMovie
{
    [TestMethod]
    public void TestMethod1()
    {
        Movie movie = new Movie();
        Assert.IsNotNull(movie);
    }
}
