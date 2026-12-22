namespace DrinksOrdering.DTOs.Responses.Qr
{
    public class MenuQrResponse
    {
        public string MenuUrl { get; set; } = string.Empty;
        public string QrCodeBase64 { get; set; } = string.Empty;
        public string ContentType { get; set; } = "image/png";

    }
}
