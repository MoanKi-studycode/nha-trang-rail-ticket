namespace NhaTrangRailTicket.Domain.Rules;

public static class QuyTacToaXe
{
    public const string ToaHangAn = "HC";
    public const string ToaCongVu = "CV";

    private static readonly Dictionary<string, string> TenTheoMaLoai = new()
    {
        ["NC"] = "Ngồi cứng",
        ["NCL"] = "Ngồi cứng điều hòa",
        ["NM"] = "Ngồi mềm",
        ["NML"] = "Ngồi mềm điều hòa",
        ["Bn"] = "Nằm cứng khoang 6",
        ["BnL"] = "Nằm cứng khoang 6 điều hòa",
        ["An"] = "Nằm mềm khoang 4",
        ["AnL"] = "Nằm mềm khoang 4 điều hòa",
        ["VIP"] = "Nằm cao cấp khoang 2",
        [ToaHangAn] = "Toa hàng ăn",
        [ToaCongVu] = "Toa công vụ"
    };

    public static bool CoBanCho(string loaiToa) => loaiToa is not (ToaHangAn or ToaCongVu);

    public static string TenLoai(string loaiToa) => TenTheoMaLoai.GetValueOrDefault(loaiToa, loaiToa);

    public static string? KyHieu(string loaiToa, int soLuongCho)
    {
        if (!TenTheoMaLoai.ContainsKey(loaiToa))
        {
            return null;
        }

        return CoBanCho(loaiToa) ? $"{loaiToa}{soLuongCho}" : loaiToa;
    }

    public static string MoTa(string loaiToa, int soLuongCho) =>
        KyHieu(loaiToa, soLuongCho) is { } kyHieu ? $"{kyHieu}, {TenLoai(loaiToa).ToLowerInvariant()}" : loaiToa;
}
