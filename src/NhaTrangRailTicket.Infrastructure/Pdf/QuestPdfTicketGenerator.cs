using System.Globalization;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace NhaTrangRailTicket.Infrastructure.Pdf;

internal sealed class QuestPdfTicketGenerator : ITicketPdfGenerator
{
    private const string BundledFont = "Lato";
    private const float QrCodeSize = 130;
    private static readonly NumberFormatInfo VietnameseNumbers = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };

    static QuestPdfTicketGenerator() => QuestPDF.Settings.License = LicenseType.Community;

    public byte[] Generate(IReadOnlyList<BoardingPass> boardingPasses) =>
        Document.Create(document =>
        {
            foreach (var boardingPass in boardingPasses)
            {
                document.Page(page => ComposePage(page, boardingPass));
            }
        }).GeneratePdf();

    private static void ComposePage(PageDescriptor page, BoardingPass boardingPass)
    {
        page.Size(PageSizes.A5.Landscape());
        page.Margin(24);
        page.DefaultTextStyle(style => style.FontFamily(BundledFont).FontSize(11));
        page.Header().Element(container => ComposeHeader(container, boardingPass));
        page.Content().PaddingVertical(12).Row(row =>
        {
            row.RelativeItem().Element(container => ComposeDetails(container, boardingPass));
            row.ConstantItem(QrCodeSize).Element(container => ComposeQrCode(container, boardingPass));
        });
        page.Footer().Text("Thanh toán và hóa đơn điện tử là giả lập, phục vụ đồ án môn học.").FontSize(8).FontColor(Colors.Grey.Darken1);
    }

    private static void ComposeHeader(IContainer container, BoardingPass boardingPass) =>
        container.BorderBottom(1).PaddingBottom(8).Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text("GA NHA TRANG").FontSize(10);
                column.Item().Text("THẺ LÊN TÀU").FontSize(20).Bold();
            });
            row.RelativeItem().AlignRight().Column(column =>
            {
                column.Item().AlignRight().Text($"Tàu {boardingPass.MacTau}").FontSize(20).Bold();
                column.Item().AlignRight().Text($"{boardingPass.GaDi} → {boardingPass.GaDen}");
            });
        });

    private static void ComposeDetails(IContainer container, BoardingPass boardingPass) =>
        container.PaddingRight(12).Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(95);
                columns.RelativeColumn();
            });

            AddRow(table, "Hành khách", boardingPass.HoTen, isImportant: true);
            AddRow(table, boardingPass.LoaiGiayTo, boardingPass.SoGiayTo_NgaySinh);
            AddRow(table, "Khởi hành", FormatDeparture(boardingPass), isImportant: true);
            AddRow(table, "Toa", $"{boardingPass.SoToa} ({boardingPass.LoaiToa})", isImportant: true);
            AddRow(table, "Chỗ", $"{boardingPass.SoCho}, tầng {boardingPass.ViTriTang}", isImportant: true);
            AddRow(table, "Đối tượng", boardingPass.TenDoiTuong);
            AddRow(table, "Giá vé", FormatMoney(boardingPass.GiaVeGoc));
            AddRow(table, "Giảm giá", FormatMoney(boardingPass.TienGiamGia));
            AddRow(table, "Thành tiền", FormatMoney(boardingPass.ThanhTien), isImportant: true);
            AddRow(table, "Mã đặt chỗ", boardingPass.MaDatCho);
            AddRow(table, "Mã hóa đơn", boardingPass.MaTraCuuHoaDon ?? string.Empty);
        });

    private static void AddRow(TableDescriptor table, string label, string value, bool isImportant = false)
    {
        table.Cell().PaddingVertical(2).Text(label).FontColor(Colors.Grey.Darken2);
        var text = table.Cell().PaddingVertical(2).Text(value);
        if (isImportant)
        {
            text.Bold();
        }
    }

    private static void ComposeQrCode(IContainer container, BoardingPass boardingPass) =>
        container.Column(column =>
        {
            column.Item().Width(QrCodeSize).Height(QrCodeSize).Svg(CreateQrCodeSvg(boardingPass.ChuoiQRCode));
            column.Item().PaddingTop(4).AlignCenter().Text(boardingPass.MaVe).FontSize(9);
        });

    private static string CreateQrCodeSvg(string content)
    {
        using var qrCodeData = QRCodeGenerator.GenerateQrCode(content, QRCodeGenerator.ECCLevel.M);
        using var qrCode = new SvgQRCode(qrCodeData);
        return qrCode.GetGraphic(pixelsPerModule: 4);
    }

    private static string FormatDeparture(BoardingPass boardingPass) =>
        string.Create(CultureInfo.InvariantCulture, $"{boardingPass.GioXuatPhat:HH\\:mm} ngày {boardingPass.NgayKhoiHanh:dd\\/MM\\/yyyy}");

    private static string FormatMoney(decimal amount) => amount.ToString("#,##0", VietnameseNumbers) + " đ";
}
