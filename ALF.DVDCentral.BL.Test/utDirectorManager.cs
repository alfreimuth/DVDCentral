using ALF.DVDCentral.BL.Models;

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utDirectorManager
    {
        [TestMethod]
        public void InsertTest()
        {
            Director entity = new Director
            {
                FirstName = "Test Director",
                LastName = "Test Director Last Name"
            };

            int results = DirectorManager.Insert(entity, true);
            Assert.IsTrue(results > 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Director entity = DirectorManager.LoadById(2);
            entity.FirstName = "Updated Director";
            int results = DirectorManager.Update(entity, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = DirectorManager.Delete(3, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, DirectorManager.Load().Count);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Director entity = DirectorManager.LoadById(1);
            Assert.AreEqual(1, entity.Id);
        }
    }
}
