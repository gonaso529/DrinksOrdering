using DrinksOrdering.DTOs.Common;
using DrinksOrdering.DTOs.Responses.Qr;
using Microsoft.AspNetCore.Mvc;
using QRCoder;

namespace DrinksOrdering.Controllers
{
    [ApiController]
    [Route("api/qr")]
    public class QrController(IConfiguration configuration) : ControllerBase
    {
        [HttpGet("GetQr")]
        public IActionResult GetQr()
        {
            var menuUrl = configuration["App:PublicMenuUrl"];

            if (string.IsNullOrWhiteSpace(menuUrl) ||
                !Uri.TryCreate(menuUrl, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps))
            {
                return BadRequest(
                    ApiResponse<object>.Fail(
                        "La URL pública del menú no está configurada correctamente."
                    )
                );
            }

            using var qrGenerator = new QRCodeGenerator();

            using var qrCodeData = qrGenerator.CreateQrCode(
                menuUrl,
                QRCodeGenerator.ECCLevel.Q
            );

            var qrCode = new PngByteQRCode(qrCodeData);

            byte[] qrBytes = qrCode.GetGraphic(20);

            var response = new MenuQrResponse
            {
                MenuUrl = menuUrl,
                QrCodeBase64 = Convert.ToBase64String(qrBytes),
                ContentType = "image/png"
            };

            return Ok(
                ApiResponse<MenuQrResponse>.Ok(
                    response,
                    "Código QR generado correctamente."
                )
            );
        }
    }
}
