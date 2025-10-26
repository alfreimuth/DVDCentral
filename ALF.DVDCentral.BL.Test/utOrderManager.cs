using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.BL;

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utOrderManager
    {
        [TestMethod]
        public void InsertTest()
        {
            Order entity = new Order
            {
                CustomerId = 1,
                OrderDate = DateTime.Now,
                ShipDate = DateTime.Now.AddDays(5),
                UserId = 1
            };

            int results = OrderManager.Insert(entity, true);
            Assert.IsTrue(results > 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Order entity = OrderManager.LoadById(2);
            entity.ShipDate = DateTime.Now;
            int results = OrderManager.Update(entity, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = OrderManager.Delete(3, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(3, OrderManager.Load().Count);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Order entity = OrderManager.LoadById(1);
            Assert.AreEqual(1, entity.Id);
        }
    }
}
