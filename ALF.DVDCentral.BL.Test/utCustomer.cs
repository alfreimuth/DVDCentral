using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.BL;

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utCustomerManager
    {
        [TestMethod]
        public void InsertTest()
        {
            Customer entity = new Customer
            {
                FirstName = "John",
                LastName = "Doe",
                UserId = 1,
                Address = "123 Main St",
                City = "Anytown",
                State = "CA",
                Zip = "90210",
                Phone = "555-1234"
            };

            int results = CustomerManager.Insert(entity, true);
            Assert.IsTrue(results > 0);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Customer entity = CustomerManager.LoadById(1);
            entity.FirstName = "Jane";
            int results = CustomerManager.Update(entity, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = CustomerManager.Delete(3, true);
            Assert.AreNotEqual(0, results);
        }

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(5, CustomerManager.Load().Count);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Customer entity = CustomerManager.LoadById(1);
            Assert.AreEqual(1, entity.Id);
        }
    }
}
