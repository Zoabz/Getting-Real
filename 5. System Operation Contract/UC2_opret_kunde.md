# CO2 – opretKunde

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO2 |
| Operation | opretKunde(navn: String, telefonnummer: String) |
| Krydsreferencer | UC2 Opret Kunde I Butikken |
| Forudsætninger | Ingen. |
| Slutbetingelser | **Ved gyldigt input:**<br>En Kunde-instans k blev oprettet.<br>k.navn blev sat til navn.<br>k.telefonnummer blev sat til telefonnummer.<br><br>**Hvis navn eller telefonnummer mangler, eller telefonnummeret findes allerede:**<br>Der blev ikke oprettet en Kunde. Intet blev ændret. |