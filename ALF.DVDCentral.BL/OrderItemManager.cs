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
        public static int Insert(OrderItem entity, bool rollback = false)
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
                    IDbContextTransaction transaction = null;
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
                    IDbContextTransaction transaction = null;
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

        public static List<OrderItem> Load(int? id = null)
        {
            try
            {
                List<OrderItem> list = new List<OrderItem>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from e in dc.tblOrderItems
                     where (e.Id == id || id == null)
                     select new
                     {
                         e.Id,
                         e.OrderId,
                         e.Quantity,
                         e.MovieId,
                         e.Cost
                     }).ToList().ForEach(entity => list.Add(new OrderItem
                     {
                         Id = entity.Id,
                         OrderId = entity.OrderId,
                         Quantity = entity.Quantity,
                         MovieId = entity.MovieId,
                         Cost = entity.Cost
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
