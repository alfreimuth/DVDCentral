using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.BL;

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utMovieGenreManager
    {
        [TestMethod]
        public void InsertTest()
        {
            int results = MovieGenreManager.Insert(1, 2, true);
            Assert.IsTrue(results > 0);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = MovieGenreManager.Delete(1, 1, true);
            Assert.AreNotEqual(0, results);
        }
    }
}
