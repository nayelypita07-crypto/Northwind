namespace NorthwindWeb.Services;

public interface IOrderNotificationService
{
    Task NotifyNewOrderAsync(
        short orderId,
        string? customerId,
        string? customerName,
        DateOnly? orderDate,
        decimal? freight,
        string? shipCity,
        string? shipCountry);
}
