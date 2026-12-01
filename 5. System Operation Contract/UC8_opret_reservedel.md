# CO8 – opretReservedel

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO8 |
| Operation | opretReservedel(navn: String, leverandør: String, minimumsantal: Integer) |
| Krydsreferencer | UC8 Opret Reservedele På Lageret |
| Forudsætninger | Ingen. |
| Slutbetingelser | **Ved gyldigt input:**<br>En Reservedel-instans r blev oprettet.<br>r.navn blev sat til navn.<br>r.leverandør blev sat til leverandør.<br>r.minimumAntal blev sat til minimumsantal.<br>r.antalPåLager blev sat til 0.<br><br>**Hvis oplysninger mangler, minimumsantal er ugyldigt, eller navnet findes allerede:**<br>Der blev ikke oprettet en Reservedel. Intet blev ændret. |
