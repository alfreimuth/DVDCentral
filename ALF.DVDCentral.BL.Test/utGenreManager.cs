using ALF.DVDCentral.BL.Models;

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utGenreManager
    {
        [TestMethod]
        public void InsertTest()
        {
            Genre entity = new Genre
            {
                Description = "Test Genre"
            };

            int results = GenreManager.Insert(entity, true);
            Assert.IsTrue(results > 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Genre entity = GenreManager.LoadById(2);
            entity.Description = "Updated Genre";
            int results = GenreManager.Update(entity, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = GenreManager.Delete(3, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, GenreManager.Load().Count);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Genre entity = GenreManager.LoadById(1);
            Assert.AreEqual(1, entity.Id);
        }
    }
}
