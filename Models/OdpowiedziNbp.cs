using System.Text.Json.Serialization;

namespace KantorBankowy.Models;

public record OdpowiedzNbp(
    [property: JsonPropertyName("currency")] string Waluta,
    [property: JsonPropertyName("code")] string Kod,
    [property: JsonPropertyName("rates")] List<StawkaNbp> Stawki
);

public record StawkaNbp(
    [property: JsonPropertyName("effectiveDate")] string DataNotowania,
    [property: JsonPropertyName("mid")] double KursSredni
);