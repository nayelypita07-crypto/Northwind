using Microsoft.AspNetCore.Identity.UI.Services;

namespace NorthwindWeb.Services;

public sealed class OrderNotificationService : IOrderNotificationService
{
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _config;
    private readonly ILogger<OrderNotificationService> _logger;

    public OrderNotificationService(
        IEmailSender emailSender,
        IConfiguration config,
        ILogger<OrderNotificationService> logger)
    {
        _emailSender = emailSender;
        _config      = config;
        _logger      = logger;
    }

    public async Task NotifyNewOrderAsync(
        short   orderId,
        string? customerId,
        string? customerName,
        DateOnly? orderDate,
        decimal?  freight,
        string? shipCity,
        string? shipCountry)
    {
        var destination = _config["Email:NotificationAddress"]
                          ?? _config["Email:Username"]
                          ?? throw new InvalidOperationException(
                              "No se configuró Email:NotificationAddress ni Email:Username.");

        string subject =
            $"[Northwind] Nuevo pedido #{orderId} — " +
            $"{customerName ?? customerId ?? "Cliente"} — " +
            $"{(orderDate.HasValue ? orderDate.Value.ToString("dd/MM/yyyy") : "sin fecha")}";

        string htmlBody = EmailTemplateService.BuildOrderCreatedEmail(
            orderId, customerId, customerName,
            orderDate, freight, shipCity, shipCountry);

        try
        {
            await _emailSender.SendEmailAsync(destination, subject, htmlBody);

            _logger.LogInformation(
                "Notificación de pedido #{OrderId} enviada a {Destination}.",
                orderId, destination);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "No se pudo enviar la notificación del pedido #{OrderId}. " +
                "El pedido fue guardado correctamente en la base de datos.",
                orderId);
        }
    }
}
