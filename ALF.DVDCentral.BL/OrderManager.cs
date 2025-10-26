using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class OrderManager
    {
        public static int Insert(Order entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback)
                    {
                        transaction = dc.Database.BeginTransaction();
                    }

                    tblOrder row = new tblOrder();

                    row.CustomerId = entity.CustomerId;
                    row.OrderDate = entity.OrderDate;
                    row.ShipDate = entity.ShipDate;
                    row.UserId = entity.UserId;

                    row.Id = dc.tblOrders.Any() ? dc.tblOrders.Max(e => e.Id) + 1 : 1;

                    // This part was important. Backfill the Id
                    entity.Id = row.Id;

                    dc.tblOrders.Add(row);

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

        public static int Update(Order entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblOrder row = dc.tblOrders.FirstOrDefault(e => e.Id == entity.Id)!;

                    row.CustomerId = entity.CustomerId;
                    row.OrderDate = entity.OrderDate;
                    row.ShipDate = entity.ShipDate;
                    row.UserId = entity.UserId;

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
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblOrder row = dc.tblOrders.FirstOrDefault(e => e.Id == id)!;

                    dc.tblOrders.Remove(row);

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

        public static List<Order> Load(int? id = null)
        {
            try
            {
                List<Order> list = new List<Order>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from e in dc.tblOrders
                     where (e.Id == id || id == null)
                     select new
                     {
                         e.Id,
                         e.CustomerId,
                         e.OrderDate,
                         e.ShipDate,
                         e.UserId
                     }).ToList().ForEach(entity => list.Add(new Order
                     {
                         Id = entity.Id,
                         CustomerId = entity.CustomerId,
                         OrderDate = entity.OrderDate,
                         ShipDate = entity.ShipDate,
                         UserId = entity.UserId
                     }));
                }
                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Order LoadById(int id)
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
