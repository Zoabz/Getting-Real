**# CO2 – opretKunde**

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO2 |
| Operation | opretKunde(navn: String, telefonnummer: String) |
| Krydsreferencer | UC2 Opret Kunde |
| Forudsætninger | Programmet er startet. Navn er udfyldt. Telefonnummer er udfyldt. Der findes ikke allerede en Kunde med samme telefonnummer. |
| Slutbetingelser | En Kunde-instans k blev oprettet.<br>k.navn blev sat til navn.<br>k.telefonnummer blev sat til telefonnummer.<br>k blev tilføjet til systemets kunder, så k kan findes på telefonnummer og vælges på en service. |