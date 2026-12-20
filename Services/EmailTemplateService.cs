using System.Text.Encodings.Web;

namespace NorthwindWeb.Services;

public static class EmailTemplateService
{
    private const string ColorPrimario   = "#10553D";
    private const string ColorSecundario = "#17734F";
    private const string ColorFondo      = "#f3f6f4";

    public static string BuildOrderCreatedEmail(
        short     orderId,
        string?   customerId,
        string?   customerName,
        DateOnly? orderDate,
        decimal?  freight,
        string?   shipCity,
        string?   shipCountry)
    {
        var enc = HtmlEncoder.Default;

        string safeOrderId      = enc.Encode(orderId.ToString());
        string safeCustomerId   = enc.Encode(customerId   ?? "N/A");
        string safeCustomerName = enc.Encode(customerName ?? "Cliente desconocido");
        string safeOrderDate    = enc.Encode(
            orderDate.HasValue ? orderDate.Value.ToString("dd/MM/yyyy") : "Sin fecha");
        string safeFreight      = enc.Encode(
            freight.HasValue ? $"${freight.Value:N2}" : "$0.00");
        string safeShipCity    = enc.Encode(shipCity    ?? "No especificada");
        string safeShipCountry = enc.Encode(shipCountry ?? "No especificado");

        string generatedAt = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        return $"""
<!DOCTYPE html>
<html lang="es">
<head>
  <meta charset="UTF-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <title>Nuevo Pedido Northwind #{safeOrderId}</title>
</head>
<body style="margin:0;padding:0;background-color:{ColorFondo};
             font-family:Arial,Helvetica,sans-serif;color:#333;">

  <table role="presentation" width="100%" cellspacing="0" cellpadding="0"
         border="0" style="background:{ColorFondo};padding:30px 10px;">
    <tr>
      <td align="center">

        <table role="presentation" width="600" cellspacing="0" cellpadding="0"
               border="0" style="max-width:600px;width:100%;background:#ffffff;
                                 border-radius:12px;overflow:hidden;
                                 box-shadow:0 2px 8px rgba(0,0,0,.12);">

          <tr>
            <td style="background:{ColorPrimario};padding:28px 32px;text-align:center;">
              <h1 style="margin:0;color:#ffffff;font-size:28px;
                         letter-spacing:2px;font-weight:700;">
                NORTHWIND
              </h1>
              <p style="margin:6px 0 0;color:#a8d5be;font-size:14px;">
                Sistema de Gestión de Pedidos
              </p>
            </td>
          </tr>

          <tr>
            <td style="background:#edf7f1;padding:20px 32px;
                       border-left:4px solid {ColorSecundario};">
              <h2 style="margin:0;color:{ColorPrimario};font-size:20px;">
                ✅ Nuevo pedido registrado
              </h2>
              <p style="margin:4px 0 0;color:#555;font-size:13px;">
                Evento generado automáticamente por el sistema Northwind
              </p>
            </td>
          </tr>

          <tr>
            <td style="padding:28px 32px;">

              <p style="margin:0 0 20px;font-size:15px;color:#444;">
                Se ha registrado con éxito un nuevo pedido en Northwind.
                A continuación se presentan los detalles de la operación:
              </p>

              <table role="presentation" width="100%" cellspacing="0" cellpadding="0"
                     border="0" style="border-collapse:collapse;font-size:14px;">

                <tr style="background:{ColorPrimario};color:#fff;">
                  <th style="padding:10px 14px;text-align:left;
                             border-radius:6px 0 0 0;">Campo</th>
                  <th style="padding:10px 14px;text-align:left;
                             border-radius:0 6px 0 0;">Valor</th>
                </tr>

                <tr style="background:#f9fcfb;">
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;
                             font-weight:600;color:{ColorPrimario};width:40%;">
                    📦 Número de pedido
                  </td>
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;">
                    <strong style="font-size:16px;">#{safeOrderId}</strong>
                  </td>
                </tr>

                <tr>
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;
                             font-weight:600;color:{ColorPrimario};">
                    🏢 Cliente
                  </td>
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;">
                    {safeCustomerName}
                    <span style="color:#888;font-size:12px;">
                      &nbsp;(ID: {safeCustomerId})
                    </span>
                  </td>
                </tr>

                <tr style="background:#f9fcfb;">
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;
                             font-weight:600;color:{ColorPrimario};">
                    📅 Fecha del pedido
                  </td>
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;">
                    {safeOrderDate}
                  </td>
                </tr>

                <tr>
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;
                             font-weight:600;color:{ColorPrimario};">
                    🚚 Costo de flete
                  </td>
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;">
                    {safeFreight}
                  </td>
                </tr>

                <tr style="background:#f9fcfb;">
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;
                             font-weight:600;color:{ColorPrimario};">
                    📍 Ciudad de destino
                  </td>
                  <td style="padding:10px 14px;border-bottom:1px solid #e0ede5;">
                    {safeShipCity}
                  </td>
                </tr>

                <tr>
                  <td style="padding:10px 14px;border-radius:0 0 0 6px;
                             font-weight:600;color:{ColorPrimario};">
                    🌍 País de destino
                  </td>
                  <td style="padding:10px 14px;border-radius:0 0 6px 0;">
                    {safeShipCountry}
                  </td>
                </tr>

              </table>

            </td>
          </tr>

          <tr>
            <td style="padding:0 32px 20px;font-size:12px;color:#888;
                       text-align:right;">
              Generado el {generatedAt}
            </td>
          </tr>

          <tr>
            <td style="background:#edf3ef;padding:18px 32px;
                       text-align:center;font-size:12px;color:#666;">
              <p style="margin:0 0 4px;">
                <strong>Northwind Traders</strong> &mdash;
                Sistema de Gestión Empresarial
              </p>
              <p style="margin:0;color:#999;">
                Este es un mensaje automático. Por favor, no responda
                directamente a este correo.<br/>
                Universidad de las Fuerzas Armadas ESPE &bull;
                Ingeniería en Tecnologías de la Información
              </p>
            </td>
          </tr>

        </table>

      </td>
    </tr>
  </table>

</body>
</html>
""";
    }
}
