using ALF.DVDCentral.BL.Models;

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utMovieManager
    {
        [TestMethod]
        public void InsertTest()
        {
            Movie entity = new Movie
            {
                Description = "Test Movie",
                Title = "Test Movie Title",
                DirectorId = 1,
                RatingId = 1,
                FormatId = 1,
                Cost = (float)19.99,
                InStkQty = 10,
                ImagePath = "testmovie.jpg"
            };

            int results = MovieManager.Insert(entity, true);
            Assert.IsTrue(results > 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Movie entity = MovieManager.LoadById(2);
            entity.Description = "Updated Movie";
            int results = MovieManager.Update(entity, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = MovieManager.Delete(3, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, MovieManager.Load().Count);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Movie entity = MovieManager.LoadById(1);
            Assert.AreEqual(1, entity.Id);
        }

        [TestMethod]
        public void LoadMovieByGenreTest()
        {
            Assert.AreEqual(2, MovieManager.Load(null, 1).Count);
        }
    }
}
