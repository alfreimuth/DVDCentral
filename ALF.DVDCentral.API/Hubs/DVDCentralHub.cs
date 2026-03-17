using Microsoft.AspNetCore.SignalR;

namespace ALF.DVDCentral.API.Hubs
{
    public class DVDCentralHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            // BL Calls

            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
