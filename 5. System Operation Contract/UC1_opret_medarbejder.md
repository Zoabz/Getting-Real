# CO1 – opretMedarbejder

| Felt | Hvad skriver vi |
|---|---|
| Nummer | CO1 |
| Operation | opretMedarbejder(navn: String, initialer: String) |
| Krydsreferencer | UC1 Opret Medarbejder |
| Forudsætninger | Ingen. |
| Slutbetingelser | **Ved gyldigt input:**<br>En Medarbejder-instans m blev oprettet.<br>m.navn blev sat til navn.<br>m.initialer blev sat til initialer.<br><br>**Hvis navn eller initialer mangler, eller initialerne findes allerede:**<br>Der blev ikke oprettet en Medarbejder. Intet blev ændret. |