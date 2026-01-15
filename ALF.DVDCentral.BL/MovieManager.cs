using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class MovieManager
    {
        public static int Insert(Movie entity, bool rollback = false)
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

                    tblMovie row = new tblMovie();

                    row.Description = entity.Description;
                    row.Id = dc.tblMovies.Any() ? dc.tblMovies.Max(e => e.Id) + 1 : 1;
                    row.Title = entity.Title;
                    row.FormatId = entity.FormatId;
                    row.DirectorId = entity.DirectorId;
                    row.RatingId = entity.RatingId;
                    row.Cost = entity.Cost;
                    row.InStkQty = entity.InStkQty;
                    row.ImagePath = entity.ImagePath;

                    // This part was important. Backfill the Id
                    entity.Id = row.Id;

                    dc.tblMovies.Add(row);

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

        public static int Update(Movie entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblMovie row = dc.tblMovies.FirstOrDefault(e => e.Id == entity.Id)!;

                    row.Description = entity.Description;
                    row.Title = entity.Title;
                    row.FormatId = entity.FormatId;
                    row.DirectorId = entity.DirectorId;
                    row.RatingId = entity.RatingId;
                    row.Cost = entity.Cost;
                    row.InStkQty = entity.InStkQty;
                    row.ImagePath = entity.ImagePath;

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

                    tblMovie row = dc.tblMovies.FirstOrDefault(e => e.Id == id)!;

                    dc.tblMovies.Remove(row);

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

        public static List<Movie> Load(int? id = null, int? genreId = null)
        {
            try
            {
                List<Movie> list = new List<Movie>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from m in dc.tblMovies 
                     join mg in dc.tblMovieGenres on m.Id equals mg.MovieId
                     join g in dc.tblGenres on mg.GenreId equals g.Id
                     where (m.Id == id || id == null) && (mg.GenreId == genreId || genreId == null)
                     select new
                     {
                         m.Id,
                         m.Description,
                         m.Title,
                         m.FormatId,
                         m.DirectorId,
                         m.RatingId,
                         m.Cost,
                         m.InStkQty,
                         m.ImagePath
                     }).Distinct().ToList().ForEach(entity => list.Add(new Movie
                     {
                         Id = entity.Id,
                         Description = entity.Description,
                         Title = entity.Title,
                         FormatId = entity.FormatId,
                         DirectorId = entity.DirectorId,
                         RatingId = entity.RatingId,
                         Cost = (float)entity.Cost,
                         InStkQty = entity.InStkQty,
                         ImagePath = entity.ImagePath
                     }));
                }
                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static Movie LoadById(int id)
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
