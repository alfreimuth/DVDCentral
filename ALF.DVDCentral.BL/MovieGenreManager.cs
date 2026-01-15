using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.PL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class MovieGenreManager
    {
        public static int Insert(int m_id, int g_id, bool rollback = false)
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

                    tblMovieGenre row = new tblMovieGenre();

                    row.Id = dc.tblMovieGenres.Any() ? dc.tblMovieGenres.Max(e => e.Id) + 1 : 1;

                    row.MovieId = m_id;
                    row.GenreId = g_id;

                    dc.tblMovieGenres.Add(row);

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

        public static int Delete(int m_id, int g_id, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null!;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblMovieGenre row = dc.tblMovieGenres.FirstOrDefault(e => e.MovieId == m_id && e.GenreId == g_id)!;

                    dc.tblMovieGenres.Remove(row);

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
    }
}
