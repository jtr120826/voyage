# KI-Protokoll Reiseplaner (PROG1 HS26)

**Tool:** Claude Code (Claude Sonnet 5.x, für die Abgabe-Vorbereitung am 10.12. Claude Opus 5.5), Desktop-App. Kein GitHub Copilot im Einsatz.
**Hinweis:** Der Code wurde fast vollständig von der KI geschrieben. Verstehen und erklären müssen wir ihn selbst (LB2, LB3).
**Status:** Die Tabellen sind aus dem Chat-Verlauf mit der KI zusammengefasst. Die Reflexionen haben wir als Team geprüft und ergänzt (Stand 10.12.2026).

## K0 – App erstellen

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 14.08. | Alle Dateien und ZIPs im Ordner analysieren, Auftrag aufzeigen | Überblick über K0–K6, LB1–LB3, Bewertungsraster | – |
| 14.08. | Gute, praktisch umsetzbare App-Ideen; Lebensmittel retten oder Reiseplaner? | Ideenliste mit Entitäten, 1:N und Workflow; Entscheid für Reiseplaner (Reise → Programmpunkt, Budget) | Der Entscheid lag bei uns, die KI hat nur Optionen aufbereitet |
| 14.08. | Wie starten wir? Projekt direkt erstellen | Angepasster Starter-Prompt, komplettes WPF-Projekt (Code-Behind, ADO.NET, SQLite) | Ohne .NET SDK nie gebaut oder getestet, also ungeprüft geliefert |
| 14.08. | Git init und Push ins Repo | Repo eingerichtet, Code gepusht | Push zuerst 403: Berechtigung fehlte, das Teammitglied, dem das Repo gehört, musste uns als Collaborator eintragen |
| 28.08. | App lokal starten | KI installierte das SDK, baute und bediente die App per UI-Automation | Build-Fehler: `ImplicitUsings` fehlte. Sicherheitswarnung bei SQLitePCLRaw, auf neuere Version gepinnt |
| 28.08. | Spalten "Geplantes" und "Verbleibendes Budget" in der Reisen-Liste | SQL-Summe pro Reise, Live-Aktualisierung | Anzeige in `$` statt CHF (WPF-Bindings nutzen en-US), danach Kultur gesetzt |
| 28.08. | Platzhaltertext in den Eingabefeldern wie beim Datum | Platzhalter als Overlay über der TextBox | Die KI vermutete einen Layout-Fehler durch ihr erstes Template und wechselte den Ansatz. Die Ursache war aber ein Messfehler ihrer Screenshots (DPI-Skalierung), kein App-Fehler |
| 28.08. | Kurze Doku | README | – |

**Reflexion:** Wir fanden es beeindruckend, wie schnell die KI eine lauffähige App gebaut hat. Die erste Lieferung war allerdings nie kompiliert worden, die Fehler zeigten sich erst beim Bauen.

## K1 – Schichtenarchitektur

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 28.08. | Weiter mit K1 (Unterlagen als Vorlage) | Umbau zu UI → Service → DataAccess. Erledigt-Umschalten und Budget-Berechnung vom Code-Behind in den Service. Kontrollfrage "kein `Sqlite` im Code-Behind" bestanden | Der K0-Prompt gab schon "Repository"-Klassen vor, K1 will `DataAccess`: umbenannt (Vorgriff, K3 benennt zurück) |
| 28.08. | Branch, Pull Request an ein Teammitglied | Branch `feature/k1-schichten`, 2 Commits, PR #1 | Das `gh`-Token hatte kein `read:org`: Reviewer über REST-API gesetzt. Auf unseren Wunsch ohne Review gemergt (Teammitglied abwesend) |
| 28.08. | Wie funktionieren Branches, sind das zwei Programme? Dürfen wir mergen? | Erklärung: Branch = Zeiger auf einen Stand, nicht eine Kopie | – |

**Reflexion:** Für uns ist der Code durch die Schichten übersichtlicher geworden. Die Oberfläche enthält kein SQL mehr.

## K2 – ORM / EF Core

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 18.09. | App nach den K2-Folien auf EF Core umschreiben (PDF und PPTX angehängt) | Pakete, `AppDbContext`, Entities mit Annotations und Navigation Properties, Migration, DataAccess auf LINQ | Fehlendes `using` für `Migrate()`. `decimal` wird in SQLite als TEXT statt REAL gespeichert (geprüft, so gewollt) |
| 18.09. | Test der umgebauten App | Gebaut und per UI-Automation geprüft: Verhalten wie vorher. Kontrollfrage "kein `SqliteConnection`" bestanden | Alte `app.db` mit Alt-Schema gelöscht und neu per Migration erzeugt. SQLite-Zusatzdateien (`-wal`, `-shm`) mussten in `.gitignore` |
| 18.09. | Commits, PR #2, Merge | 4 Commits in sinnvollen Schritten | – |

**Reflexion:** Dass EF Core die Datenbankzugriffe übernimmt und wir kein SQL mehr schreiben müssen, kannten wir so gar nicht. Wir wussten nicht, dass das möglich ist.

## K3 – Interfaces, Repository, DTOs

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 06.11. | K3 umsetzen | `IRepository<T>`, `IProgrammpunktRepository`, generische Basisklasse, Konstruktor-Injection, Composition in `App.xaml.cs` | `IRepository<T>` reichte nicht für `GetByReise` → eigenes Interface |
| 06.11. | (Teil von K3) DTOs einführen | `ReiseDto` und `ProgrammpunktDto` mit manuellem Mapping, UI kennt keine Entities mehr, `BudgetStatus` wurde überflüssig | Das Testskript der KI löschte die falsche Zeile (Sortierung nach Datum), Testdaten wurden zurückgesetzt |
| 06.11. | Wie stehen wir im Projekt? | Abgleich mit Semesterplan und LB1-Raster: Rückstand bei K3/K4, fehlendes KI-Protokoll, fehlende Update-Funktion | – |
| 06.11. | Branch, PR #3 | 3 Commits, gemergt | – |

**Reflexion:** Wir denken, dass Repository und DTOs Sinn machen. Für ein ungeübtes Auge sind die vielen neuen Klassen aber auch sehr verwirrend. AutoMapper wurde nicht verwendet, weil der Auftrag manuelles Mapping vorgab. `ReiseDto` trägt berechnete Werte wie das verbleibende Budget, `ProgrammpunktDto` ist fast eine 1:1-Kopie der Entity.

## K4 – Clean Code und Unit Tests

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 06.11. | K4 umsetzen: Code-Review | Befunde: Magic Strings (Connection String, Datumsformat, Kategorien, Meldungen), Sprachmix bei Methodennamen, else-if-Kette, lange Klick-Handler. Alles behoben | – |
| 06.11. | Testprojekt einrichten | Solution angelegt (gab es nicht), xUnit-Projekt, Fake-Repositories, 20 Tests (Positiv, Negativ, Grenzfälle) | Ein geplanter Test (DTO-Id wird ignoriert) verworfen: Er wäre mit dem Fake immer grün gewesen |
| 06.11. | (Teil von K4) Tests prüfen | Gegenproben: absichtlich Fehler im Service eingebaut (`< 0` zu `<= 0`, `Update()` entfernt), die Tests schlugen fehl | – |
| 06.11. | Branch, PR #4 | Frischer Checkout geprüft (20/20 grün, Start mit leerer DB), gemergt | – |

**Reflexion:** Fachlich falsche Testfälle gab es keine, aber einen wertlosen (siehe oben). Erkannt haben wir das, weil wir uns gefragt haben, ob der Test überhaupt fehlschlagen kann.

## Weiterentwicklung nach K4

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 06.11. | Bearbeiten-Funktion für Reisen und Programmpunkte | `Aktualisieren()` in beiden Services (gemeinsames `UebernehmeWerte`, kein doppelter Code), Bearbeitungsmodus im Formular, 8 neue Tests (28 insgesamt). Das schliesst das fehlende "U" im CRUD | Der Reise-Fake gab beim Laden dieselbe Instanz zurück, ein vergessener `Update()`-Aufruf wäre nicht aufgefallen: Fake angepasst (Kopie wie die Datenbank), danach Gegenproben (Erledigt-Status überschreiben, `Update()` entfernen) |

## V-D Design Patterns (Observer)

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 06.11. | Wir nehmen V-A und V-D (Unterlage angehängt) | Die KI prüfte zuerst, ob ein Pattern ein echtes Problem löst, und zählte die Stellen: 7 manuelle Neuladen-Aufrufe im `MainWindow`. Entscheid: Observer | Ihr erster Vorschlag (Observer plus Strategy für eine Sortierung) war nach dem Lesen der Unterlage nicht haltbar: Strategy hätte erst ein künstliches Problem gebraucht. Verworfen |
| 06.11. | Observer umsetzen | `DatenGeaendert`-Event in beiden Services, `MainWindow` abonniert es, 10 neue Tests (38 insgesamt), Ende-zu-Ende-Test der App | Das Testskript der KI scheiterte zuerst: Die kopierte Datenbank war leer, weil die WAL-Datei fehlte, und die Programmpunkt-Auswahl geht nach dem Neuladen verloren. Fehler im Testwerkzeug, nicht in der App |

**Reflexion:**
- **Warum V-D:** Wir haben V-D gewählt, weil es machbar klang.
- **Gewähltes Pattern:** Observer, weil das Hauptfenster vorher an 7 Stellen von Hand neu laden musste und man das vergessen konnte. Heute gibt es nur einen Abonnenten.
- **Vorschlag der KI nicht übernommen:** Die KI hat zuerst zusätzlich Strategy für eine Sortierung vorgeschlagen, Factory Method wurde ebenfalls geprüft. Wir finden es gut, dass das verworfen wurde, weil es dafür in der App kein echtes Problem gab.

## V-A Security und Authentication

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 06.11. | V-A umsetzen (Unterlage angehängt, direkt mergen) | Zuerst Entwurf statt Code: Rollen und Rechte als Tabelle, Prüfung im Service, erster Benutzer wird Administrator (kein Standardkonto), Passwort-Hashing mit PBKDF2. Hash-Verfahren am aktuellen OWASP Password Storage Cheat Sheet nachgeprüft statt aus dem Gedächtnis übernommen | Veraltetes (MD5, SHA-1, wenige Iterationen) wurde nicht vorgeschlagen. Die Zahl 600 000 Iterationen war nach der Prüfung gegen die Quelle richtig |
| 06.11. | Passwort-Hashing und Rollen mit Tests | `PasswortHasher`, `Berechtigungen`, `BenutzerSitzung`, 25 Tests. Gegenproben (Recht aufgeweicht, Salt konstant): Tests schlugen fehl | – |
| 06.11. | Benutzer speichern und anmelden | `Benutzer`-Entity, Migration, `AuthService`, Login-Dialog, Benutzer anlegen, 18 Tests. Gleiche Meldung bei falschem Namen und falschem Passwort | – |
| 06.11. | Rechte in den Services erzwingen | Prüfung in jeder Service-Methode, 38 bestehende Tests mit Administrator-Sitzung angepasst, 10 neue Tests. Gegenproben (Prüfung entfernt): Tests schlugen fehl | – |
| 06.11. | Ende-zu-Ende-Test der Oberfläche | Skript steuerte die App wie ein Benutzer (34 Prüfungen: Ersteinrichtung, falsches Passwort, alle drei Rollen, Abmelden) und suchte die Passwörter in der Datenbankdatei: nicht gefunden | Zwei Fehler im Testskript, nicht in der App: `Pwd` ist in PowerShell ein Alias (alle "zufälligen" Passwörter waren gleich), und Dialoge mit Owner stehen im UI-Baum unter dem Hauptfenster. Ein echter Fund: Das Fenster war breiter als der Laptop-Bildschirm, "Abmelden" lag ausserhalb. Die Fenstergrösse wird jetzt begrenzt |
| 06.11. | Branch, PR #7, App starten und Administrator anlegen | 7 Commits in sinnvollen Schritten, Reviewer jtr120826 eingetragen, auf Wunsch direkt gemergt ([PR #7](https://github.com/jtr120826/voyage/pull/7)). Danach die App geöffnet, den ersten Administrator haben wir selbst angelegt | – |
| 06.11. | Warum muss das Passwort mindestens 10 Zeichen haben? | Die KI erklärte ehrlich: Die Unterlage nennt keine Mindestlänge, die 10 war ihre eigene Annahme (Länge schützt mehr als Zeichenregeln), nicht nachgeschlagen. Auf unseren Wunsch auf 8 gesenkt, eine Konstante (`AuthService.MindestlaengePasswort`), Tests blieben grün ([PR #8](https://github.com/jtr120826/voyage/pull/8)) | Die 10 war eine unbelegte Annahme der KI, die Entscheidung für 8 haben wir getroffen. Die Mindestlänge ist ein Kompromiss zwischen Sicherheit und Bedienbarkeit, keine feste Vorgabe |

**Reflexion:**
- **Warum V-A:** Wir haben V-A aus Interesse gewählt.
- **Hash-Verfahren:** PBKDF2-HMAC-SHA256, 600 000 Iterationen, Salt pro Passwort. Argon2id wäre laut OWASP die erste Wahl, braucht aber ein Fremdpaket. PBKDF2 ist in .NET eingebaut.
- **Hat die KI etwas Veraltetes vorgeschlagen?** Nein. Die Zahl 600 000 haben wir zusätzlich selbst auf der OWASP-Seite (Password Storage Cheat Sheet) nachgeschaut, sie entspricht der aktuellen Empfehlung.
- **Wo hätte in K0–K5 schon eine Berechtigungsprüfung hingehört?** Überall dort, wo Daten verändert werden: `Hinzufuegen`, `Aktualisieren`, `Loeschen` und `ErledigtUmschalten` in beiden Services, ab den ersten Schreibzugriffen (K1/K2). Auch die Bearbeiten-Funktion (PR #5) war ohne Prüfung für jeden offen. Eine Prüfung nur in der Oberfläche hätte nicht gereicht, weil die Services ohne Klick aufrufbar sind (siehe `ServiceBerechtigungTests`).
- **Offen gelassen (ehrlich):** Keine Sperre nach Fehlversuchen, unverschlüsselte Datenbankdatei, Daten gehören nicht einzelnen Benutzern. Steht so im README.

## K5 Git und Kollaboration

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 06.11. | K5-Unterlage angehängt: Aufgaben B1 bis B4 umsetzen | Die KI las die Folien und prüfte zuerst den Ist-Zustand, bevor sie etwas änderte: `git log --graph` zeigte K1 bis K4 schon als Branches mit Merge-Commits. Ein rückwirkendes Umbenennen wurde bewusst nicht gemacht, weil es den Verlauf auf dem Server hätte umschreiben müssen | – |
| 06.11. | .gitignore und Secrets prüfen (Prompt 3 der Folien, selbst ausgeführt) | Gesamte Historie durchsucht (Dateinamen und alle hinzugefügten Zeilen): kein Secret, keine Datenbank, nur `Data Source=app.db`. `.gitignore` nur ergänzt (IDE, Testergebnisse, SQLite, `appsettings.json`, Schlüsseldateien), nichts Bestehendes geändert | Der erste Suchbefehl scheiterte an einem ungültigen regulären Ausdruck (ein Fehler im Werkzeug, kein Fund). Mit einfacherem Muster wiederholt |
| 06.11. | Merge-Konflikt bewusst provozieren und lösen (Prompt 1 der Folien) | Dieselbe README-Zeile auf zwei Branches geändert. Git zeigte `<<<<<<< HEAD` (Version aus `main`) gegen `feature/k5-konflikt-b`. Erst verstanden, was sich gegenübersteht, dann entschieden: beide Änderungen kombiniert, weil sie sich nicht ausschliessen | – |
| 06.11. | Pull-Request-Text (Prompt 2 der Folien) | Beschreibung nach dem Schema Was, Warum, Worauf achten, mit konkreter Frage an den Reviewer (passt `*.db` in der `.gitignore`?) | – |
| 06.11. | Pull Request öffnen und mergen | PR #9 mit Beschreibung (Was, Warum, Worauf achten) und Reviewer jtr120826, auf unseren Wunsch direkt gemergt ([PR #9](https://github.com/jtr120826/voyage/pull/9)). Tests auf `main` danach grün (91) | Wieder ohne Review eines Teammitglieds (abwesend). Die KI hat bewusst keinen Review-Vermerk erfunden |

**Reflexion:**
- **Hat uns die KI beim Git-Verlauf geholfen oder behindert?** Sie hat uns geholfen, zum Beispiel beim Durchsuchen der ganzen Historie nach Secrets.
- **Ehrliche Lücke:** Alle Pull Requests wurden ohne Review gemerged. Anfangs war ein Teammitglied abwesend, später haben wir uns bewusst dagegen entschieden, weil unser Wissen für ein gutes Review nicht gereicht hätte. Das ist im README so festgehalten und nicht nachträglich beschönigt.

## Abgabe-Vorbereitung LB1 und LB2

| Datum | Prompt (kurz) | Nützlich | Korrigiert / falsch |
|---|---|---|---|
| 10.12. | Repo vor der Abgabe prüfen (Modulleitfaden als Vorlage) | Frischer Klon von GitHub statt der lokalen Kopie: Build ohne Warnungen, 91 von 91 Tests grün, Start mit leerer Datenbank direkt in die Ersteinrichtung, beide Migrationen angewendet, kein Standardkonto. Repo öffentlich, keine `bin/`, `obj/` oder Datenbank im Repo | `gh` war nicht angemeldet und ein PDF-Werkzeug fehlte. Sichtbarkeit anonym über die GitHub-Adresse geprüft, Leitfaden-Text mit `pypdf` ausgelesen |
| 10.12. | Kurzdokumentation erstellen | `Kurzdokumentation.md` entlang der sechs Kriterien des LB1-Rasters, Architekturentscheide mit Begründung, Vertiefungen mit Kriterium, bekannte Grenzen. Jede Aussage wurde gegen den Code geprüft ([PR #11](https://github.com/jtr120826/voyage/pull/11)) | Dabei im README zwei Ungenauigkeiten gefunden und korrigiert: Bei K4 standen 38 Tests, zum Abschluss von K4 waren es 20. Bei V-A fehlte der Verweis auf PR #7 |
| 10.12. | Demo und Fachgespräch vorbereiten | Ablauf für 5 Minuten mit Aufteilung im Team, Fragen mit Bezug auf unseren Code (nicht im Repo) | Antworten bewusst nur als Stichworte, damit wir im Gespräch in eigenen Worten antworten |
| 10.12. | Rückmeldung von Abu zum Übungsblatt prüfen und einarbeiten | Jeder Hinweis wurde am Code nachgeprüft, alle stimmten. Übernommen: Demo-Tipps (Beträge als ganze Zahl, kurze Benutzernamen), sieben zusätzliche Fachgespräch-Fragen, Fakten zum Supportende von EF Core 9. In der Kurzdokumentation vier bekannte Grenzen ergänzt ([PR #12](https://github.com/jtr120826/voyage/pull/12)) | Zwei Fehler der KI: Die Antwort auf die Web-API-Frage war zu einfach (drei Repositories statt einem, `Include` als versteckte Bedingung). Und die Aussage „kein Event bei unbekannter Id“ hatte sie ungeprüft aus dem README in die Kurzdokumentation übernommen, für `Loeschen` stimmt sie nicht. Den Code haben wir bewusst nicht mehr geändert, einen Tag vor Abgabe und Demo |
| 10.12. | Reflexionen überarbeiten (zweite Rückmeldung von Abu) | Die KI hat uns zu jedem Kapitel Fragen gestellt, wir haben sie beantwortet, und sie hat beim Formulieren geholfen. Ausserdem korrigiert: alle Pull Requests ohne Review statt nur #1 bis #8, „Teammitglied“ statt „Partner“, Du-Formulierungen in die Wir-Form gebracht. PR #10 bis #13 im README nachgetragen ([PR #13](https://github.com/jtr120826/voyage/pull/13)) |
| 10.12. | Kriterienraster LB1 von Ilias abgleichen | Das Raster ist neuer als der Modulleitfaden: Seit dem 20.11.2026 sind die Vertiefungen kein eigenes Kriterium mehr, und die Gewichte haben sich geändert. Kurzdokumentation angepasst, V-A der Schichtenarchitektur und V-D der Codequalität zugeordnet. Weil das Raster Fehlerbehandlung bei typischen Fehleingaben zum Soll zählt, Eingabeprüfung ergänzt (Beträge, Reihenfolge der Daten) und 12 Tests dazu geschrieben (103 insgesamt). Gegenprobe: Mit dem alten Einlesen schlugen die Tests für `1500,50` und `-5` fehl ([PR #14](https://github.com/jtr120826/voyage/pull/14)) | Die Kurzdokumentation aus PR #11 nannte noch die alten Gewichte aus dem Modulleitfaden, weil die KI das neuere Raster nicht kannte. Vorher hatte die KI geraten, den Code nicht mehr zu ändern. Mit dem Raster haben wir anders entschieden |
| 10.12. | Alles testen, was für die Demo morgen relevant ist | Ein Skript bediente die App per UI-Automation wie ein Benutzer, mit frischer Datenbank: 55 Prüfungen zu Ersteinrichtung, allen drei Rollen, Anlegen, Bearbeiten, Löschen, Erledigt, Budgetwarnung, Fehleingaben, Abmelden, falschem Passwort, Neustart und Passwort nicht im Klartext. Alle bestanden. Gegenprobe gegen die alte Version ohne Eingabeprüfung: 20 Prüfungen schlugen fehl, etwa weil `1'500` still als Budget 0 gespeichert wurde | Die KI hatte zuerst nur Build, Unit-Tests und den Start geprüft und das auch so gesagt. Erst auf unsere Nachfrage hat sie die Oberfläche getestet. Fehler im Testskript, nicht in der App: Das Meldungsfenster von Windows zeigte der UI-Automation keinen OK-Knopf, deshalb wurden Text und Schliessen über die Windows-API gelöst | Die Reflexionen waren vorher Entwürfe der KI. Wir haben sie durch unsere Antworten ersetzt und Einschätzungen gestrichen, die nicht von uns stammen |

## Verwendete NuGet-Pakete

| Paket | Version | Wozu | Auswahl und Prüfung |
|---|---|---|---|
| `Microsoft.EntityFrameworkCore.Sqlite` | 9.0.20 | ORM mit SQLite-Provider | In K2 von der KI nach den Folien eingebunden. Läuft auf .NET 10 |
| `Microsoft.EntityFrameworkCore.Design` | 9.0.20 | Migrationen erstellen (`dotnet ef`) | Nur zur Entwicklungszeit (`PrivateAssets=all`), kommt nicht in die ausgelieferte App |
| `SQLitePCLRaw.bundle_e_sqlite3` | 3.0.5 | Native SQLite-Bibliothek | Bewusst explizit referenziert: In K0 gab es eine Sicherheitswarnung zur älteren, indirekt mitgelieferten Version, deshalb auf eine neuere Version gepinnt |
| `xunit`, `xunit.runner.visualstudio` | 2.9.3, 3.1.5 | Unit Tests (K4) | Testframework aus den K4-Unterlagen |
| `Microsoft.NET.Test.Sdk` | 18.11.0 | Testausführung (`dotnet test`, Test-Explorer) | Gehört zu jedem .NET-Testprojekt |

**Bewusst kein Paket:** Kein Argon2-Paket für das Passwort-Hashing (PBKDF2 ist in .NET eingebaut, siehe V-A), kein AutoMapper (manuelles Mapping laut Auftrag K3), kein DI-Container (wenige Klassen, Zusammensetzung von Hand in `App.xaml.cs`). Jedes Fremdpaket ist zusätzlicher Code, dem wir vertrauen und den wir aktuell halten müssen.

## Gesamtreflexion LB1

**Wofür die KI am nützlichsten war**

Unser Team hatte nur sehr begrenztes Wissen, wie man überhaupt in ein solches Projekt startet: Was ist am Anfang wichtig, und auf welche Probleme können wir im Verlauf stossen? Da wir alle drei keinen Bezug zum Programmieren hatten, waren wir hier stark auf die Hilfe von KI angewiesen, in unserem Fall Claude.

Dasselbe gilt für den Code. Wir haben im Unterricht die Grundlagen gelernt, aber aus den Grundlagen ein ganzes Programm zu bauen, ist sehr schwierig. Wir mussten viel mit Claude bauen und konnten nur vereinzelt selbst etwas beitragen.

**Wo die KI falsch lag**

Ein Beispiel war die Passwortlänge bei V-A. Claude hat festgelegt, dass ein Passwort mindestens 10 Zeichen haben muss. Als wir nachgefragt haben warum, kam heraus, dass das nirgends in den Unterlagen steht und einfach eine eigene Annahme von Claude war. Wir haben uns dann selbst für 8 Zeichen entschieden. Seither ist uns bewusst, dass die KI auch Dinge festlegt, die wie Fakten aussehen, aber keine sind.

Ein zweites Beispiel war ein Test im K4. Dieser Test hätte mit dem Fake-Repository nie fehlschlagen können. Er wäre also immer grün gewesen, egal ob der Code stimmt, und hätte damit nichts geprüft. Gemerkt haben wir das selbst, und der Test wurde gestrichen. Daraus haben wir gelernt, dass man sich bei einem Test immer fragen muss, ob er überhaupt rot werden kann.

**Was wir selbst entschieden haben**

Wir haben uns gegen Reviews entschieden, weil unser Wissen für ein gutes Review nicht gereicht hätte. Und mit einem Claude den Code eines anderen Claude reviewen zu lassen, fühlte sich falsch an.

**Unser ehrliches Fazit**

Wir haben ein eher schlechtes Verständnis vom Code. Wie bereits gesagt, sind wir alle keine Programmierer und hatten auch kaum Wissen dazu. Für uns ist das Verständnis des Codes die grösste Herausforderung, und wir mussten viel Zeit dafür investieren. Vor allem, weil wir uns erst am Schluss des Projekts mit diesem Problem auseinandergesetzt haben. Da hatte das Ganze schon eine grosse Komplexität angenommen, was es nur noch schwieriger gemacht hat.

In einem nächsten Projekt würden wir deshalb den Code laufend mitanalysieren und uns von der KI Fragen dazu stellen lassen. Kein Mergen ohne Review, und wir würden versuchen, eigene Teile selbst zu schreiben.
