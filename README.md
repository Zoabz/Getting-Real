# Getting Real

Vores 1. semesters projekt for **Vekto Cykelværksted** i Kolding. Vi laver en prototype af et værkstedssystem, der samler reparationer og lager ét sted, så mekanikerne kan registrere, hvilke reservedele de bruger, og Peter kan se, hvad der skal bestilles.

Prototypen bliver en WPF-applikation med lagdelt arkitektur (MVVM). Data gemmes i tekstfiler, ikke i en database. Vi arbejder efter Scrum.

Product owner er Peter Obling. Teamet er Frederik, Mikkel, John, Mads, Kavishan og Majed.

## Dokumentation

Mapperne er nummereret i den rækkefølge, vi arbejder i:

- **0. Ordliste** – de begreber, vi bruger, så vi og Vekto bruger de samme ord.
- **1. Usecases** – en fil for hver use case, UC1–UC9.
- **2. Domæne Model** – domænemodellen i draw.io (`.drawio`) og PNG, delt op i Sprint 1, Sprint 2 og en version til rapporten.
- **3. Objekt Model** – konkrete eksempler (øjebliksbilleder) på domænemodellen, for Sprint 1 og for UC3–UC6.
- **4. System Sekvens Diagram** – SSD for alle ni use cases, samlet i en PDF.
- **5. System Operation Contract** – systemoperationskontrakter for UC1–UC9, en fil for hver use case.
- **6. Sekvens Diagrammer** – sekvensdiagrammer (SD) for hver use case, der viser, hvordan objekterne i designklassediagrammet samarbejder. Delt op i Sprint 1 og Sprint 2.
- **7. Design Class Diagram** – klasserne i prototypen med attributter, typer og metoder. Delt op i Sprint 1, Sprint 2 og versioner til rapporten og synopsen.
- **8. Navigations Diagram** – hvordan man navigerer mellem siderne i programmet.
- **9. Wireframes** – wireframes af siderne, samlet i `Wireframes.pdf`, og håndtegninger i `Tegninger af sider`.
- **10. Userflow** – brugerens vej gennem hver use case og gennem hele programmet.
- **11. Vekto WPF Application** – WPF-prototypen og testprojektet `Vekto.Tests`. Åbn `11. Vekto WPF Application/Vekto.slnx` i Visual Studio.
- **12. UseCase Diagram** – use case-diagrammer for Sprint 1, Sprint 2, UC6 og UC3 & UC6.
- **13. Pakke Diagram** – pakkediagrammer for Sprint 1, Sprint 2 og versioner til rapporten og synopsen.
- **14. Vekto BusinessCase & FML** – business case og FML som PDF.
- **Udleveret Materiale** – opgaveoplæg, eksamensbeskrivelse, casen fra Vekto og slides fra undervisningen.

Diagrammerne er skrevet i PlantUML (`.puml`) med en PNG ved siden af, undtagen domænemodellen og de fleste objektmodeller, som er lavet i draw.io (`.drawio`). Tekst, fx use cases, ordliste og kontrakter, er skrevet i `.md`.

`Vekto SystemDokumentation.pdf` i roden er den samlede systemdokumentation.

`HOW TO USE GIT.txt` er en kort huskeseddel til de git-kommandoer, vi bruger.
