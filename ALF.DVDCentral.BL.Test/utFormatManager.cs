using ALF.DVDCentral.BL.Models;

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utFormatManager
    {
        [TestMethod]
        public void InsertTest()
        {
            Format entity = new Format
            {
                Description = "Test Format"
            };

            int results = FormatManager.Insert(entity, true);
            Assert.IsTrue(results > 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Format entity = FormatManager.LoadById(2);
            entity.Description = "Updated Format";
            int results = FormatManager.Update(entity, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = FormatManager.Delete(3, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(3, FormatManager.Load().Count);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Format entity = FormatManager.LoadById(1);
            Assert.AreEqual(1, entity.Id);
        }
    }
}
