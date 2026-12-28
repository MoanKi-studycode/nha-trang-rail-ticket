using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using NhaTrangRailTicket.Domain.Entities;

namespace NhaTrangRailTicket.Application.Services;

internal static class AuditLog
{
    public const string ExchangePaymentConfirmed = "Xác nhận thu tiền đổi vé";
    public const string ExchangeReturnApproved = "Duyệt biên bản";
    public const string ExchangeReturnRejected = "Từ chối biên bản";
    public const string DamagedTicketReplaced = "Ghi nhận phôi hỏng";
    public const string ExchangeReturnTable = "BIENBAN_DOITRA";
    public const string TicketTable = "VETAU";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public static NhatKyHeThong Create(
        string action,
        string recordId,
        string employeeId,
        DateTime now,
        object? oldData = null,
        object? newData = null,
        string tableName = ExchangeReturnTable) => new()
        {
            MaNhanVien = employeeId,
            ThoiGian = now,
            HanhDong = action,
            TenBang = tableName,
            KhoaBanGhi = recordId,
            DuLieuCu = Serialize(oldData),
            DuLieuMoi = Serialize(newData)
        };

    public static TData? Read<TData>(string? json) =>
        json is null ? default : JsonSerializer.Deserialize<TData>(json, JsonOptions);

    private static string? Serialize(object? data) =>
        data is null ? null : JsonSerializer.Serialize(data, JsonOptions);
}
