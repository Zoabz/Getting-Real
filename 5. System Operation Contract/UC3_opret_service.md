**# CO3 – opretService**

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO3 |
| Operation | opretService(telefonnummer: String, mærke: String, model: String, fejltype: String, fejlbeskrivelse: String) |
| Krydsreferencer | UC3 Opret Service |
| Forudsætninger | Programmet er startet. Der findes en Kunde med telefonnummer. Mærke, model, fejltype og fejlbeskrivelse er udfyldt. |
| Slutbetingelser | En Service-instans s blev oprettet.<br>s.servicenummer blev sat til et nyt, unikt servicenummer.<br>s.status blev sat til Åben.<br>s.indleveringsdato blev sat til dags dato.<br>s.fejltype blev sat til fejltype.<br>s.fejlbeskrivelse blev sat til fejlbeskrivelse.<br>s.mærke blev sat til mærke.<br>s.model blev sat til model.<br>s blev associeret med den valgte Kunde.<br>s blev tilføjet til systemets services, så den kan følges fra indlevering til afhentning. |