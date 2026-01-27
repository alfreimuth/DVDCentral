namespace ALF.DVDCentral.PL.Test;

[TestClass]
public class utDirector : utBase<tblDirector>
{

    [TestMethod]
    public void LoadDirectorsTest()
    {
        LoadTest(6);
    }

    [TestMethod]
    public void LoadIdTest()
    {
        var item = base.LoadTest()!.FirstOrDefault();
        tblDirector entity = dc?.tblDirectors.Where(p => p.Id == item!.Id).FirstOrDefault()!;
        Assert.AreEqual(item?.Id, entity.Id);
    }

    [TestMethod]
    public void InsertTest()
    {

        tblDirector entity = new tblDirector();
        entity.FirstName = "Test";
        entity.LastName = "Test";

        Assert.AreEqual(1, InsertTest(entity));
    }

    [TestMethod]
    public void DeleteTest()
    {
        tblDirector entity = base.LoadTest().FirstOrDefault(e => e.FirstName == "Other")!;

        int result = DeleteTest(entity);
        Assert.AreNotEqual(0, result);
    }

    [TestMethod]
    public void UpdateTest()
    {
        tblDirector entity = base.LoadTest().FirstOrDefault(e => e.FirstName == "Other")!;

        entity.FirstName = "Test";

        int result = UpdateTest(entity);

        Assert.IsGreaterThan(0, result);
    }
}
