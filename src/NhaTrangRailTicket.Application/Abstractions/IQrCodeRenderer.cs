namespace NhaTrangRailTicket.Application.Abstractions;

public interface IQrCodeRenderer
{
    string RenderSvg(string content);
}
