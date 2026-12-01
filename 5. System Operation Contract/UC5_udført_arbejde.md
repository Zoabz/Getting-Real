# CO5 – registrerUdførtArbejde

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO5 |
| Operation | registrerUdførtArbejde(servicenummer: Integer, medarbejderInitialer: String, beskrivelse: String) |
| Krydsreferencer | UC5 Service oversigt over reparationer |
| Forudsætninger | Der findes mindst én åben Service og mindst én Medarbejder. |
| Slutbetingelser | **Ved gyldigt input:**<br>For Servicen s med servicenummer = servicenummer gælder:<br>s.udførtArbejde blev sat til beskrivelse.<br>s blev associeret med Medarbejderen med initialer = medarbejderInitialer.<br>s.lukketDato blev sat til dags dato.<br>s.status blev ændret fra Åben til Lukket.<br><br>**Hvis service, medarbejder eller beskrivelse mangler, eller servicen er lukket:**<br>Intet blev ændret. |