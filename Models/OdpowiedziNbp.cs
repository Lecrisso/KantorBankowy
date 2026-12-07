using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace KantorBankowy.Models;

public record OdpowiedziNbp(
    [property: JsonPropertyName("currency")] string Waluta,
    [property: JsonPropertyName("code")] string Kod,
    [property: JsonPropertyName("rates")] decimal Stawki
    );

public record StawkaNbp(
    [property: JsonPropertyName("effectiveDate")] string DataNotowania,
    [property: JsonPropertyName("mid")] decimal KursSredni
    );