namespace BobaShop.Application.Common.Constants;

public static class HubEvents
{
    public const string OrderCreated = nameof(OrderCreated);
    public const string OrderStatusChanged = nameof(OrderStatusChanged);
    public const string NotificationReceived = nameof(NotificationReceived);
}

public static class HubGroups
{
    public const string Admins = "admins";
    public static string User(int id) => $"user-{id}";
}
