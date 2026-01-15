using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.PL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class OrderItemManager
    {
        public static int Insert(int orderId,
                                 int quantity,
                                 int movieId,
                                 float cost,
                                 ref int id,
                                 bool rollback = false)
        {
            try
            {
                OrderItem orderItem = new OrderItem()
                {
                    OrderId = orderId,
                    Quantity = quantity,
                    MovieId = movieId,
                    Cost = cost
                };

                int results = Insert(orderItem, rollback);

                // IMPORTANT - BACKFILL THE REFERENCE ID
                id = orderItem.Id;

                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static int Insert(OrderItem entity, bool rollback = false)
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

                    tblOrderItem row = new tblOrderItem();

                    row.OrderId = entity.OrderId;
                    row.Quantity = entity.Quantity;
                    row.MovieId = entity.MovieId;
                    row.Cost = entity.Cost;

                    row.Id= dc.tblOrderItems.Any() ? dc.tblOrderItems.Max(e => e.Id) + 1 : 1;

                    // This part was important. Backfill the Id
                    entity.Id = row.Id;

                    dc.tblOrderItems.Add(row);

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

        public static int Update(OrderItem entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblOrderItem row = dc.tblOrderItems.FirstOrDefault(e => e.Id == entity.Id)!;

                    row.OrderId = entity.OrderId;
                    row.Quantity = entity.Quantity;
                    row.MovieId = entity.MovieId;
                    row.Cost = entity.Cost;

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

                    tblOrderItem row = dc.tblOrderItems.FirstOrDefault(e => e.Id == id)!;

                    dc.tblOrderItems.Remove(row);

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

        public static List<OrderItem> Load(int? id = null, int? OrderId = null)
        {
            try
            {
                List<OrderItem> list = new List<OrderItem>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from oi in dc.tblOrderItems 
                     where (oi.Id == id || id == null) && (oi.OrderId == OrderId || OrderId == null)
                     select new
                     {
                         oi.Id,
                         oi.OrderId,
                         oi.Quantity,
                         oi.MovieId,
                         oi.Cost
                     }).ToList().ForEach(entity => list.Add(new OrderItem
                     {
                         Id = entity.Id,
                         OrderId = entity.OrderId,
                         Quantity = entity.Quantity,
                         MovieId = entity.MovieId,
                         Cost = (float)entity.Cost
                     }));
                }
                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static OrderItem LoadById(int id)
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
