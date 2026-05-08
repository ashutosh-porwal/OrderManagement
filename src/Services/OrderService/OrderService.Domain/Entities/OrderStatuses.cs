namespace OrderService.Domain.Entities;

public static class OrderStatuses
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";

    private static readonly HashSet<string> _all = [Pending, Confirmed, Shipped, Delivered, Cancelled];

    public static bool IsValid(string status) => _all.Contains(status);
}
