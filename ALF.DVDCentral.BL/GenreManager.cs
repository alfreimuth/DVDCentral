using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.PL;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class GenreManager
    {
        //public static int Insert(Genre entity, bool rollback = false)
        //{
        //    try
        //    {
        //        int results = 0;

        //        using (DVDCentralEntities dc = new DVDCentralEntities())
        //        {
        //            IDbContextTransaction transaction = null;
        //            if (rollback)
        //            {
        //                transaction = dc.Database.BeginTransaction();
        //            }

        //            tblGenre row = new tblGenre();

        //            row.Description = entity.Description;
        //            row.Id = dc.tblGenres.Any() ? dc.tblGenres.Max(e => e.Id) + 1 : 1;
        //        }
        //    }
        //}
    }
}
