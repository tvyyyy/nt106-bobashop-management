using BobaShop.Application.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BobaShop.WebAPI.Hubs;

[Authorize]
public abstract class UserGroupHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        if (!int.TryParse(Context.User?.FindFirst("sub")?.Value, out var id) || id < 1)
        {
            Context.Abort();
            return;
        }
        await Groups.AddToGroupAsync(Context.ConnectionId, HubGroups.User(id), Context.ConnectionAborted);
        if (Context.User!.IsInRole("Admin"))
            await Groups.AddToGroupAsync(Context.ConnectionId, HubGroups.Admins, Context.ConnectionAborted);
        await base.OnConnectedAsync();
    }
}

public sealed class OrderHub : UserGroupHub;
public sealed class NotificationHub : UserGroupHub;
