using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.BL;

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utOrderItemManager
    {
        [TestMethod]
        public void InsertTest()
        {
            OrderItem entity = new OrderItem
            {
                OrderId = 1,
                Quantity = 2,
                MovieId = 1,
                Cost = (float)12.99
            };

            int results = OrderItemManager.Insert(entity, true);
            Assert.IsTrue(results > 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            OrderItem entity = OrderItemManager.LoadById(2);
            entity.Cost = 3;
            int results = OrderItemManager.Update(entity, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = OrderItemManager.Delete(3, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, OrderItemManager.Load().Count);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            OrderItem entity = OrderItemManager.LoadById(1);
            Assert.AreEqual(1, entity.Id);
        }

        [TestMethod]
        public void LoadByOrderId()
        {
            List<OrderItem> items = OrderItemManager.Load(null,1);
            Assert.AreEqual(2, items.Count);
        }
    }
}
