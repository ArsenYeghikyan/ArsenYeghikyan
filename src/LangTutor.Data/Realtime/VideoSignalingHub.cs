using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace LangTutor.Data.Realtime
{
    public class VideoSignalingHub : Hub
    {
        public async Task SendSignal(string user, string signal)
        {
            await Clients.Others.SendAsync("ReceiveSignal", user, signal);
        }
    }
}
