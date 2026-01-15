using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.BL;
using ALF.DVDCentral.PL;
using Microsoft.EntityFrameworkCore.Storage;

[assembly: DoNotParallelize]

namespace ALF.DVDCentral.BL.Test
{
    [TestClass]
    public class utCustomerManager
    {
        public required DVDCentralEntities dc;
        protected IDbContextTransaction? transaction;
        [TestMethod]
        public void InsertTest1()
        {
            int id = 0;
            int results = CustomerManager.Insert("Bobby", "Flay", 0, "123 Cook St", "Cooking", "FL", "78945", "7894561234", ref id, true);
            Assert.AreEqual(6, id);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void InsertTest2()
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
            Assert.IsGreaterThan(results, 0);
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
            Assert.HasCount(5, CustomerManager.Load());
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            Customer entity = CustomerManager.LoadById(1);
            Assert.AreEqual(1, entity.Id);
        }
    }
}
