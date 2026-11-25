# Dokumentation der KI-Nutzung

## 1. Welche KI-Tools wurden verwendet?

Während meiner Projektarbeit „Schwimmbad-Kursplanung“ habe ich **ChatGPT von OpenAI** als KI-Werkzeug verwendet.

Ich habe ChatGPT hauptsächlich als Unterstützung beim Lernen, bei der Programmierung, bei der Fehlersuche und bei der schriftlichen Dokumentation eingesetzt.

Andere KI-Werkzeuge wie Claude, Gemini Copilot habe ich für dieses Projekt nicht verwendet.

## 2. Bei welchen Aufgaben wurde KI eingesetzt?

Ich habe ChatGPT in verschiedenen Phasen meiner Projektarbeit verwendet.

### 2.1 Datenbank Dokumentation

ChatGPT hat mich bei der schriftlichen Dokumentation meines Datenbankdesigns unterstützt.
Die Datenbankstruktur, die SQL-Tabellen und das ER-Diagramm habe ich selbst erstellt. Die KI hat mir hauptsächlich dabei geholfen, mein vorhandenes Datenbankdesign verständlich zu beschreiben.

### 2.2 Entwicklung der grafischen Benutzeroberfläche (GUI)

Ein wichtiger Teil meiner Projektarbeit war die Entwicklung einer grafischen Benutzeroberfläche.

Zuerst habe ich mit Figma selbst einen Papierprototyp mit vier Ansichten erstellt:

1. Dashboard
2. Kursverwaltung
3. Teilnehmerverwaltung
4. Kursleiterverwaltung

Anschließend habe ich die Benutzeroberfläche mit WPF (Windows Presentation Foundation) und XAML in Visual Studio umgesetzt.

ChatGPT hat mich dabei unterstützt, den XAML-Code für Fenster, Schaltflächen, Tabellen, Eingabefelder und Auswahlfelder zu erstellen.

Außerdem hat mir ChatGPT erklärt, wie XAML und C# miteinander verbunden werden:

- **XAML:** Hier wird das Aussehen der Benutzeroberfläche festgelegt, zum Beispiel Fenster, Farben, Schaltflächen, Tabellen und Eingabefelder.
- **C#:** Hier wird die Funktionalität programmiert, also was passiert, wenn ein Benutzer eine Schaltfläche anklickt oder Daten eingibt.
- **Click-Ereignisse:** Mit einem Eintrag wie `Click="btnKursLoeschen_Click"` wird eine Schaltfläche mit einer bestimmten C#-Methode verbunden.

Ein Beispiel aus meinem Projekt ist die Schaltfläche „Kursleiter löschen“. In der XAML-Datei wird die Schaltfläche gestaltet und mit einer C#-Methode verbunden. In dieser Methode wird geprüft, ob ein Kursleiter ausgewählt wurde. Danach wird eine Bestätigung verlangt und der ausgewählte Kursleiter wird aus der Datenbank gelöscht. Anschließend werden die Tabellen aktualisiert.

Auch die Verbindung zwischen Auswahlfeldern und der Datenbank habe ich mit Unterstützung der KI umgesetzt. Beispielsweise werden Kursleiter und Schwimmkurse aus der Datenbank geladen und in ComboBoxen angezeigt. Nach der Auswahl werden die jeweiligen IDs ausgelesen und in der Zuordnungstabelle gespeichert.

## 3. Welche Prompts wurden verwendet? (Mindestens drei Beispiele)

Im Folgenden stehen drei Beispiele für Prompts, die ich während der Projektarbeit verwendet habe.

### Prompt 1: Funktionale Anforderungen erstellen

„Ich möchte eine Anwendung zur Verwaltung eines Schwimmbads entwickeln. Die Anwendung soll Kurse, Teilnehmer und Kursleiter verwalten. Erstelle mindestens zehn funktionale Anforderungen für dieses Projekt. Die Anforderungen sollen verständlich und konkret formuliert sein.“

**Verwendung des Ergebnisses:**

ChatGPT hat verschiedene funktionale Anforderungen vorgeschlagen. Ich habe die Vorschläge geprüft, fünf Anforderungen ausgewählt und diese für mein Projekt angepasst.

### Prompt 2: Datenbankdesign dokumentieren

„Ich habe bereits ein eigenes Datenbankdesign für meine Schwimmbad-Kursverwaltung erstellt. Hilf mir dabei, mein bestehendes Datenbankdesign verständlich und strukturiert zu dokumentieren. Erstelle kein neues Datenbankdesign und ändere meine Tabellenstruktur nicht. Unterstütze mich ausschließlich bei der schriftlichen Dokumentation und bei der verständlichen Erklärung meiner bereits erstellten Datenbank.“

**Verwendung des Ergebnisses:**

ChatGPT hat mir bei der Beschreibung meiner Tabellen, Spalten, Datentypen und Beziehungen geholfen. Die Datenbank und das ER-Diagramm habe ich selbst erstellt.

### Prompt 3: Unterstützung bei der WPF-Programmierung

„Ich entwickle eine WPF-Anwendung in C# zur Verwaltung eines Schwimmbads. Ich möchte eine grafische Benutzeroberfläche mit Dashboard, Kursverwaltung, Teilnehmerverwaltung und Kursleiterverwaltung erstellen. Erkläre mir, wie ich die Fenster mit XAML gestalten und mit C# verbinden kann. Zeige mir die notwendigen Codes und erkläre, was die einzelnen Methoden machen.“

**Verwendung des Ergebnisses:**

ChatGPT hat mir bei der Erstellung der Benutzeroberfläche und der Verbindung zwischen XAML und C# geholfen. Ich habe die vorgeschlagenen Codes schrittweise eingefügt und getestet.

## 4. Beispiel für die Verwendung mehrerer Prompts (erster und verbesserter Prompt)

Während der Entwicklung der Kursleiterverwaltung habe ich nicht nur einen einzigen Prompt verwendet. Ich habe die Anfrage schrittweise präzisiert, damit die KI besser auf meine Anforderungen eingehen konnte.

### 4.1 Erster Prompt

„Ich möchte eine Kursleiterverwaltung für mein Schwimmbadprojekt mit WPF und C# erstellen. Hilf mir dabei, die Verwaltung zu programmieren.“

**Ergebnis:**

Die Anfrage war noch sehr allgemein. Es war nicht genau festgelegt, welche Funktionen benötigt werden und wie die Umsetzung erfolgen soll.

### 4.2 Verbesserter Prompt

„Ich entwickle eine WPF-Anwendung in C# zur Verwaltung eines Schwimmbads. Die Kursleiterverwaltung soll folgende Funktionen enthalten:

1. Kursleiter anlegen.
2. Alle Kursleiter anzeigen.
3. Kursleiter bearbeiten.
4. Kursleiter löschen.
5. Kursleiter einem Schwimmkurs zuordnen.
6. Alle Kursleiter-Kurs-Zuordnungen anzeigen.

Bitte unterstütze mich Schritt für Schritt. Erkläre genau, in welche Datei der Code eingefügt werden muss, ob vorhandener Code ersetzt oder neuer Code hinzugefügt werden soll und was jede Methode macht. Berücksichtige meine vorhandene SQL-Datenbank und warte nach jedem Schritt auf meine Bestätigung, bevor du mit dem nächsten Schritt fortfährst.“

### 4.3 Unterschied zwischen den Prompts

Der erste Prompt war allgemein und enthielt nur die grundlegende Idee.

Der verbesserte Prompt enthielt dagegen konkrete Anforderungen und beschrieb genau, wie die Unterstützung erfolgen sollte.

Dadurch konnte ChatGPT gezieltere Codevorschläge machen und mir erklären, wie die einzelnen Funktionen in meinem bestehenden Projekt umgesetzt werden.

Ich habe die vorgeschlagenen Lösungen schrittweise eingefügt, getestet und bei Bedarf angepasst.

## 5. Welche KI-generierten Inhalte wurden übernommen, modifiziert oder verworfen?

Nicht alle Vorschläge der KI wurden unverändert übernommen. Ich habe die Ergebnisse geprüft und entschieden, welche Inhalte zu meinem Projekt passen.

### 5.1 Übernommene Inhalte

Folgende KI-generierte Inhalte habe ich übernommen:

- XAML-Grundstrukturen für die WPF-Fenster.
- Vorschläge für Schaltflächen, Tabellen, Eingabefelder und ComboBoxen.
- Eingabeüberprüfungen und Fehlermeldungen.
- Erklärungen zur Verbindung zwischen XAML und C#.

Diese Inhalte haben mir geholfen, die verschiedenen Funktionen meiner Anwendung umzusetzen.

### 5.2 Modifizierte Inhalte

Einige Vorschläge habe ich an meines Projekts angepasst.

Beispiele:

- Die WPF-Oberfläche habe ich entsprechend meinem selbst erstellten Figma-Prototyp gestaltet.
- Die Kursleiter-ComboBox habe ich so angepasst, dass Vorname und Nachname gemeinsam angezeigt werden.
- Die Löschmethoden habe ich erweitert, damit auch die zugehörigen Datensätze in den Zwischentabellen entfernt werden.
- Die Tabellen habe ich so eingerichtet, dass sie nach dem Speichern, Bearbeiten und Löschen automatisch aktualisiert werden.

### 5.3 Verworfene Inhalte

Nicht alle Vorschläge der KI habe ich übernommen.

Ein Beispiel war der Vorschlag, den Button „Kursleiter bearbeiten“ zu entfernen, weil diese Funktion zunächst nicht zu den fünf ausgewählten Hauptanforderungen gehörte.

Ich habe mich bewusst dagegen entschieden und die Bearbeitungsfunktion zusätzlich programmiert, weil ich diese Funktion für meine Anwendung sinnvoll fand.

Außerdem habe ich Codevorschläge angepasst oder nicht verwendet, wenn sie nicht zu meiner vorhandenen Projektstruktur oder Datenbank passten.

## 6. Reflexion: Was habe ich durch den KI-Einsatz gelernt?

Durch die Verwendung von ChatGPT habe ich während meiner Projektarbeit viele neue Kenntnisse erworben.

Besonders viel habe ich über die Entwicklung grafischer Benutzeroberflächen mit WPF gelernt.

Ich kann jetzt besser unterscheiden, welche Aufgaben in XAML und welche in C# programmiert werden. Ich habe gelernt, wie man mit XAML Fenster gestaltet, Schaltflächen erstellt, Tabellen einbindet und Eingabefelder sowie Auswahlfelder verwendet.

Außerdem habe ich verstanden, wie man eine GUI mit C# verbindet. Ich kann jetzt nachvollziehen, wie eine Schaltfläche über ein Click-Ereignis eine C#-Methode aufruft und dadurch eine bestimmte Funktion ausführt.


Zusätzlich habe ich gelernt:

- wie man eine GUI mit C# verbindet
- Wie Daten in DataGrids angezeigt werden.
- Wie ComboBoxen mit Daten aus einer Datenbank gefüllt werden.

**Mein persönliches Fazit:**

ich verstanden, wie man eine grafische Benutzeroberfläche mit WPF und XAML erstellt, sie mit C# verbindet und über C# auf eine SQL-Datenbank zugreift.

Ich habe außerdem gelernt, KI-Ergebnisse kritisch zu prüfen, an die eigenen Anforderungen anzupassen und durch eigene Tests zu überprüfen. Dadurch konnte ich nicht nur mein Projekt fertigstellen, sondern auch meine Kenntnisse in C#, WPF verbessern.