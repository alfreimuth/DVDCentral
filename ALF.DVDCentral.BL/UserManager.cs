using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ALF.DVDCentral.BL
{
    public static class UserManager
    {
        private static string GetHash(string password)
        {
            var hasher = SHA1.Create();
            var hashbytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
        }

        public static bool Login(User user)
        {
            try
            {
                if (!string.IsNullOrEmpty(user.UserId))
                {
                    if (!string.IsNullOrEmpty(user.Password))
                    {
                        // Have UserID and Password
                        using DVDCentralEntities dc = new();
                        tblUser? tblUser = dc.tblUsers.FirstOrDefault(u => u.UserId == user.UserId);
                        if (tblUser != null)
                        {
                            if (tblUser.Password == GetHash(user.Password))
                            {
                                // LOGIN SUCCESSFUL !!!
                                // Fill in the first and last name
                                user.FirstName = tblUser.FirstName;
                                user.LastName = tblUser.LastName;
                                user.UserId = tblUser.UserId;
                                //user.Password = tblUser.Password;
                                return true;
                            }
                            else
                            {
                                throw new LoginFailureException();
                            }
                        }
                        else
                        {
                            throw new LoginFailureException("UserId was not found.");
                        }
                    }
                    else
                    {
                        // Password is blank
                        throw new LoginFailureException("Password was not set.");
                    }
                }
                else
                {
                    // UserId is blank
                    throw new LoginFailureException("UserId was not set.");
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public static void Seed()
        {
            using (DVDCentralEntities dc = new())
            {
                if (!dc.tblUsers.Any())
                {
                    User user = new()
                    {
                        UserId = "alfreimuth",
                        FirstName = "Alex",
                        LastName = "Freimuth",
                        Password = "TacoTuesday"
                    };
                    Insert(user);

                    user = new()
                    {
                        UserId = "bfoote",
                        FirstName = "Brain",
                        LastName = "Foote",
                        Password = "Maple"
                    };
                    Insert(user);
                }
            }
        }

        public static int Insert(User entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    // Make a new row
                    tblUser row = new tblUser();

                    // Set the properties
                    row.FirstName = entity.FirstName;
                    row.LastName = entity.LastName;
                    row.Id = dc.tblUsers.Any() ? dc.tblUsers.Max(e => e.Id) + 1 : 1;
                    row.UserId = entity.UserId;
                    row.Password = GetHash(entity.Password);

                    // IMPORTANT!!! DO NOT FORGET TO BACKFILL THE ID
                    entity.Id = row.Id;

                    // Add the row
                    dc.tblUsers.Add(row);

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

        public static int Update(User entity, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    // Fetch the row to update
                    tblUser row = dc.tblUsers.FirstOrDefault(e => e.Id == entity.Id)!;

                    // Set the properties
                    row.FirstName = entity.FirstName;
                    row.LastName = entity.LastName;
                    row.UserId = entity.UserId;
                    row.Password = GetHash(entity.Password);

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

                    // Fetch the row to 
                    tblUser row = dc.tblUsers.FirstOrDefault(e => e.Id == id)!;

                    // Delete the row
                    dc.tblUsers.Remove(row);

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

        public static List<User> Load(int? id = null)
        {
            try
            {
                List<User> list = new List<User>();
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from e in dc.tblUsers
                     where (e.Id == id || id == null)
                     select new
                     {
                         e.Id,
                         e.FirstName,
                         e.LastName,
                         e.UserId,
                         e.Password
                     }).ToList().ForEach(entity => list.Add(new User
                     {
                         Id = entity.Id,
                         FirstName = entity.FirstName,
                         LastName = entity.LastName,
                         UserId = entity.UserId,
                         Password = entity.Password
                     }));
                }
                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static User LoadById(int id)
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

    [Serializable]
    public class LoginFailureException : Exception
    {
        public LoginFailureException() : base("Cannot Log in With These Credentials. No soup for you. >:)")
        {
        }

        public LoginFailureException(string? message) : base(message)
        {
        }

        public LoginFailureException(string? message, Exception? innerException) : base(message, innerException)
        {
        }

        protected LoginFailureException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
