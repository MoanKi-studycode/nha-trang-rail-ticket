using NhaTrangRailTicket.Application.Abstractions;
using QRCoder;

namespace NhaTrangRailTicket.Infrastructure.Integrations;

internal sealed class SvgQrCodeRenderer : IQrCodeRenderer
{
    private const int PixelsPerModule = 4;

    public string RenderSvg(string content)
    {
        using var qrCodeData = QRCodeGenerator.GenerateQrCode(content, QRCodeGenerator.ECCLevel.M);
        using var qrCode = new SvgQRCode(qrCodeData);
        return qrCode.GetGraphic(PixelsPerModule);
    }
}
