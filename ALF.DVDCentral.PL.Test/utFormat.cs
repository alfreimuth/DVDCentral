namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utFormat : utBase<tblFormat>
{
    [TestMethod]
    public void LoadFormatsTest()
    {
        LoadTest(4);
    }

    [TestMethod]
    public void LoadIdTest()
    {
        var item = base.LoadTest()!.FirstOrDefault();
        tblFormat entity = dc?.tblFormats.Where(p => p.Id == item!.Id).FirstOrDefault()!;
        Assert.AreEqual(item?.Id, entity.Id);
    }

    [TestMethod]
    public void InsertTest()
    {
        tblFormat entity = new tblFormat();
        entity.Description = "Test";

        Assert.AreEqual(1, InsertTest(entity));
    }

    [TestMethod]
    public void DeleteTest()
    {
        tblFormat entity = base.LoadTest().FirstOrDefault(e => e.Description == "Other")!;

        int result = DeleteTest(entity);
        Assert.AreNotEqual(0, result);
    }

    [TestMethod]
    public void UpdateTest()
    {
        tblFormat entity = base.LoadTest().FirstOrDefault(e => e.Description == "Other")!;

        entity.Description = "Test";

        int result = UpdateTest(entity);

        Assert.IsGreaterThan(0, result);
    }
}
