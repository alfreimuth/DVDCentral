namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utGenre : utBase<tblGenre>
{
    [TestMethod]
    public void LoadGenresTest()
    {
        LoadTest(10);
    }

    [TestMethod]
    public void LoadIdTest()
    {
        var item = base.LoadTest()!.FirstOrDefault();
        tblGenre entity = dc?.tblGenres.Where(p => p.Id == item!.Id).FirstOrDefault()!;
        Assert.AreEqual(item?.Id, entity.Id);
    }

    [TestMethod]
    public void InsertTest()
    {
        tblGenre entity = new tblGenre();
        entity.Description = "Test";

        Assert.AreEqual(1, InsertTest(entity));
    }

    [TestMethod]
    public void DeleteTest()
    {
        tblGenre entity = base.LoadTest().FirstOrDefault(e => e.Description == "Other")!;

        int result = DeleteTest(entity);
        Assert.AreNotEqual(0, result);
    }

    [TestMethod]
    public void UpdateTest()
    {
        tblGenre entity = base.LoadTest().FirstOrDefault(e => e.Description == "Other")!;

        entity.Description = "Test";

        int result = UpdateTest(entity);

        Assert.IsGreaterThan(0, result);
    }
}
