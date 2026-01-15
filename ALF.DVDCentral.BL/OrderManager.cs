using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class OrderManager
    {
        public static int Insert(int customerId,
                                 DateTime orderDate,
                                 DateTime shipDate,
                                 int userId,
                                 ref int id,
                                 bool rollback = false)
        {
            try
            {
                Order order = new Order()
                {
                    CustomerId = customerId,
                    OrderDate = orderDate,
                    ShipDate = shipDate,
                    UserId = userId
                };

                int results = Insert(order, rollback);

                // IMPORTANT - BACKFILL THE REFERENCE ID
                id = order.Id;

                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static int Insert(Order entity, bool rollback = false)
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

                    tblOrder row = new tblOrder();

                    row.CustomerId = entity.CustomerId;
                    row.OrderDate = entity.OrderDate;
                    row.ShipDate = entity.ShipDate;
                    row.UserId = entity.UserId;

                    row.Id = dc.tblOrders.Any() ? dc.tblOrders.Max(e => e.Id) + 1 : 1;

                    foreach(OrderItem orderItem in entity.OrderItems)
                    {
                        orderItem.OrderId = row.Id;
                        results += OrderItemManager.Insert(orderItem, rollback);
                    }

                    // This part was important. Backfill the Id
                    entity.Id = row.Id;

                    dc.tblOrders.Add(row);

                    results += dc.SaveChanges();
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
                    IDbContextTransaction transaction = null!;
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
                    IDbContextTransaction transaction = null!;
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

        public static List<Order> Load(int? id = null, int? CustomerId = null)
        {
            try
            {
                List<Order> list = new List<Order>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from o in dc.tblOrders
                     //from oi in dc.tblOrderItems where o.Id == oi.OrderId
                     where (o.Id == id || id == null) && (o.CustomerId == CustomerId || CustomerId == null)
                     select new
                     {
                         o.Id,
                         o.CustomerId,
                         o.OrderDate,
                         o.ShipDate,
                         o.UserId
                     }).ToList().ForEach(entity => list.Add(new Order
                     {
                         Id = entity.Id,
                         CustomerId = entity.CustomerId,
                         OrderDate = entity.OrderDate,
                         ShipDate = entity.ShipDate,
                         UserId = entity.UserId,
                         OrderItems = OrderItemManager.Load(null,entity.Id)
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
