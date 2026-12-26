using NhaTrangRailTicket.Domain.Entities;
using NhaTrangRailTicket.Domain.Enums;

namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacChoNgoi
{
    public static bool CoTheGiu(ChoNgoi choNgoi, DateTime thoiDiemUtc) =>
        choNgoi.TrangThaiCho == TrangThaiCho.Trong || DaHetHanGiu(choNgoi, thoiDiemUtc);

    public static bool DangDuocGiu(ChoNgoi choNgoi, DateTime thoiDiemUtc) =>
        choNgoi.TrangThaiCho == TrangThaiCho.GiuTam && choNgoi.GiuTamHetHan > thoiDiemUtc;

    public static bool DaHetHanGiu(ChoNgoi choNgoi, DateTime thoiDiemUtc) =>
        choNgoi.TrangThaiCho == TrangThaiCho.GiuTam && choNgoi.GiuTamHetHan <= thoiDiemUtc;
}
