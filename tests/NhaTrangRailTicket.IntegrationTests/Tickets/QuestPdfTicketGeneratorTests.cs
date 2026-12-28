using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NhaTrangRailTicket.Application.Abstractions;
using NhaTrangRailTicket.Application.DTOs;
using NhaTrangRailTicket.Infrastructure;
using QuestPDF.Drawing.Exceptions;

namespace NhaTrangRailTicket.IntegrationTests.Tickets;

public class QuestPdfTicketGeneratorTests
{
    private const string VietnameseLetters =
        "aàảãáạăằẳẵắặâầẩẫấậbcdđeèẻẽéẹêềểễếệghiìỉĩíịklmnoòỏõóọôồổỗốộơờởỡớợpqrstuùủũúụưừửữứựvxyỳỷỹýỵ";

    private readonly ITicketPdfGenerator _generator;

    public QuestPdfTicketGeneratorTests()
    {
        QuestPDF.Settings.UseSystemFonts = false;
        QuestPDF.Settings.ThrowOnMissingTextGlyphs = true;
        _generator = new ServiceCollection()
            .AddInfrastructure(new ConfigurationBuilder().Build())
            .BuildServiceProvider()
            .GetRequiredService<ITicketPdfGenerator>();
    }

    [Fact]
    public void Every_vietnamese_letter_has_a_glyph()
    {
        var pdf = _generator.Generate([CreatePass(VietnameseLetters), CreatePass(VietnameseLetters.ToUpperInvariant())]);

        Assert.StartsWith("%PDF-", Encoding.ASCII.GetString(pdf));
        Assert.EndsWith("%%EOF", Encoding.ASCII.GetString(pdf).TrimEnd());
    }

    [Fact]
    public void Missing_glyph_would_be_detected() =>
        Assert.Throws<DocumentDrawingException>(() => _generator.Generate([CreatePass("張")]));

    [Fact]
    public void Longest_allowed_values_still_fit()
    {
        var longPass = CreatePass(new string('W', 100)) with { MoTaToa = new string('W', 50), TenDoiTuong = new string('W', 50) };

        Assert.NotEmpty(_generator.Generate([longPass]));
    }

    private static BoardingPass CreatePass(string fullName) => new(
        "VE-MAU",
        "DC-MAU",
        "HD-MOCK-000000",
        "NTRT|VE-MAU",
        fullName,
        "CCCD",
        "000000000000",
        "SE2",
        "Nha Trang",
        "Hà Nội",
        new DateOnly(2026, 1, 2),
        new TimeOnly(5, 30),
        3,
        "BnL42, nằm cứng khoang 6 điều hòa",
        42,
        "T3",
        "Người cao tuổi",
        380_000,
        57_000,
        323_000);
}
