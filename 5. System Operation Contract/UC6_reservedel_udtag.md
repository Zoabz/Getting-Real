**# CO6 – registrerReservedeludtag**

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO6 |
| Operation | registrerReservedeludtag(servicenummer: int, medarbejderInitialer: String, udtagsliste: Liste af (reservedelID: String, antal: Integer)) |
| Krydsreferencer | UC6 Reservedele udtag |
| Forudsætninger | Programmet er startet. Der findes en Service med servicenummer. Der findes en Medarbejder med medarbejderInitialer. Udtagslisten indeholder mindst én linje. Hvert antal er et positivt helt tal. Lagerbeholdningen for hver Reservedel på listen er tilstrækkelig til det ønskede antal. |
| Slutbetingelser | For hver linje i udtagslisten blev en Reservedelsforbrug-instans f oprettet.<br>f.antal blev sat til linjens antal.<br>f blev associeret med den valgte Service.<br>f blev associeret med den valgte Medarbejder.<br>f blev associeret med den valgte Reservedel.<br>Reservedel.lagerbeholdning blev nedskrevet med det brugte antal. |