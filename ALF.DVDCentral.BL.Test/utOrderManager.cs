using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.BL;
using System.Diagnostics;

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
                UserId = 1,
                OrderItems = new List<OrderItem>()
                {
                    new OrderItem
                    {
                        MovieId = 1,
                        Cost = (float)10.00,
                        Quantity = 3
                    }
                }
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
            Assert.IsTrue(entity.OrderItems.Count > 0);
        }

        [TestMethod]
        public void InsertOrderOrderItemsTest()
        {
            Order order = new Order
            {
                CustomerId = 1,
                OrderDate = DateTime.Now,
                ShipDate = DateTime.Now.AddDays(7),
                UserId = 1,
                OrderItems = new List<OrderItem>()
                {
                    new OrderItem
                    {
                        //Id = 6,
                        MovieId = 1,
                        Cost = (float)10.00,
                        Quantity = 3
                    },
                    new OrderItem
                    {
                        //Id = 7,
                        MovieId = 2,
                        Cost = (float)15.00,
                        Quantity = 2
                    }
                }
            };
            int results = OrderManager.Insert(order, true);
            Assert.AreEqual(order.OrderItems[1].OrderId, order.Id);
            Assert.AreEqual(3, results);
        }

        [TestMethod]
        public void LoadOrderByCustomerId()
        {
            List<Order> orders = OrderManager.Load();
            int customerId = orders.FirstOrDefault()!.CustomerId;

            Assert.AreEqual(1, OrderManager.Load(null, 1).FirstOrDefault()!.CustomerId, customerId);
        }
    }
}
