using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace NhaTrangRailTicket.Infrastructure.Persistence;

internal sealed class EnumTextConverter<TEnum>(IReadOnlyDictionary<TEnum, string> texts)
    : ValueConverter<TEnum, string>(value => texts[value], text => FindValue(texts, text))
    where TEnum : struct, Enum
{
    private static TEnum FindValue(IReadOnlyDictionary<TEnum, string> texts, string text) =>
        texts.Single(pair => pair.Value == text).Key;
}
