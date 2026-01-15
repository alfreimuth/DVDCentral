using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.PL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public class CreateFailureException : Exception
    {
        public CreateFailureException() : base("Please enter 2 letters for the state.")
        {
        }

        public CreateFailureException(string message) : base(message)
        {
        }
    }

    public static class CustomerManager
    {

        public static int Insert(string firstName,
                                 string lastName,
                                 int userId,
                                 string address,
                                 string city,
                                 string state,
                                 string Zip,
                                 string phone,
                                 ref int id,
                                 bool rollback = false)
        {
            try
            {
                if (state.Length == 2)
                {
                    Customer customer = new Customer()
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        UserId = userId,
                        Address = address,
                        City = city,
                        State = state,
                        Zip = Zip,
                        Phone = phone
                    };

                    int results = Insert(customer, rollback);

                    // IMPORTANT - BACKFILL THE REFERENCE ID
                    id = customer.Id;

                    return results;
                }
                else
                {
                    throw new CreateFailureException();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static int Insert(Customer entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback)
                    {
                        transaction = dc.Database.BeginTransaction();
                    }

                    tblCustomer row = new tblCustomer();

                    row.FirstName = entity.FirstName;
                    row.LastName = entity.LastName;
                    row.UserId = entity.UserId;
                    row.Address = entity.Address;
                    row.City = entity.City;
                    row.State = entity.State;
                    row.Zip = entity.Zip;
                    row.Phone = entity.Phone;

                    row.Id = dc.tblCustomers.Any() ? dc.tblCustomers.Max(e => e.Id) + 1 : 1;

                    // This part was important. Backfill the Id
                    entity.Id = row.Id;

                    dc.tblCustomers.Add(row);

                    results = dc.SaveChanges();
                    if (rollback) transaction.Rollback();
                }
                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int Update(Customer entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblCustomer row = dc.tblCustomers.FirstOrDefault(e => e.Id == entity.Id)!;

                    row.FirstName = entity.FirstName;
                    row.LastName = entity.LastName;
                    row.UserId = entity.UserId;
                    row.Address = entity.Address;
                    row.City = entity.City;
                    row.State = entity.State;
                    row.Zip = entity.Zip;
                    row.Phone = entity.Phone;

                    results = dc.SaveChanges();
                    if (rollback) transaction.Rollback();
                }
                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int Delete(int id, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblCustomer row = dc.tblCustomers.FirstOrDefault(e => e.Id == id)!;

                    dc.tblCustomers.Remove(row);

                    results = dc.SaveChanges();
                    if (rollback) transaction.Rollback();
                }
                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Customer> Load(int? id = null)
        {
            try
            {
                List<Customer> list = new List<Customer>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from e in dc.tblCustomers
                     where (e.Id == id || id == null)
                     select new
                     {
                         e.Id,
                         e.FirstName,
                         e.LastName,
                         e.UserId,
                         e.Address,
                         e.City,
                         e.State,
                         e.Zip,
                         e.Phone
                     }).ToList().ForEach(entity => list.Add(new Customer
                     {
                         Id = entity.Id,
                         FirstName = entity.FirstName,
                         LastName = entity.LastName,
                         UserId = entity.UserId,
                         Address = entity.Address,
                         City = entity.City,
                         State = entity.State,
                         Zip = entity.Zip,
                         Phone = entity.Phone
                     }));
                }
                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Customer LoadById(int id)
        {
            try
            {
                return Load(id).FirstOrDefault()!;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
