# UC4 – Service Kvittering

| Felt | Beskrivelse |
| :---- | :---- |
| **Nummer** | UC4 |
| **Use case navn** | Service Kvittering |
| **Virkefelt** | Vekto værkstedssystem (WPF-prototype) |
| **Niveau** | Brugermål |
| **Primær aktør** | Medarbejder (mekaniker eller ejer) |
| **Mål** | At vise en kvittering for den service, der lige er oprettet, sammen med kunden, så medarbejderen kan se, at oplysningerne er registreret korrekt. |
| **Interessenter** | **Mekanikerne:** Vil kunne se, at servicen er oprettet, og hvilket nummer den har fået. **Kunderne:** Vil have, at navn, telefonnummer, cykel og fejl er registreret korrekt. |
| **Før-tilstand** | En service er lige blevet oprettet ([UC3](UC3%20Opret%20Service.md)). |
| **Efter-tilstand** | Kvitteringen er vist. Ingen data er ændret. |

## Hovedscenarie

1. Medarbejderen har oprettet en service (UC3 trin 7).
2. Systemet viser kvitteringen i en dialogboks med *Service nr.*, *Oprettet*, *Status*, *Kunde navn*, *Kunde tlf*, *Mærke - model*, *Fejltype* og *Beskrivelse*.
3. Medarbejderen kontrollerer oplysningerne.
4. Medarbejderen trykker **Luk**, og systemet lukker dialogboksen og vender tilbage til *Opret Service*.

## Udvidelser

- **2a. Servicen findes ikke:** Systemet viser i dialogboksen, at servicen ikke blev fundet.

## Specielle krav

- Data læses fra tekstfiler.

## Skærmbillede (dialogboks: Service Kvittering)

Viser: **Service nr.**, **Oprettet**, **Status**, **Kunde navn**, **Kunde tlf**, **Mærke - model**, **Fejltype**, **Beskrivelse**, knap **Luk**.

## Relaterede begreber og artefakter

- Begreber: Servicekvittering, Status (se [ordliste](../0.%20Ordliste/ordliste.md))
- Bruges af: UC3 (viser altid kvitteringen, når servicen er oprettet)
