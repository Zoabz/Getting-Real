# CO6 – registrerReservedeludtag

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO6 |
| Operation | registrerReservedeludtag(servicenummer: Integer, medarbejderInitialer: String, udtagsliste: Liste af (reservedelNavn: String, antal: Integer)) |
| Krydsreferencer | UC6 Reservedele Udtag Fra Lageret |
| Forudsætninger | Der findes mindst én Service, mindst én Medarbejder og mindst én Reservedel. Hvert antal på udtagslisten er et positivt helt tal (kontrolleret ved tilføjReservedel). |
| Slutbetingelser | **Ved gyldigt input:**<br>For hver linje i udtagslisten blev en Udtag-instans u oprettet.<br>u.antalTaget blev sat til linjens antal.<br>u.dato blev sat til dags dato.<br>u blev associeret med Servicen med servicenummer = servicenummer.<br>u blev associeret med Medarbejderen med initialer = medarbejderInitialer.<br>u blev associeret med Reservedelen r med navn = linjens reservedelNavn.<br>r.antalPåLager blev nedskrevet med linjens antal.<br><br>**Hvis service, medarbejder eller reservedele mangler, eller der ikke er nok på lager:**<br>Der blev ikke oprettet nogen Udtag. Intet blev ændret. |