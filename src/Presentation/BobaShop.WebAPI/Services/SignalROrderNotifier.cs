using BobaShop.Application.Common.Constants;
using BobaShop.Application.DTOs.Orders;
using BobaShop.Application.Interfaces;
using BobaShop.WebAPI.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace BobaShop.WebAPI.Services;

public sealed class SignalROrderNotifier(IHubContext<OrderHub> hub, ILogger<SignalROrderNotifier> logger) : IOrderNotifier
{
    public Task NotifyOrderCreatedAsync(OrderDto order, CancellationToken ct) =>
        SendAsync(hub.Clients.Group(HubGroups.Admins), HubEvents.OrderCreated, order, order.OrderID);

    public Task NotifyOrderStatusChangedAsync(OrderStatusChangedDto change, CancellationToken ct) =>
        SendAsync(hub.Clients.Groups(HubGroups.User(change.UserID), HubGroups.Admins), HubEvents.OrderStatusChanged, change, change.OrderID);

    private async Task SendAsync(IClientProxy clients, string eventName, object payload, int orderId)
    {
        try { await clients.SendAsync(eventName, payload); }
        catch (Exception ex) { logger.LogWarning(ex, "Could not send {Event} for order {OrderId}", eventName, orderId); }
    }
}
