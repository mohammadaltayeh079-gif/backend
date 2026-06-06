using Microsoft.AspNetCore.SignalR;

namespace EhkiHealth.PresentationLayer.Hubs
{
    public class VoiceCallHub : Hub
    {
        public async Task JoinVoiceSession(string sessionCode)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"voice-{sessionCode}");

            await Clients.OthersInGroup($"voice-{sessionCode}")
                .SendAsync("UserJoined", sessionCode);
        }

        public async Task LeaveVoiceSession(string sessionCode)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"voice-{sessionCode}");

            await Clients.OthersInGroup($"voice-{sessionCode}")
                .SendAsync("UserLeft", sessionCode);
        }

        public async Task SendOffer(string sessionCode, string offer)
        {
            await Clients.OthersInGroup($"voice-{sessionCode}")
                .SendAsync("ReceiveOffer", offer);
        }

        public async Task SendAnswer(string sessionCode, string answer)
        {
            await Clients.OthersInGroup($"voice-{sessionCode}")
                .SendAsync("ReceiveAnswer", answer);
        }

        public async Task SendIceCandidate(string sessionCode, string candidate)
        {
            await Clients.OthersInGroup($"voice-{sessionCode}")
                .SendAsync("ReceiveIceCandidate", candidate);
        }

        public async Task RequestToJoin(string sessionCode)
        {
            await Clients.OthersInGroup($"voice-{sessionCode}")
                .SendAsync("ReceiveJoinRequest", sessionCode);
        }

        public async Task AcceptJoinRequest(string sessionCode)
        {
            await Clients.OthersInGroup($"voice-{sessionCode}")
                .SendAsync("JoinRequestAccepted", sessionCode);
        }
    }
}