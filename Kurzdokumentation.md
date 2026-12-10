# Kurzdokumentation Reiseplaner (PROG1 LB1)

WPF-Desktop-App (.NET 10) zur Planung von Reisen mit Programmpunkten. Das geplante und das verbleibende Budget werden live berechnet, bei Überschreitung warnt die App. Daten liegen lokal in SQLite und werden über Entity Framework Core angesprochen. Anmeldung mit drei Rollen.

Ausführliche Beschreibung aller Schritte K0 bis K5: [README.md](README.md). KI-Nutzung: [KI-Protokoll.md](KI-Protokoll.md).

## Starten und prüfen

1. `Reiseplaner.sln` in Visual Studio öffnen, Startprojekt `Reiseplaner`, starten.
2. Beim ersten Start legt die Migration die Datenbank `app.db` an. Weil es noch kein Konto gibt, erscheint die **Ersteinrichtung**: Das erste Konto wird Administrator. Es gibt kein Standardkonto und kein Standardpasswort.
3. Tests: Test-Explorer oder `dotnet test` (91 Tests).

Geprüft am 10.12.2026 mit einem frischen Klon von GitHub: Build ohne Warnungen und Fehler, 91 von 91 Tests grün, Start mit leerer Datenbank direkt in die Ersteinrichtung, beide Migrationen angewendet.

## Umsetzung entlang des LB1-Rasters

| Kriterium (Gewicht) | Umsetzung | Wo im Code |
|---|---|---|
| Funktionalität, CRUD (20 %) | Reisen und Programmpunkte anlegen, anzeigen, bearbeiten, löschen. Programmpunkte als erledigt markieren. Budget live mit Warnung bei Überschreitung | `MainWindow.xaml.cs`, `Services/` |
| Schichtenarchitektur K1 (20 %) | UI → Service → Repository → EF Core / SQLite. Das `MainWindow` kennt nur Services und DTOs, kein `AppDbContext` und kein SQL im Code-Behind | [App.xaml.cs](Reiseplaner/App.xaml.cs), [MainWindow.xaml.cs](Reiseplaner/MainWindow.xaml.cs) |
| ORM, Repository, DTOs K2/K3 (20 %) | EF Core mit SQLite, Navigation Property Reise → Programmpunkte, zwei Migrationen. `IRepository<T>` mit generischer Basisklasse `Repository<T>`, spezialisiert in `ReiseRepository` und `IProgrammpunktRepository`. DTOs mit manuellem Mapping im Service | `DataAccess/`, `Migrations/`, `Dtos/` |
| Codequalität und Tests K4 (20 %) | Clean-Code-Review (Magic Strings, Naming, SRP). 91 xUnit-Tests ohne Datenbank dank Fake-Repositories, mit Positiv-, Negativ- und Grenzfällen. Gegenproben: absichtlich eingebaute Fehler liessen die Tests fehlschlagen | `Reiseplaner.Tests/` |
| Vertiefungen, mind. 2 (15 %) | **V-A** Security und Authentication, **V-D** Design Patterns (Observer), siehe unten | `Services/`, `LoginWindow.xaml.cs` |
| KI-Protokoll und Reflexion (5 %) | Prompts pro Kapitel mit Nutzen und Fehlern, Reflexion, verwendete NuGet-Pakete | [KI-Protokoll.md](KI-Protokoll.md) |

## Architekturentscheide

**Drei Schichten statt Code-Behind mit SQL.** Die Business-Logik (Budget berechnen, Erledigt umschalten, Rechte prüfen) liegt in den Services. Dadurch ist sie ohne Oberfläche und ohne Datenbank testbar, und die Rechteprüfung lässt sich nicht über die Oberfläche umgehen.

**Generisches Repository plus Spezialisierung.** Die fünf Standardmethoden stehen einmal in `Repository<T>`. Wo der Standard nicht reicht, wird überschrieben oder erweitert: `ReiseRepository` lädt die Programmpunkte per `Include()` mit (sonst wäre das geplante Budget immer 0) und löscht sie zusammen mit der Reise. Programmpunkte brauchen zusätzlich `GetByReise()`, deshalb erweitert `IProgrammpunktRepository` das generische Interface.

**Kurzlebiger `AppDbContext` pro Repository-Methode.** Jede Methode öffnet ihren eigenen Kontext und schliesst ihn wieder. Das ist einfach und hält keinen veralteten Zustand im Speicher. Die Grenze: Mehrere Repository-Aufrufe laufen nicht in einer gemeinsamen Transaktion.

**DTOs zwischen Service und Oberfläche.** `ReiseDto` trägt die berechneten Werte (geplant, verbleibend, überschritten) und versteckt die Programmpunkt-Collection. `BenutzerDto` enthält weder Hash noch Salt. Gemappt wird von Hand, weil es nur wenige Felder sind und der Auftrag es so vorsah. `ProgrammpunktDto` ist fast eine 1:1-Kopie, sein Nutzen liegt darin, dass die UI keine Entities kennt.

**Dependency Injection von Hand.** `App.xaml.cs` erzeugt die Repositories einmal und übergibt sie per Konstruktor an die Services. Die Services kennen nur Interfaces. Ein DI-Container wäre bei dieser Handvoll Klassen mehr Aufwand als Nutzen, und die Tests können so einfach Fake-Repositories übergeben.

## Vertiefungen

### V-A Security und Authentication (Kriterium: Vertiefungen, 15 %)

- **Anmeldung** mit Ersteinrichtung statt Standardkonto. Weitere Konten legt nur ein Administrator an.
- **Passwort-Hashing** mit PBKDF2-HMAC-SHA256, 600 000 Iterationen, zufälliger Salt pro Passwort, Vergleich in konstanter Zeit (`PasswortHasher`). Die Iterationszahl wurde am OWASP Password Storage Cheat Sheet nachgeprüft. PBKDF2 statt Argon2id, weil es in .NET eingebaut ist und kein Fremdpaket braucht.
- **Rollen** Leser, Sachbearbeiter, Administrator. Die Regel steht an einer Stelle (`Berechtigungen.IstErlaubt`), geprüft wird **in jeder Service-Methode** (`IBenutzerSitzung.Pruefe`). Die gesperrten Schaltflächen sind nur Komfort. Beweis: `ServiceBerechtigungTests` rufen die Services ohne Oberfläche auf.
- **Bewusste Grenzen:** keine Sperre nach Fehlversuchen, unverschlüsselte Datenbankdatei, kein Passwort-Reset.

### V-D Design Patterns: Observer (Kriterium: Vertiefungen, 15 %)

- **Problem:** Das `MainWindow` musste nach jeder Änderung an 7 Stellen von Hand neu laden. Wer das vergass, sah veraltete Budgetwerte.
- **Lösung:** `ReiseService` und `ProgrammpunktService` lösen nach jeder Änderung das Event `DatenGeaendert` aus. Das `MainWindow` abonniert es einmal und lädt sich selbst neu.
- **Ehrliche Einschätzung:** Heute gibt es nur einen Abonnenten. Der Gewinn ist, dass das Neuladen nicht mehr vergessen werden kann. Strategy und Factory Method wurden geprüft und verworfen, weil es in der App kein passendes Problem dafür gibt.
- **Tests:** 10 Tests prüfen das Event: Es kommt bei jeder Änderung, bei `Aktualisieren` und `ErledigtUmschalten` mit unbekannter Id nicht, und mehrere Abonnenten werden alle informiert. Aus V-A kommt dazu, dass eine abgelehnte Aktion kein Event auslöst. `Loeschen` mit unbekannter Id löst das Event trotzdem aus. Das ist harmlos, die Liste lädt nur einmal unnötig neu.

## Bekannte Grenzen

- Pflichtfelder prüft nur die Oberfläche, und nur auf Vollständigkeit (`IstReiseFormularVollstaendig`). Die Services speichern auch einen leeren Titel, und weder Oberfläche noch Service verhindern ein negatives Budget oder ein Enddatum vor dem Startdatum. Richtig wäre eine Prüfung im Service, so wie es `AuthService.Speichere` bei den Benutzerkonten macht.
- Beträge werden mit `InvariantCulture` gelesen. Aus `1500,50` wird 150 050, und eine ungültige Eingabe wie `1'500` wird ohne Meldung zu 0, weil das Ergebnis von `TryParse` nicht geprüft wird.
- Die 91 Tests decken die Services ab, aber nicht die Repositories, die EF-Core-Abfragen und die Oberfläche. Die Repositories erzeugen ihren `AppDbContext` selbst und lassen sich deshalb nicht mit einer Testdatenbank prüfen.
- EF Core 9 bekommt seit dem 10.11.2026 keinen Support mehr. Der nächste Schritt wäre das Update auf EF Core 10 (LTS, Support bis November 2028).
- Die Datenbank liegt relativ zum Arbeitsverzeichnis (`Data Source=app.db`). Wird die App aus einem anderen Ordner gestartet, entsteht dort eine neue, leere Datenbank.
- Die Datenbankzugriffe laufen synchron im UI-Thread. Bei kleinen Datenmengen fällt das nicht auf.
- Start- und Enddatum sind als Text im Format `yyyy-MM-dd` gespeichert, so schon seit der ersten Migration. Das sortiert korrekt, `DateOnly` wäre aber typsicherer.
- Alle 12 Pull Requests wurden ohne Review gemerged. Anfangs war ein Teammitglied abwesend, später haben wir uns bewusst dagegen entschieden, weil unser Wissen für ein gutes Review nicht gereicht hätte (siehe README, K5).
