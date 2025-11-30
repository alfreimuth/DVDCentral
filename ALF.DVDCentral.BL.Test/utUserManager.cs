using ALF.DVDCentral.BL.Models;

namespace ALF.DVDCentral.BL.Test;

[TestClass]
public class utUserManager
{
    public void Seed()
    {
        UserManager.Seed();
    }

    [TestMethod]
    public void LoginFailureTest()
    {
        Seed();
        try
        {
            UserManager.Login(new User { UserId = "alfreimuth", Password = "TacoWednesday" });
            // BAD
            Assert.Fail("ID10T error: User exists");
        }
        catch (LoginFailureException)
        {
            // GOOD
            Assert.IsTrue(true);
        }
        catch (Exception ex)
        {
            // BAD
            Assert.Fail(ex.Message);
        }

    }

    [TestMethod]
    public void LoginSuccessTest()
    {
        Seed();
        Assert.IsTrue(UserManager.Login(new User { UserId = "alfreimuth", Password = "TacoTuesday" }));
        Assert.IsTrue(UserManager.Login(new User { UserId = "bfoote", Password = "Maple" }));
    }

    [TestMethod]
    public void InsertTest()
    {
        User entity = new User
        {
            FirstName = "Jacque",
            LastName = "Freimuth",
            UserId = "500211023",
            Password = ""
        };

        int results = UserManager.Insert(entity, true);
        Assert.IsTrue(results > 0);
    }

    [TestMethod]
    public void UpdateTest()
    {
        Seed();
        User entity = UserManager.LoadById(1);
        entity.FirstName = "Chris";
        int results = UserManager.Update(entity, true);
        Assert.AreNotEqual(results, 0);
    }

    [TestMethod]
    public void DeleteTest()
    {
        Seed();
        int results = UserManager.Delete(2, true);
        Assert.AreNotEqual(results, 0);
    }

    [TestMethod]
    public void LoadTest()
    {
        Seed();
        Assert.AreEqual(2, UserManager.Load().Count);
    }
}
