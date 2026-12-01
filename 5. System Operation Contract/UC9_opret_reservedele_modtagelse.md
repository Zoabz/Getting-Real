# CO9 – registrerModtagelse

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO9 |
| Operation | registrerModtagelse(reservedelNavn: String, antalModtaget: Integer, modtagelsesdato: Date) |
| Krydsreferencer | UC9 Opret Reservedele Modtagelse |
| Forudsætninger | Der findes en Reservedel med navn = reservedelNavn, og den står på listen over reservedele, der skal bestilles. |
| Slutbetingelser | **Ved gyldigt input:**<br>En Modtagelse-instans m blev oprettet.<br>m.antalModtaget blev sat til antalModtaget.<br>m.dato blev sat til modtagelsesdato.<br>m blev associeret med Reservedelen r med navn = reservedelNavn.<br>r.antalPåLager blev forøget med antalModtaget.<br><br>**Hvis oplysninger mangler, eller antal eller dato er ugyldig:**<br>Der blev ikke oprettet en Modtagelse. Intet blev ændret. |