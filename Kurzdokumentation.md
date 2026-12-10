# Kurzdokumentation Reiseplaner (PROG1 LB1)

WPF-Desktop-App (.NET 10) zur Planung von Reisen mit Programmpunkten. Das geplante und das verbleibende Budget werden live berechnet, bei Überschreitung warnt die App. Daten liegen lokal in SQLite und werden über Entity Framework Core angesprochen. Anmeldung mit drei Rollen.

Ausführliche Beschreibung aller Schritte K0 bis K5: [README.md](README.md). KI-Nutzung: [KI-Protokoll.md](KI-Protokoll.md).

## Starten und prüfen

1. `Reiseplaner.sln` in Visual Studio öffnen, Startprojekt `Reiseplaner`, starten.
2. Beim ersten Start legt die Migration die Datenbank `app.db` an. Weil es noch kein Konto gibt, erscheint die **Ersteinrichtung**: Das erste Konto wird Administrator. Es gibt kein Standardkonto und kein Standardpasswort.
3. Tests: Test-Explorer oder `dotnet test` (103 Tests).

Geprüft am 10.12.2026: Build ohne Warnungen und Fehler, 103 von 103 Tests grün, Start mit leerer Datenbank direkt in die Ersteinrichtung, beide Migrationen angewendet. Zusätzlich ein Ende-zu-Ende-Test der Oberfläche per UI-Automation: 55 von 55 Prüfungen bestanden (alle Rollen, Anlegen, Bearbeiten, Löschen, Budgetwarnung, Fehleingaben, Neustart).

## Umsetzung entlang des LB1-Kriterienrasters

| Kriterium (Gewicht) | Umsetzung | Wo im Code |
|---|---|---|
| Funktionalität (20 %) | Reisen und Programmpunkte anlegen, anzeigen, bearbeiten, löschen. Programmpunkte als erledigt markieren. Budget live mit Warnung bei Überschreitung. Fehleingaben lehnt die App mit einer Meldung ab: fehlende Pflichtfelder, ungültige oder negative Beträge, Enddatum vor dem Startdatum | `MainWindow.xaml.cs`, `BetragEingabe.cs`, `Services/` |
| Schichtenarchitektur K1 (25 %) | UI → Service → Repository → EF Core / SQLite. Die Fenster kennen nur Services und DTOs, kein `AppDbContext` und kein SQL im Code-Behind. Die Vertiefung **V-A** trägt zu diesem Kriterium bei | [App.xaml.cs](Reiseplaner/App.xaml.cs), [MainWindow.xaml.cs](Reiseplaner/MainWindow.xaml.cs) |
| ORM, Repository, DTOs K2/K3 (25 %) | EF Core mit SQLite, Navigation Property Reise → Programmpunkte, zwei Migrationen. `IRepository<T>` mit generischer Basisklasse `Repository<T>`, spezialisiert in `ReiseRepository` und `IProgrammpunktRepository`. Kein Lazy Loading, `Include()` vermeidet das N+1-Problem. DTOs mit manuellem Mapping im Service | `DataAccess/`, `Migrations/`, `Dtos/` |
| Codequalität und Tests K4 (25 %) | Clean-Code-Review (Magic Strings, Naming, SRP). 103 xUnit-Tests ohne Datenbank dank Fake-Repositories, mit Positiv-, Negativ- und Grenzfällen. Gegenproben: absichtlich eingebaute Fehler liessen die Tests fehlschlagen. Die Vertiefung **V-D** trägt zu diesem Kriterium bei | `Reiseplaner.Tests/` |
| KI-Protokoll und Reflexion (5 %) | Prompts pro Kapitel mit Nutzen und Fehlern, Reflexion, verwendete NuGet-Pakete | [KI-Protokoll.md](KI-Protokoll.md) |

Vertiefungen sind laut Kriterienraster (Anpassung vom 20.11.2026) freiwillig und kein eigenes Kriterium. Wir ordnen sie so zu: **V-A → Schichtenarchitektur**, **V-D → Codequalität und Tests**. Die Begründung steht bei den Vertiefungen.

## Architekturentscheide

**Drei Schichten statt Code-Behind mit SQL.** Die Business-Logik (Budget berechnen, Erledigt umschalten, Rechte prüfen) liegt in den Services. Dadurch ist sie ohne Oberfläche und ohne Datenbank testbar, und die Rechteprüfung lässt sich nicht über die Oberfläche umgehen.

**Generisches Repository plus Spezialisierung.** Die fünf Standardmethoden stehen einmal in `Repository<T>`. Wo der Standard nicht reicht, wird überschrieben oder erweitert: `ReiseRepository` lädt die Programmpunkte per `Include()` mit (sonst wäre das geplante Budget immer 0) und löscht sie zusammen mit der Reise. Programmpunkte brauchen zusätzlich `GetByReise()`, deshalb erweitert `IProgrammpunktRepository` das generische Interface.

**Kein Lazy Loading, kein N+1.** Lazy Loading ist nicht aktiviert. `Include()` lädt alle Reisen samt Programmpunkten in einer Abfrage, statt für jede Reise einzeln nachzuladen.

**Kurzlebiger `AppDbContext` pro Repository-Methode.** Jede Methode öffnet ihren eigenen Kontext und schliesst ihn wieder. Das ist einfach und hält keinen veralteten Zustand im Speicher. Die Grenze: Mehrere Repository-Aufrufe laufen nicht in einer gemeinsamen Transaktion.

**DTOs zwischen Service und Oberfläche.** `ReiseDto` trägt die berechneten Werte (geplant, verbleibend, überschritten) und versteckt die Programmpunkt-Collection. `BenutzerDto` enthält weder Hash noch Salt. Gemappt wird von Hand, weil es nur wenige Felder sind und der Auftrag es so vorsah. `ProgrammpunktDto` ist fast eine 1:1-Kopie, sein Nutzen liegt darin, dass die UI keine Entities kennt.

**Dependency Injection von Hand.** `App.xaml.cs` ist der Startpunkt der App: Hier werden beim Start einmal die Migrationen angewendet und die Schichten zusammengesetzt. Die Repositories werden per Konstruktor an die Services übergeben, die Services kennen nur Interfaces. Die Fenster selbst greifen nie auf die Datenbank zu. Ein DI-Container wäre bei dieser Handvoll Klassen mehr Aufwand als Nutzen, und die Tests können so einfach Fake-Repositories übergeben.

**Eingabeprüfung vor dem Speichern.** Das Fenster prüft die Eingaben, bevor es den Service aufruft, und zeigt bei Fehlern eine Meldung. Beträge liest die kleine Klasse `BetragEingabe`: Erlaubt sind nur Ziffern und ein Punkt als Dezimaltrennzeichen. So werden `1500,50` oder `1'500` nicht mehr still falsch gespeichert. Die Klasse kennt kein Fenster und ist deshalb mit 12 Tests abgesichert.

## Vertiefungen

### V-A Security und Authentication (trägt bei zu: Schichtenarchitektur)

- **Warum dieses Kriterium:** Die Rechte werden bewusst in der Service-Schicht geprüft und nicht in der Oberfläche. Dafür gibt es eigene Abstraktionen über das Minimum der Schichten hinaus (`IBenutzerSitzung`, `Berechtigungen`).
- **Anmeldung** mit Ersteinrichtung statt Standardkonto. Weitere Konten legt nur ein Administrator an.
- **Passwort-Hashing** mit PBKDF2-HMAC-SHA256, 600 000 Iterationen, zufälliger Salt pro Passwort, Vergleich in konstanter Zeit (`PasswortHasher`). Die Iterationszahl wurde am OWASP Password Storage Cheat Sheet nachgeprüft. PBKDF2 statt Argon2id, weil es in .NET eingebaut ist und kein Fremdpaket braucht.
- **Rollen** Leser, Sachbearbeiter, Administrator. Die Regel steht an einer Stelle (`Berechtigungen.IstErlaubt`), geprüft wird **in jeder Service-Methode** (`IBenutzerSitzung.Pruefe`). Die gesperrten Schaltflächen sind nur Komfort. Beweis: `ServiceBerechtigungTests` rufen die Services ohne Oberfläche auf.
- **Bewusste Grenzen:** keine Sperre nach Fehlversuchen, unverschlüsselte Datenbankdatei, kein Passwort-Reset.

### V-D Design Patterns: Observer (trägt bei zu: Codequalität und Tests)

- **Warum dieses Kriterium:** Der Observer ist ein bewusster Refactoring-Entscheid. Er ersetzt 7 doppelte Neuladen-Aufrufe durch ein Event und ist mit 10 Tests abgesichert.
- **Problem:** Das `MainWindow` musste nach jeder Änderung an 7 Stellen von Hand neu laden. Wer das vergass, sah veraltete Budgetwerte.
- **Lösung:** `ReiseService` und `ProgrammpunktService` lösen nach jeder Änderung das Event `DatenGeaendert` aus. Das `MainWindow` abonniert es einmal und lädt sich selbst neu.
- **Ehrliche Einschätzung:** Heute gibt es nur einen Abonnenten. Der Gewinn ist, dass das Neuladen nicht mehr vergessen werden kann. Strategy und Factory Method wurden geprüft und verworfen, weil es in der App kein passendes Problem dafür gibt.
- **Tests:** 10 Tests prüfen das Event: Es kommt bei jeder Änderung, bei `Aktualisieren` und `ErledigtUmschalten` mit unbekannter Id nicht, und mehrere Abonnenten werden alle informiert. Aus V-A kommt dazu, dass eine abgelehnte Aktion kein Event auslöst. `Loeschen` mit unbekannter Id löst das Event trotzdem aus. Das ist harmlos, die Liste lädt nur einmal unnötig neu.

## Bekannte Grenzen

- Die Eingaben prüft nur die Oberfläche (Pflichtfelder, Beträge, Reihenfolge der Daten). Ruft man die Services direkt auf, speichern sie auch einen leeren Titel, ein negatives Budget oder ein Enddatum vor dem Startdatum. Richtig wäre eine zusätzliche Prüfung im Service, so wie es `AuthService.Speichere` bei den Benutzerkonten macht.
- Die 103 Tests decken die Services und das Einlesen der Beträge ab, aber nicht die Repositories, die EF-Core-Abfragen und die Fenster. Die Repositories erzeugen ihren `AppDbContext` selbst und lassen sich deshalb nicht mit einer Testdatenbank prüfen.
- EF Core 9 bekommt seit dem 10.11.2026 keinen Support mehr. Der nächste Schritt wäre das Update auf EF Core 10 (LTS, Support bis November 2028).
- Die Datenbank liegt relativ zum Arbeitsverzeichnis (`Data Source=app.db`). Wird die App aus einem anderen Ordner gestartet, entsteht dort eine neue, leere Datenbank.
- Die Datenbankzugriffe laufen synchron im UI-Thread. Bei kleinen Datenmengen fällt das nicht auf.
- Start- und Enddatum sind als Text im Format `yyyy-MM-dd` gespeichert, so schon seit der ersten Migration. Das sortiert korrekt, `DateOnly` wäre aber typsicherer.
- Alle Pull Requests wurden ohne Review gemerged. Anfangs war ein Teammitglied abwesend, später haben wir uns bewusst dagegen entschieden, weil unser Wissen für ein gutes Review nicht gereicht hätte (siehe README, K5).
