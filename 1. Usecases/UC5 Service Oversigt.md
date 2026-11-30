# UC5 – Service oversigt over reparationer

| Felt | Beskrivelse |
| :---- | :---- |
| **Nummer** | UC5 |
| **Use case navn** | Service oversigt over reparationer |
| **Virkefelt** | Vekto værkstedssystem (WPF-prototype) |
| **Niveau** | Brugermål |
| **Primær aktør** | Mekaniker |
| **Mål** | At give overblik over alle services og deres status og at registrere, hvilket arbejde en medarbejder har udført på en service, så det kan ses, hvad der er gjort. |
| **Interessenter** | **Mekanikerne:** Vil kunne se, hvilke cykler der skal repareres, uden at gå efter håndskrevne mærker, og hurtigt kunne skrive, hvad de har lavet, uden at gå efter papir. **Peter:** Vil have overblik over alle services og deres status og kunne se, hvad der er udført på hver reparation, og af hvem. |
| **Før-tilstand** | Der findes mindst én åben reparationsordre ([UC3](UC3%20Opret%20Service.md)), og medarbejderen er oprettet ([UC1](UC1%20Opret%20Medarbejder.md)). |
| **Efter-tilstand** | Det udførte arbejde er gemt på reparationsordren sammen med medarbejderen. Reparationsordren har status *Lukket*, og det kan ses i oversigten. |

## Hovedscenarie

1. Brugeren vælger *Service oversigt*.
2. Systemet viser en tabel med alle services og kolonnerne *Nr.*, *Kunde*, *Cykel* og *Status* samt en formular med felterne *Service* (reparationsnummer), *Medarbejder* og *Beskrivelse af udført arbejde*.
3. Brugeren vælger en service i tabellen eller i dropdown, og systemet viser servicens kunde, telefonnummer, cykel, fejltype og beskrivelse.
4. Brugeren vælger medarbejder i en dropdown eller via søgning.
5. Brugeren skriver en beskrivelse af det udførte arbejde.
6. Brugeren trykker **Gem**, og systemet gemmer arbejdet på reparationsordren, sætter status til *Lukket*, opdaterer tabellen og viser en bekræftelse.

## Udvidelser

- **3a. Servicen findes ikke eller er lukket:** Systemet viser en besked og gemmer ikke.
- **5a. Beskrivelsen mangler:** Systemet markerer feltet og gemmer ikke, før den er udfyldt.

## Specielle krav

- Data gemmes i tekstfiler.
- Tabellen viser alle services, både åbne og lukkede.
- Service og medarbejder vælges i lister med søgning, så nummer og navn ikke skal skrives i hånden.

## Skærmbillede (fane: Service oversigt)

Tabel **Alle services** med kolonnerne: **Nr.**, **Kunde**, **Cykel**, **Status**.

Felter: **Vælg Service (reparationsnummer)**, **Vælg medarbejder** (dropdown/søgning), **Beskrivelse for udført arbejde**, knap **Gem** (status ændres til *Lukket*).

## Relaterede begreber og artefakter

- Begreber: Service oversigt, Status (se [ordliste](../0.%20Ordliste/ordliste.md))
- Forudsætter: UC1, UC3
