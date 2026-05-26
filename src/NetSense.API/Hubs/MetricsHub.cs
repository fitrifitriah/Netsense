using Microsoft.AspNetCore.SignalR;

namespace NetSense.API.Hubs;

public class MetricsHub : Hub
{
    public async Task JoinTargetGroup(string targetId) =>
        await Groups.AddToGroupAsync(Context.ConnectionId, $"target_{targetId}");

    public async Task LeaveTargetGroup(string targetId) =>
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"target_{targetId}");
}
