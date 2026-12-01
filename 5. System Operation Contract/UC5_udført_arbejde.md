**# CO5 – registrerUdførtArbejde**

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO5 |
| Operation | registrerUdførtArbejde(servicenummer: int, medarbejderInitialer: String, beskrivelse: String) |
| Krydsreferencer | UC5 Service oversigt over reparationer |
| Forudsætninger | Programmet er startet. Der findes en åben Service med servicenummer. Der findes en Medarbejder med medarbejderInitialer. Beskrivelsen er udfyldt. |
| Slutbetingelser | Service.udførtArbejde blev sat til beskrivelse.<br>Servicen blev associeret med den valgte Medarbejder.<br>Service.lukketDato blev sat til dags dato.<br>Service.status blev ændret fra Åben til Lukket. |