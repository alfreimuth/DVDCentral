using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class DirectorManager
    {
        public static int Insert(Director entity, bool rollback = false)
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

                    tblDirector row = new tblDirector();

                    row.FirstName = entity.FirstName;
                    row.LastName = entity.LastName;
                    row.Id = dc.tblDirectors.Any() ? dc.tblDirectors.Max(e => e.Id) + 1 : 1;

                    // This part was important. Backfill the Id
                    entity.Id = row.Id;

                    dc.tblDirectors.Add(row);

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

        public static int Update(Director entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblDirector row = dc.tblDirectors.FirstOrDefault(e => e.Id == entity.Id)!;

                    row.FirstName = entity.FirstName;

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

                    tblDirector row = dc.tblDirectors.FirstOrDefault(e => e.Id == id)!;

                    dc.tblDirectors.Remove(row);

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

        public static List<Director> Load(int? id = null)
        {
            try
            {
                List<Director> list = new List<Director>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from e in dc.tblDirectors
                     where (e.Id == id || id == null)
                     select new
                     {
                         e.Id,
                         e.FirstName,
                         e.LastName
                     }).ToList().ForEach(entity => list.Add(new Director
                     {
                         Id = entity.Id,
                         FirstName = entity.FirstName,
                         LastName = entity.LastName
                     }));
                }
                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Director LoadById(int id)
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
