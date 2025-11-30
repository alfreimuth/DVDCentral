using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.UI.Extensions;

namespace ALF.DVDCentral.UI.Models
{
    public static class Authenticate
    {
        public static bool IsAuthenticated(HttpContext context)
        {
            if (context.Session.GetObject<User>("user") != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
