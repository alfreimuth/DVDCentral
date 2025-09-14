namespace ALF.DVDCentral.BL.Models.Test;

[TestClass]
public class utGenre
{
    [TestMethod]
    public void TestMethod1()
    {
        Genre genre = new Genre();
        Assert.IsNotNull(genre);
    }
}
