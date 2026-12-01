# CO3 – opretService

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO3 |
| Operation | opretService(telefonnummer: String, mærke: String, model: String, fejltype: String, fejlbeskrivelse: String) |
| Krydsreferencer | UC3 Opret Service |
| Forudsætninger | Ingen. |
| Slutbetingelser | **Ved gyldigt input:**<br>En Service-instans s blev oprettet.<br>s.servicenummer blev sat til et nyt, unikt servicenummer.<br>s.status blev sat til Åben.<br>s.indleveringsdato blev sat til dags dato.<br>s.fejltype blev sat til fejltype.<br>s.fejlbeskrivelse blev sat til fejlbeskrivelse.<br>s.mærke blev sat til mærke.<br>s.model blev sat til model.<br>s blev associeret med Kunden med telefonnummer = telefonnummer.<br><br>**Hvis kunden ikke findes, eller oplysninger mangler:**<br>Der blev ikke oprettet en Service. Intet blev ændret. |