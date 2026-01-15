using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class RatingManager
    {
        public static int Insert(Rating entity, bool rollback = false)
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

                    tblRating row = new tblRating();

                    row.Description = entity.Description;
                    row.Id = dc.tblRatings.Any() ? dc.tblRatings.Max(e => e.Id) + 1 : 1;

                    // This part was important. Backfill the Id
                    entity.Id = row.Id;

                    dc.tblRatings.Add(row);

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

        public static int Update(Rating entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblRating row = dc.tblRatings.FirstOrDefault(e => e.Id == entity.Id)!;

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

                    tblRating row = dc.tblRatings.FirstOrDefault(e => e.Id == id)!;

                    dc.tblRatings.Remove(row);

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

        public static List<Rating> Load(int? id = null)
        {
            try
            {
                List<Rating> list = new List<Rating>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from e in dc.tblRatings
                     where (e.Id == id || id == null)
                     select new
                     {
                         e.Id,
                         e.Description
                     }).ToList().ForEach(entity => list.Add(new Rating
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

        public static Rating LoadById(int id)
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
