# RCGAccess – Accessibility mod for River City Girls

**English** · [Deutsch weiter unten](#deutsch)

RCGAccess makes the beat 'em up **[River City Girls](https://store.steampowered.com/app/1049320/River_City_Girls/)** (Steam, PC) playable for blind and visually impaired players. The mod reads menus, dialogs and pop-ups in the game's language, through the modern Windows OneCore voices, classic SAPI voices or your own screen reader. It adds orientation sounds for enemies, exits, items and health, and a navigator that guides you to doors and goals.

> **Pre-release (beta), 0.6.0.** Tested into the fourth area (Downtown), up to and including the boss Abobo, with version 0.5.4. What is new in 0.6.0, and everything from Ocean Heights on, was built from the game files and has not been played yet. Bug reports are welcome, see [Reporting bugs](#reporting-bugs).

## About the game

River City Girls (WayForward, 2019) is a side-scrolling beat 'em up with role-playing elements and a spin-off of the classic River City / Kunio-kun series. When their boyfriends Kunio and Riki are kidnapped, the high school girls Kyoko and Misako fight their way through six districts of River City to get them back. You beat up gangs with combos, throws, weapons and special moves, level up and learn new moves, buy items in shops, take on side quests and recruit defeated enemies as helpers. The story is told in manga panels and anime cutscenes; play alone or in local co-op for two.

Only for **River City Girls** (2019). River City Girls Zero and River City Girls 2 are not supported.

## Download

Get the ready-to-use build from **[Releases](../../releases)**: `RCGAccess_<version>.zip`. You do not need the source code in this repository to play.

## Features

- **Speech output (choice in the mod menu):**
  - OneCore (default): the modern Windows voices.
  - SAPI: classic SAPI voices, including 32-bit voices such as Eloquence.
  - Screen reader: NVDA, JAWS, ZDSR, System Access, ZoomText and others speak with their own voice and rate, also on the braille display. Without a running screen reader, OneCore speaks.
- **Speech:** menus with value and position, options, toggles, dialogs and speech bubbles, narration, tutorials, pop-ups, rewards and the game over choice. The mod detects the game language and picks a matching voice automatically.
- **Phone (pause menu):** every page, with a hint for LT and RT.
  - Character: level, experience, inventory with effects.
  - Map: areas, mission goals, quests with location.
  - Moves: full button sequence of every move.
  - Recruits.
- **Enemies:**
  - Radar as an echo sounder: one tone from the side of the nearest enemy, slow when far away, faster and faster as it comes closer. Low tone = not on your line, high tone = on your line, very bright short tone = close enough and in front of you (a hit lands now). Quieter = less energy.
  - Attack warning, triad on defeat, enemy count on a button.
  - Recruits: calling your helper (LT) is announced with its hearts, or why it cannot come yet.
  - Armed and begging enemies are announced, with help for recruiting.
- **Navigator:**
  - Beacon tones to exits, doors, shops, people and items. The right stick selects the target.
  - Guided navigation (right stick press): you walk yourself; a guide tone from the side to walk to (lower = you are too far down, higher = too far up) and spoken hints for every stretch, jumps and abysses.
  - Automatic guiding (left stick press) with a path finder; runs on long stretches, jumps onto furniture and across abysses with a run-up, climbs, and can walk straight through the door.
  - Quest areas (walk-in spots that start a conversation) and Sabu statues are targets too.
  - Walls and obstacles sound different.
  - Dead end hints ("You can't go further right …").
  - Knows the complete room map, the locked doors and the next step of the story, also where the phone map shows no marker. Shift+F3 tells the step and the way.
- **Health and pickups:** tones for damage, healing and low health. Pickups and money are announced. Boss health is announced in steps.
- **Shops:** your money is announced on opening and after each purchase; items you cannot afford are marked.
- **Bosses:** own locator sound (in the air, on your line, can be hit now), announced boss moves; with Hibari a calculated spot for the homing needle and guidance to her while she is stunned (left stick); with Noize a tone into the gap between the flying notes.
- **Bus stops and side quests:** the bus menu is spoken (stops, prices, map markers); Sabu statues, Godai's fancy cars and quest areas such as the car crusher are navigator targets, with hit feedback.
- **Assists** (optional, freely combinable): invulnerable, half damage, health never below 1, more damage to bosses up to one hit per fight phase, easier Hibari, easier Noize, slower car crusher.
- **Videos described:** short sentences tell what the comic scenes, the intro and the boss entrances show.
- **On Demand Scene Description** (optional): at the press of a key the game pauses and an AI on your own PC describes the picture. No picture is sent to the internet. See [below](#scene-description).
- **Controls announcement** when you first play and any time in the mod menu, with the buttons really set in the game.
- **Mod menu (F11)** with submenus: every feature can be switched on or off, features with their own sound play it, "Listen to all sounds" explains all sounds. It opens on the first start, before the game begins. The menu is also shown on screen (entries, values, the selected entry and its help) for sighted helpers.

<a id="scene-description"></a>
## On Demand Scene Description

Off by default. Turn it on at the main level of the mod menu, choose a model (LFM3, 1.25 GB, faster, recognition errors are quite possible; or Qwen, 3.3 GB, more accurate, but slower depending on your PC), confirm the download and accept the license. The model is shared by all mods by Grybyx. In the game: Shift+F11, or press both sticks and add LB and RB. The game pauses, the description is spoken, any key continues. The description can be wrong.

## Installation

1. Extract `RCGAccess_<version>.zip` into the game folder, the one containing `RiverCityGirls.exe`. On Steam this is usually `C:\Program Files (x86)\Steam\steamapps\common\River City Girls`.
2. Start the game normally. The mod loader BepInEx sets itself up on the first start.
3. The mod says "RCGAccess … loaded" and opens its menu. "Save and close" starts the game.

**Requirements:** Windows 10 or 11 and .NET Framework 4 (included in Windows). For OneCore a Windows voice in the game language, for SAPI a SAPI voice; with the screen reader setting your screen reader speaks.

**Uninstall:** delete `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version`, `changelog.txt` and the folders `BepInEx` and `RCGAccess`.

## Controls (short)

| Controller | Function |
| --- | --- |
| Press right stick briefly | Guided navigation on/off (you walk) |
| Press left stick | Automatic guiding on/off (instead of the game's taunt, switchable) |
| Hold right stick | Beacon on/off |
| Right stick up / down | Previous / next target |
| Right stick left / right | Room with exits / status |
| View (chosen automatically) | Number of enemies |

| Keyboard | Function |
| --- | --- |
| F11 | Mod menu |
| Ctrl alone or F10 / F9 | Stop speech / repeat |
| F2 / F3 / F4 | Read screen / repeat selection / button hints |
| Shift+F3 | Next step of the story, way, quests, statues left |
| Shift+F11 | Describe the scene (when switched on) |
| F5 / Shift+F5 / Ctrl+F5 | Status / room with exits / enemies |
| F6 / Shift+F6 | Direction to target / tone test |
| F8 / Ctrl+F8 / Alt+F8 | Beacon / automatic guiding / guided navigation |

The full manual is included in the download: `RCGAccess_README.txt` (English and German). Version history: [CHANGELOG.md](CHANGELOG.md).

<a id="reporting-bugs"></a>
## Reporting bugs

After playing, run `RCGAccess_Daten_sammeln.bat` in the game folder. It puts a ZIP with logs on your desktop. Attach it to an [issue](../../issues), with one sentence about the problem and roughly when it happened.

## Building

`build.sh` compiles with Roslyn from PowerShell 7. It needs the game's `Managed` DLLs (`GAME_MANAGED`) and BepInEx 5.4.23 (`BEPINEX_CORE`). The scene description helper (`scene`) is built with Mono's `mcs`; its `catalog.json` is an unchanged copy from [grybyx/SceneAI](https://github.com/grybyx/SceneAI). The game's DLLs are not part of this repository. The release also contains `prism.dll` (Windows x64) from the [Prism releases](https://github.com/ethindp/prism/releases).

## License and credits

- RCGAccess is released under the [MIT License](LICENSE). © 2026 Grybyx
- Speech output through [Prism](https://github.com/ethindp/prism) by Ethin Probst (MPL-2.0).
- The download contains [BepInEx](https://github.com/BepInEx/BepInEx) (LGPL-2.1), [UnityDoorstop](https://github.com/NeighTools/UnityDoorstop) (LGPL-2.1), [HarmonyX](https://github.com/BepInEx/HarmonyX) (MIT) and [Prism](https://github.com/ethindp/prism) (MPL-2.0). See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- River City Girls © WayForward / Arc System Works. This is an unofficial fan mod, not affiliated with the rights holders.

**Links:** [More Accessibility Mods by Grybyx](https://github.com/grybyx/) · [Donation](https://buymeacoffee.com/blindretrogamer/)

---

<a id="deutsch"></a>
# RCGAccess – Accessibility Mod für River City Girls

RCGAccess macht das Beat 'em up **[River City Girls](https://store.steampowered.com/app/1049320/River_City_Girls/)** (Steam, PC) für blinde und sehbehinderte Spielerinnen und Spieler spielbar. Der Mod liest Menüs, Dialoge und Einblendungen in der Sprache des Spiels vor, wahlweise mit den modernen Windows-Stimmen (OneCore), klassischen SAPI-Stimmen oder über deinen Screenreader. Dazu kommen Orientierungstöne für Gegner, Ausgänge, Gegenstände und Gesundheit sowie ein Navigator, der dich zu Türen und Zielen führt.

> **Vorabversion (Beta), 0.6.0.** Getestet ist das Spiel bis in das vierte Gebiet (Downtown), einschließlich des Bosses Abobo, mit Version 0.5.4. Das Neue in 0.6.0 und alles ab Ocean Heights ist aus den Spieldateien entwickelt und noch nicht durchgespielt. Fehlerberichte sind willkommen, siehe [Fehler melden](#fehler-melden).

## Über das Spiel

River City Girls (WayForward, 2019) ist ein seitlich scrollendes Beat 'em up mit Rollenspiel-Elementen und ein Ableger der klassischen River-City- bzw. Kunio-kun-Reihe. Als ihre Freunde Kunio und Riki entführt werden, prügeln sich die Schülerinnen Kyoko und Misako durch sechs Stadtteile von River City, um sie zurückzuholen. Du kämpfst gegen Banden mit Kombos, Würfen, Waffen und Spezialangriffen, steigst im Level auf, lernst neue Techniken, kaufst in Läden ein, erledigst Nebenaufgaben und rekrutierst besiegte Gegner als Helfer. Erzählt wird in Manga-Bildern und Anime-Zwischensequenzen; gespielt wird allein oder zu zweit an einem PC.

Nur für **River City Girls** (2019). River City Girls Zero und River City Girls 2 werden nicht unterstützt.

## Download

Die fertige Version gibt es unter **[Releases](../../releases)**. Die Datei heißt `RCGAccess_<Version>.zip`. Der Quellcode in diesem Repository ist für das Spielen nicht nötig.

## Funktionen

- **Sprachausgabe (Auswahl im Mod-Menü):**
  - OneCore (Standard): die modernen Windows-Stimmen.
  - SAPI: klassische SAPI-Stimmen, auch 32-Bit-Stimmen wie Eloquence.
  - Screenreader: NVDA, JAWS, ZDSR, System Access, ZoomText und andere sprechen mit eigener Stimme und eigenem Tempo, auch auf der Braillezeile. Läuft kein Screenreader, spricht OneCore.
- **Sprache:** Menüs mit Wert und Position, Optionen, Schalter, Dialoge und Sprechblasen, Erzähltexte, Tutorials, Einblendungen, Belohnungen und Game-Over-Auswahl. Der Mod erkennt die Spielsprache und nimmt automatisch eine passende Stimme.
- **Handy (Pausemenü):** alle Seiten mit Hinweis auf LT und RT.
  - Charakter: Level, Erfahrung, Inventar mit Wirkung.
  - Karte: Gebiete, Missionsziele, Aufgaben mit Ort.
  - Bewegungen: komplette Tastenfolge jeder Technik.
  - Rekruten.
- **Gegner:**
  - Radar als Echolot: ein Ton von der Seite des nächsten Gegners, langsam, wenn er weit weg ist, immer schneller, je näher er kommt. Tiefer Ton = nicht auf deiner Linie, hoher Ton = auf deiner Linie, sehr heller kurzer Ton = nah genug und vor dir (ein Schlag trifft jetzt). Leiser = weniger Energie.
  - Angriffswarnung, Dreiklang beim Sieg, Ansage der Anzahl auf Knopfdruck.
  - Rekruten: Das Herbeirufen (LT) wird mit Herzen angesagt, oder warum er noch nicht kommen kann.
  - Bewaffnete und bettelnde Gegner werden angesagt, mit Hilfe beim Rekrutieren.
- **Navigator:**
  - Peiltöne zu Ausgängen, Türen, Läden, Personen und Gegenständen. Der rechte Stick wählt das Ziel.
  - Geführte Navigation (rechten Stick drücken): Du läufst selbst; ein Ortungston aus der Richtung, in die du gehen sollst (tiefer = du bist zu weit unten, höher = zu weit oben), und Ansagen für jedes Wegstück, Sprünge und Abgründe.
  - Automatisches Hinführen (linken Stick drücken) mit Wegfinder; rennt auf langen Strecken, springt auf Möbel und mit Anlauf über Abgründe, klettert und geht auf Wunsch direkt durch die Tür.
  - Aufgabenbereiche (Stellen, an denen beim Hineinlaufen ein Gespräch beginnt) und Sabu-Statuen sind ebenfalls Ziele.
  - Wände und Hindernisse klingen unterschiedlich.
  - Hinweis bei Sackgassen („Hier geht es nicht weiter nach rechts …“).
  - Kennt die vollständige Raumkarte, die verschlossenen Türen und den nächsten Schritt der Geschichte, auch wo die Handy-Karte keine Markierung zeigt. Umschalt+F3 nennt Schritt und Weg.
- **Gesundheit und Fundstücke:** Töne bei Schaden, Heilung und niedriger Gesundheit. Ansage von Eingesammeltem und Geld. Bossenergie in Schritten.
- **Läden:** Ansage des eigenen Geldes beim Öffnen und nach jedem Kauf, zu teure Waren werden genannt.
- **Bosse:** eigenes Ortungsgeräusch (in der Luft, auf deiner Linie, jetzt treffbar), Ansage der Boss-Angriffe; bei Hibari eine berechnete Stelle für die Zielnadel und Hinführen zu ihr, solange sie benommen ist (linker Stick); bei Noize ein Ton in die Lücke zwischen den fliegenden Noten.
- **Bushaltestellen und Nebenaufgaben:** Das Bus-Menü wird gesprochen (Haltestellen, Preise, Kartenmarkierungen); Sabu-Statuen, Godais schicke Autos und Aufgabenbereiche wie die Schrottpresse sind Navigator-Ziele, mit Treffer-Rückmeldung.
- **Hilfen** (wählbar, frei kombinierbar): unverwundbar, halber Schaden, Gesundheit bleibt bei mindestens 1, mehr Schaden an Bossen bis zu einem Treffer pro Kampfphase, leichtere Hibari, leichtere Noize, langsamere Schrottpresse.
- **Videos werden beschrieben:** Kurze Sätze sagen, was in den Comic-Szenen, im Vorspann und beim Auftritt der Bosse zu sehen ist.
- **Szenenbeschreibung auf Abruf** (wählbar): Auf Tastendruck hält das Spiel an, und eine KI auf deinem eigenen PC beschreibt das Bild. Es geht kein Bild ins Internet. Siehe [unten](#szenenbeschreibung).
- **Steuerungsansage** beim ersten Spielbeginn und jederzeit im Mod-Menü, mit den Tasten, die im Spiel wirklich eingestellt sind.
- **Mod-Menü (F11)** mit Untermenüs: Alle Funktionen lassen sich einzeln schalten, jede Funktion mit eigenem Ton spielt ihn vor, „Alle Töne anhören“ erklärt alle Töne. Beim ersten Start öffnet sich das Menü, bevor das Spiel beginnt. Das Menü ist auch auf dem Bildschirm zu sehen (Einträge, Werte, gewählter Eintrag mit Hilfe), für sehende Helfer.

<a id="szenenbeschreibung"></a>
## Szenenbeschreibung auf Abruf

Zunächst aus. Auf der Hauptebene des Mod-Menüs einschalten, Modell wählen (LFM3, 1,25 GB, schneller, Erkennungsfehler sind durchaus möglich; oder Qwen, 3,3 GB, genauer, je nach Rechnerleistung aber auch langsamer), Download bestätigen und Lizenz annehmen. Alle Mods by Grybyx benutzen das Modell gemeinsam. Im Spiel: Umschalt+F11, oder beide Sticks drücken und LB und RB dazu. Das Spiel hält an, die Beschreibung wird gesprochen, eine beliebige Taste macht weiter. Die Beschreibung kann falsch sein.

## Installation

1. Den Inhalt von `RCGAccess_<Version>.zip` in den Spielordner entpacken, also dorthin, wo `RiverCityGirls.exe` liegt. Bei Steam ist das meist `C:\Program Files (x86)\Steam\steamapps\common\River City Girls`.
2. Das Spiel normal starten. Der Mod-Loader BepInEx richtet sich beim ersten Start ein.
3. Der Mod sagt „RCGAccess … geladen“ und öffnet sein Menü. Mit „Speichern und schließen“ geht es ins Spiel.

**Voraussetzungen:** Windows 10 oder 11 und .NET Framework 4 (ist bei Windows dabei). Für OneCore eine Windows-Stimme in der Spielsprache, zum Beispiel Microsoft Katja oder Hedda, für SAPI eine SAPI-Stimme; mit der Einstellung Screenreader spricht dein Screenreader.

**Deinstallation:** `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version`, `changelog.txt` sowie die Ordner `BepInEx` und `RCGAccess` löschen.

## Steuerung (Kurzfassung)

| Controller | Funktion |
| --- | --- |
| Rechten Stick kurz drücken | Geführte Navigation an/aus (du läufst) |
| Linken Stick drücken | Automatisches Hinführen an/aus (statt Verhöhnung, abschaltbar) |
| Rechten Stick halten | Peilton an/aus |
| Rechter Stick hoch / runter | Vorheriges / nächstes Ziel |
| Rechter Stick links / rechts | Raum mit Ausgängen / Status |
| Ansicht (automatisch gewählt) | Anzahl der Gegner |

| Tastatur | Funktion |
| --- | --- |
| F11 | Mod-Menü |
| Strg allein oder F10 / F9 | Sprache stoppen / wiederholen |
| F2 / F3 / F4 | Bildschirm lesen / Auswahl wiederholen / Tastenhinweise |
| Umschalt+F3 | Nächster Schritt der Geschichte, Weg, Quests, fehlende Statuen |
| Umschalt+F11 | Szene beschreiben (wenn eingeschaltet) |
| F5 / Umschalt+F5 / Strg+F5 | Status / Raum mit Ausgängen / Gegner |
| F6 / Umschalt+F6 | Richtung zum Ziel / Tontest |
| F8 / Strg+F8 / Alt+F8 | Peilton / automatisches Hinführen / geführte Navigation |

Die vollständige Anleitung liegt im Download: `RCGAccess_README.txt` (Englisch und Deutsch). Versionsgeschichte: [CHANGELOG.md](CHANGELOG.md).

## Fehler melden

Nach dem Spielen `RCGAccess_Daten_sammeln.bat` im Spielordner starten. Die Datei legt eine ZIP mit Protokollen auf den Desktop. Diese ZIP bitte zusammen mit einem Satz zum Problem und der ungefähren Uhrzeit als [Issue](../../issues) einreichen.

## Selbst bauen

`build.sh` kompiliert mit Roslyn aus PowerShell 7. Dafür werden die `Managed`-DLLs des Spiels (`GAME_MANAGED`) und BepInEx 5.4.23 (`BEPINEX_CORE`) gebraucht. Das Hilfsprogramm der Szenenbeschreibung (`scene`) entsteht mit `mcs` von Mono; seine `catalog.json` ist eine unveränderte Kopie aus [grybyx/SceneAI](https://github.com/grybyx/SceneAI). Die DLLs des Spiels sind nicht im Repository enthalten. Das Release enthält zusätzlich `prism.dll` (Windows x64) aus den [Prism-Releases](https://github.com/ethindp/prism/releases).

## Lizenz und Dank

- RCGAccess steht unter der [MIT-Lizenz](LICENSE). © 2026 Grybyx
- Sprachausgabe über [Prism](https://github.com/ethindp/prism) von Ethin Probst (MPL-2.0).
- Der Download enthält [BepInEx](https://github.com/BepInEx/BepInEx) (LGPL-2.1), [UnityDoorstop](https://github.com/NeighTools/UnityDoorstop) (LGPL-2.1), [HarmonyX](https://github.com/BepInEx/HarmonyX) (MIT) und [Prism](https://github.com/ethindp/prism) (MPL-2.0). Details stehen in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- River City Girls © WayForward / Arc System Works. Dies ist ein inoffizieller Fan-Mod ohne Verbindung zu den Rechteinhabern.

**Links:** [Weitere Accessibility Mods by Grybyx](https://github.com/grybyx/) · [Donation](https://buymeacoffee.com/blindretrogamer/)
