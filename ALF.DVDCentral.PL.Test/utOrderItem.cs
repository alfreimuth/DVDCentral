namespace ALF.DVDCentral.PL.Test
{
    [TestClass]
    public class utOrderItem : utBase<tblOrderItem>
    {

        [TestMethod]
        public void LoadOrderItemsTest()
        {
            LoadTest(3);
        }

        [TestMethod]
        public void InsertTest()
        {
            // Make an entity
            tblOrderItem entity = new tblOrderItem();
            entity.OrderId = base.LoadTest().FirstOrDefault()!.OrderId;
            entity.Quantity = 1;
            entity.Cost = 1;
            entity.MovieId = base.LoadTest().FirstOrDefault()!.MovieId;

            int result = InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblOrderItem - use the first one
            tblOrderItem entity = base.LoadTest().FirstOrDefault()!;

            // Change a property value
            entity.MovieId = base.LoadTest().LastOrDefault().MovieId;

            int result = UpdateTest(entity);

            Assert.IsGreaterThan(0, result);
        }

        [TestMethod]
        public void DeleteTest()
        {
            // Select * from tblOrderItem where id = 3
            tblOrderItem entity = base.LoadTest().FirstOrDefault()!;

            int result = DeleteTest(entity);
            Assert.AreNotEqual(0, result);
        }

    }
}