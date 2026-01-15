using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class FormatManager
    {
        public static int Insert(Format entity, bool rollback = false)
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

                    tblFormat row = new tblFormat();

                    row.Description = entity.Description;
                    row.Id = dc.tblFormats.Any() ? dc.tblFormats.Max(e => e.Id) + 1 : 1;

                    // This part was important. Backfill the Id
                    entity.Id = row.Id;

                    dc.tblFormats.Add(row);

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

        public static int Update(Format entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblFormat row = dc.tblFormats.FirstOrDefault(e => e.Id == entity.Id)!;

                    row.Description = entity.Description;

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

                    tblFormat row = dc.tblFormats.FirstOrDefault(e => e.Id == id)!;

                    dc.tblFormats.Remove(row);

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

        public static List<Format> Load(int? id = null)
        {
            try
            {
                List<Format> list = new List<Format>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from e in dc.tblFormats
                     where (e.Id == id || id == null)
                     select new
                     {
                         e.Id,
                         e.Description
                     }).ToList().ForEach(entity => list.Add(new Format
                     {
                         Id = entity.Id,
                         Description = entity.Description
                     }));
                }
                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Format LoadById(int id)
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
