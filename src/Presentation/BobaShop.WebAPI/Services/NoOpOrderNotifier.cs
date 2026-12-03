using BobaShop.Application.DTOs.Orders;
using BobaShop.Application.Interfaces;

namespace BobaShop.WebAPI.Services;

public sealed class NoOpOrderNotifier : IOrderNotifier
{
    public Task NotifyOrderCreatedAsync(OrderDto order, CancellationToken ct) => Task.CompletedTask;
    public Task NotifyOrderStatusChangedAsync(OrderStatusChangedDto change, CancellationToken ct) => Task.CompletedTask;
}
