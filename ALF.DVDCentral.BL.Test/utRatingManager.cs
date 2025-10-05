using ALF.DVDCentral.BL.Models;

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utRatingManager
    {
        [TestMethod]
        public void InsertTest()
        {
            Rating entity = new Rating
            {
                Description = "Test Rating"
            };

            int results = RatingManager.Insert(entity, true);
            Assert.IsTrue(results > 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Rating entity = RatingManager.LoadById(2);
            entity.Description = "Updated Rating";
            int results = RatingManager.Update(entity, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = RatingManager.Delete(3, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, RatingManager.Load().Count);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Rating entity = RatingManager.LoadById(1);
            Assert.AreEqual(1, entity.Id);
        }
    }
}
