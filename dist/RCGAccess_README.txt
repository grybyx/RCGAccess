RCGAccess – Accessibility mod for River City Girls
Version 0.6.0 (beta)

English first, Deutsch weiter unten.
All earlier versions / alle früheren Versionen: https://github.com/grybyx/RCGAccess/blob/main/CHANGELOG.md


NEW IN VERSION 0.6.0
- The way through the story: the mod now knows the complete room map of the game, every locked door and the next
  step of the story, even where the phone map shows no marker (for example after Abobo). The navigator puts that
  door first, and Shift+F3 tells the next step, the way with its rooms, and how many Sabu statues are left and
  where the nearest one is.
- Bus stops are suggested only when riding is clearly shorter than walking.
- Boss Noize: her moves are announced; during her song a tone leads you into the gap between the notes. Bosses
  Misuzu, Yamada, Abobo, Sabuko, Hasebe and Mami: moves are announced in clear words with a tip the first time,
  then short.
- Videos are described: comic scenes, intro and boss entrances (can be switched off).
- On Demand Scene Description (new, optional, off): at the press of a key the game pauses and an AI on your own PC
  describes the picture.
- Controls announcement when you first play, also in the mod menu ("Announce the controls").
- Assists are separate switches that can be combined: invulnerable, half damage, health never below 1, easier
  Hibari, easier Noize, slower car crusher. Your previous choice is kept.
- Third radar tone: very bright and short = the enemy is on your line, close enough and in front of you.
- Warning tone and announcement at lasers, electrified floor and dangerous theme park rides. The golden mayor
  statue and the red-haired snitches (side quests) are named.
- The game sound can no longer stay lowered when a voice does not report its end. Alt+F4 always ends the game. The
  text log is written only with the detailed log on.
- One manual in English and German: RCGAccess_README.txt.


INSTALLATION
1. Extract the ZIP into the game folder (the folder containing RiverCityGirls.exe,
   on Steam usually C:\Program Files (x86)\Steam\steamapps\common\River City Girls).
2. Start the game. The mod loader BepInEx sets itself up on the first start, which may take a few seconds longer.
3. On the first start the mod says "RCGAccess 0.6.0 loaded" and opens its mod menu before the game continues.
   "Save and close" starts the game.

Requirements: Windows 10 or 11 with .NET Framework 4 (included in Windows) and a voice in the game language:
a Windows voice for OneCore (Settings, Time & language, Speech), or a SAPI voice for SAPI. With the setting
Screen reader, your screen reader speaks. The mod always speaks the game language with a matching voice; languages without
mod texts get English mod texts.


MOD MENU (F11)
The game is paused while the menu is open.
- Select entry: arrow up/down, d-pad or left stick up/down
- Change value: arrow left/right, d-pad left/right
- Toggle, activate or open a submenu: Enter, Space or A
- Explain entry: F1 or Y
- Back from a submenu: Backspace or B (or the entry "Back")
- Discard and close: Backspace or B in the main menu
- Save and close: F11 or Start
- Ctrl alone stops speech, also in the menu.

Main menu:
- Speech and voice: mod language, speech output (OneCore, SAPI or screen reader), voice for the current language,
  speech rate, speech volume.
- Reading: menus, dialogs, chatter, tutorials and pop-ups, room announcement, describe videos, announce the controls,
  pickups, money amount.
- Enemies and fighting: radar, bright click on your line, knock volume, radar range, enemy announcements, attack
  warning, health sounds, boss health, enemy count button, invulnerable, half damage, health never below 1, damage to bosses, easier Hibari, Noize and car crusher.
- Navigation and guiding: mod functions on the controller, interaction hints, items as targets, dead end hints,
  pit warning, pause guiding for enemies, run while guiding, open doors.
- Sounds and volume: orientation sound volume, money sounds, lower the game during speech or sounds, how much,
  play sounds in the menu, listen to all sounds.
- Advanced: detailed log, mod menu on every start.
- On Demand Scene Description, Set up scene description, Announce the controls.
- Donation, Accessibility Mods by Grybyx, Save and close, Discard and close.


KEYS IN GAME
Keyboard:
- Ctrl alone or F10: stop speech
- F9: repeat last announcement
- F7 / Shift+F7: faster / slower speech
- F2: read all visible texts; F3: repeat menu selection; F4: read button hints
- Shift+F3: where the story goes on, the way there, active quests and Sabu statues left
- F5: status; Shift+F5: room with all exits and targets; Ctrl+F5: visible enemies
- F6: direction to the navigator target; Shift+F6: tone test
- F8: beacon on/off; Shift+F8 / Ctrl+Shift+F8: next / previous target; Ctrl+F8: automatic guiding; Alt+F8: guided navigation
- F11: mod menu
- Shift+F11: describe the scene (when On Demand Scene Description is on)
- Alt+F4: end the game
- Ctrl+F12: scene log (troubleshooting)

Controller (can be turned off in the mod menu, only during gameplay):
- Press right stick briefly: guided navigation on/off (you walk, tone and hints show the way)
- Press left stick: automatic guiding on/off
- Hold right stick: beacon on/off
- Right stick up / down: previous / next target
- Right stick left: room with all exits
- Right stick right: status
- Press both sticks, then add LB and RB: describe the scene (when switched on)
PlayStation names: LB/RB = L1/R1, LT/RT = L2/R2, stick press = L3/R3.


FINDING THE WAY UP OR DOWN
Exits are often at the top (further back) or bottom (front) of a room, or behind doors.
- Entering a room announces the room name and number of exits.
- Walking into a boundary plays noise from that side, then the mod tells you the next exit and its direction.
- Press the left stick (or Ctrl+F8) to be guided to the selected target automatically. Moving the left stick yourself
  takes over again; an enemy closer than 4 meters pauses guiding.
- The mod knows the game's complete room map, its locked doors and the next step of the story. The exit on the way
  there is listed first and called "toward …". Rooms with other markers on the phone map (side quests) follow.
- Shift+F3 tells the next step of the story and the way with its rooms.


TONES
- Beacon: short tone from the target direction. Stereo = side, higher = target further up/back, lower = further down/front,
  faster = closer. Triangle for exits, square for the exit toward the quest, sine for shops and people.
- Enemy radar (echo sounder, since 0.4.0): one tone per beat from the side of the nearest enemy. Low tone = not on
  your line, high tone = on your line (your attacks hit). Slow = far away, faster and faster = closer. Quieter =
  less enemy energy, harder sound = armed. Optionally the low tone is a bit higher or lower for enemies up or down.
- Third radar tone, very bright and short: on your line, close enough and in front of you, a hit lands now. The mod
  learns your reach from your first 15 hits.
- Boss Noize, song: tone from the side of the nearest gap between the notes; high tone in the middle = stay there.
- Laser, electrified floor, dangerous ride: hard falling tone from its side, faster = closer.
- Obstacle (furniture, crate, car): two dull knocks from the side; wall or room boundary: noise.
- Attack warning: two short, bright, hard tones from the side of an attacking enemy nearby.
- Enemy defeated: falling triad. Fight area locked: two low hard tones; cleared: rising two-tone.
- Damage: low squeaky square. Healing: rising tone. Below 30 % health: low double pulse every 2.5 seconds.
- Wall or boundary: noise from the side. Drop nearby: falling tone from the side.
- Interaction possible: short rising tone, then the announcement. Money: two bright tones. Target reached: rising glide.
- Squeaky toy right in front of you (Pattinson's house): bright double beep from the side.
Shift+F6 or the mod menu entry "Listen to all sounds" plays all sounds; in the mod menu every feature also plays its sound.


ON DEMAND SCENE DESCRIPTION
An AI on your own PC describes what is on screen. No picture is sent to the internet, no account is needed and it
costs nothing. Off by default.
1. Mod menu (F11), main level: turn on "On Demand Scene Description".
2. Choose a model: LFM3, 1.25 gigabytes, faster, recognition errors are quite possible; or Qwen, 3.3 gigabytes, more
   accurate, but slower depending on your PC. If another mod by Grybyx has already installed one, it is shared.
3. Confirm the download and accept the license. You can keep playing; the mod reports every 25 percent and when it is ready.
4. In the game: Shift+F11, or press both sticks and add LB and RB. The game pauses, the description is spoken, any key
   continues. F9 or the right stick repeats, Ctrl only stops the speech.
The description comes from an AI and can be wrong. Files are in %LOCALAPPDATA%\Grybyx\SceneAI and can be deleted under
"Set up scene description". The AI program is llama.cpp.


ABOUT THE GAME
River City Girls (WayForward, 2019) is a side-scrolling beat 'em up with role-playing elements. The high school girls
Kyoko and Misako fight their way through six districts to find their kidnapped boyfriends Kunio and Riki.
Play alone or with two players on one PC. The game has no online mode of its own. The announcements and sounds follow player 1.


TROUBLESHOOTING DATA
Run RCGAccess_Daten_sammeln.bat in the game folder. It creates a ZIP with date and time in its name on the desktop.


UNINSTALL
Delete winhttp.dll, doorstop_config.ini, .doorstop_version, changelog.txt and the folders BepInEx and RCGAccess.
The AI files for the scene description are shared by all mods and stay; delete them in the mod menu first if you like.


LINKS
- Donation: https://buymeacoffee.com/blindretrogamer/
- Accessibility Mods by Grybyx: https://github.com/grybyx/


============================================================
DEUTSCH
============================================================

RCGAccess – Zugänglichkeits-Mod für River City Girls
Version 0.6.0 (Beta)


NEU IN VERSION 0.6.0
- Der Weg durch die Geschichte: Der Mod kennt jetzt die vollständige Raumkarte des Spiels, alle verschlossenen
  Türen und den nächsten Schritt der Geschichte, auch dort, wo die Handy-Karte keine Markierung zeigt (zum Beispiel
  nach Abobo). Der Navigator stellt diese Tür an die erste Stelle, und Umschalt+F3 nennt den nächsten Schritt, den
  Weg mit seinen Räumen und wie viele Sabu-Statuen noch fehlen und wo die nächste steht.
- Bushaltestellen werden nur noch vorgeschlagen, wenn die Fahrt deutlich kürzer ist als der Fußweg.
- Boss Noize: Ihre Aktionen werden angesagt; während ihres Liedes führt dich ein Ton in die Lücke zwischen den
  Noten. Bosse Misuzu, Yamada, Abobo, Sabuko, Hasebe und Mami: Aktionen in klaren Worten, beim ersten Mal mit Tipp,
  danach kurz.
- Videos werden beschrieben: Comic-Szenen, Vorspann und Auftritte der Bosse (abschaltbar).
- Szenenbeschreibung auf Abruf (neu, wahlweise, aus): Auf Tastendruck hält das Spiel an, und eine KI auf deinem PC
  beschreibt das Bild.
- Steuerungsansage beim ersten Spielbeginn, auch im Mod-Menü („Steuerung ansagen“).
- Hilfen sind einzelne Schalter und frei kombinierbar: unverwundbar, halber Schaden, Gesundheit bleibt bei
  mindestens 1, leichtere Hibari, leichtere Noize, langsamere Schrottpresse. Deine bisherige Wahl wird übernommen.
- Dritter Radarton: sehr hell und kurz = der Gegner ist auf deiner Linie, nah genug und vor dir.
- Warnton und Ansage bei Lasern, Boden unter Strom und gefährlichen Fahrgeschäften im Freizeitpark. Die goldene
  Bürgermeister-Statue und die rothaarigen Spitzel (Nebenaufgaben) werden benannt.
- Das Spiel kann nicht mehr dauerhaft leise bleiben, wenn eine Stimme ihr Ende nicht meldet. Alt+F4 beendet das
  Spiel immer. Das Textprotokoll entsteht nur noch bei ausführlichem Protokoll.
- Eine Anleitung für Englisch und Deutsch: RCGAccess_README.txt.


INSTALLATION
1. Den Inhalt der ZIP-Datei in den Spielordner entpacken, also in den Ordner, in dem RiverCityGirls.exe liegt
   (bei Steam meist: C:\Program Files (x86)\Steam\steamapps\common\River City Girls).
   Danach liegen dort unter anderem: winhttp.dll, doorstop_config.ini, der Ordner BepInEx und der Ordner RCGAccess.
2. Das Spiel normal starten. Der Mod-Loader BepInEx richtet sich beim ersten Start selbst ein,
   das kann ein paar Sekunden länger dauern.
3. Beim ersten Start sagt der Mod "RCGAccess 0.6.0 geladen" und öffnet sein Mod-Menü, bevor das Spiel weiterläuft.
   Erst mit "Speichern und schließen" geht es ins Spiel.

Voraussetzungen: Windows 10 oder 11 mit .NET Framework 4 (ist bei Windows dabei) und eine Stimme in der
Sprache des Spiels: für OneCore eine Windows-Stimme (Einstellungen, Zeit und Sprache, Sprache, zum Beispiel
Microsoft Katja oder Hedda), für SAPI eine SAPI-Stimme (zum Beispiel Microsoft Hedda Desktop). Mit der Einstellung
Screenreader spricht dein Screenreader.
Der Mod spricht immer die Sprache des Spiels: Stellst du im Spiel eine andere Sprache ein, wechselt
der Mod mit, samt passender Stimme. Für Sprachen ohne eigene Mod-Texte nimmt der Mod englische Texte.


DAS MOD-MENÜ (F11)
Solange das Menü offen ist, steht das Spiel still.
- Eintrag wählen: Pfeil hoch/runter, Steuerkreuz oder linker Stick hoch/runter
- Wert ändern: Pfeil links/rechts, Steuerkreuz links/rechts
- Umschalten, auslösen oder Untermenü öffnen: Eingabe, Leertaste oder A
- Eintrag erklären: F1 oder Y
- Zurück aus einem Untermenü: Rücktaste oder B (oder der Eintrag "Zurück")
- Verwerfen und schließen: Rücktaste oder B im Hauptmenü
- Speichern und schließen: F11 oder Start
- Strg allein stoppt die Sprache, auch im Menü.

Hauptmenü:
- Sprache und Stimme: Sprache des Mods, Sprachausgabe (OneCore, SAPI oder Screenreader), Stimme für die
  aktuelle Sprache, Sprechtempo, Lautstärke der Sprache.
- Vorlesen: Menüs, Dialoge, Sprüche von Gegnern und Passanten, Tutorials und Einblendungen, Raumansage,
  Videos beschreiben, Steuerung beim Spielbeginn ansagen,
  Eingesammeltes ansagen, Geldbetrag ansagen.
- Gegner und Kampf: Gegner-Radar, heller Klick auf deiner Linie, Lautstärke Gegner-Klopfen (0 bis 200 %),
  Reichweite des Radars, Gegner ansagen, Angriffswarnung, Gesundheitstöne, Boss-Energie, Taste für die
  Gegnerzahl, unverwundbar, halber Schaden, Gesundheit bleibt bei mindestens 1, Schaden an Bossen,
  leichtere Hibari, leichtere Noize, langsamere Schrottpresse.
- Navigation und Hinführen: Mod-Funktionen am Controller, Interaktionshinweise, Gegenstände als Ziele,
  Sackgassen-Hinweis, Gruben-Warnung, Hinführen bei Gegnern anhalten, beim Hinführen rennen, Türen öffnen.
- Töne und Lautstärke: Lautstärke der Orientierungstöne, Geld-Töne, Spiel leiser bei Sprache, Spiel leiser bei
  Tönen, Lautstärke beim Leiserwerden, Töne im Menü vorspielen, Alle Töne anhören.
- Erweitert: ausführliches Protokoll, Mod-Menü bei jedem Start.
- Szenenbeschreibung auf Abruf, Szenenbeschreibung einrichten, Steuerung ansagen.
- Donation, Accessibility Mods by Grybyx, Speichern und schließen, Verwerfen und schließen.


TASTEN IM SPIEL
Tastatur:
- Strg allein oder F10: Sprache stoppen
- F9: letzte Ansage wiederholen
- F7 / Umschalt+F7: schneller / langsamer sprechen
- F2: alle sichtbaren Texte vorlesen (von oben nach unten)
- F3: aktuelle Menüauswahl wiederholen
- F4: Tastenhinweise auf dem Bildschirm vorlesen
- Umschalt+F3: wo die Geschichte weitergeht, der Weg dorthin, aktive Quests und fehlende Sabu-Statuen
- F5: Status (Gesundheit, Stufe, Geld, Gegner, Kampfbereich)
- Umschalt+F5: Raum mit allen Ausgängen und Zielen, jeweils mit Richtung
- Strg+F5: Anzahl der Gegner, dann die sichtbaren Gegner mit Richtung und Energie
- F6: Richtung zum Navigator-Ziel
- Umschalt+F6: Tontest
- F8: Peilton (Navigator) an/aus
- Umschalt+F8 / Strg+Umschalt+F8: nächstes / vorheriges Ziel
- Strg+F8: automatisches Hinführen zum Ziel an/aus
- Alt+F8: geführte Navigation an/aus
- F11: Mod-Menü
- Umschalt+F11: Szene beschreiben (wenn die Szenenbeschreibung auf Abruf an ist)
- Alt+F4: Spiel beenden
- Strg+F12: Szenen-Protokoll (für die Fehlersuche)

Controller (abschaltbar im Mod-Menü, nur während man spielt):
- Rechten Stick kurz drücken: geführte Navigation an/aus (du läufst, Ton und Ansagen zeigen den Weg)
- Linken Stick drücken: automatisches Hinführen an/aus
- Rechten Stick halten: Peilton an/aus
- Rechter Stick hoch / runter: vorheriges / nächstes Ziel
- Rechter Stick links: Raum mit allen Ausgängen
- Rechter Stick rechts: Status
- Beide Sticks drücken, dann LB und RB dazu: Szene beschreiben (wenn eingeschaltet)
- Taste für Anzahl der Gegner: automatisch eine vom Spiel nicht benutzte Taste (LB, RB, LT, RT oder Ansicht);
  welche, sagt der Mod-Menü-Eintrag "Taste für Anzahl der Gegner" (F1 oder Y erklärt auch die Belegung des Spiels).
PlayStation-Namen: LB/RB = L1/R1, LT/RT = L2/R2, Stick drücken = L3/R3.
Falls das Spiel eine Stick-Taste selbst benutzt, "Mod-Funktionen am Controller" im Mod-Menü ausschalten.


WEGFINDUNG: WENN ES OBEN ODER UNTEN WEITERGEHT
In River City Girls geht es oft nicht nur nach links oder rechts weiter, sondern durch einen Ausgang oben
(weiter hinten im Bild) oder unten (vorne im Bild), oder durch eine Tür.
- Beim Betreten eines Raums sagt der Mod den Raumnamen und die Zahl der Ausgänge,
  zum Beispiel "Downtown. 3 Ausgänge, davon 1 noch nicht besucht".
- Läufst du gegen eine Grenze, hörst du ein Rauschen von dieser Seite. Danach sagt der Mod zum Beispiel:
  "Hier geht es nicht weiter nach rechts. Nächster Ausgang: Ausgang oben nach Shopping-Center, links 4 Meter, 3 Meter nach oben.
  Rechten Stick drücken führt dich hin."
- Linken Stick drücken (oder Strg+F8) führt dich automatisch zum gewählten Ziel. Der Peilton läuft dabei mit.
  Bewegst du den linken Stick selbst, übernimmst du wieder. Kommt ein Gegner näher als 4 Meter, hält das Hinführen an.
  An einem Randausgang läuft der Mod durch den Ausgang hindurch; an einer Tür sagt er "X halten".
- Mit dem rechten Stick hoch/runter wählst du ein anderes Ziel: Ausgänge (zuerst die Richtung Quest,
  dann noch nicht besuchte), Läden, Personen, Automaten, Kletterstellen.
- Der Mod kennt die vollständige Raumkarte des Spiels, die verschlossenen Türen und den nächsten Schritt der
  Geschichte. Der Ausgang auf dem Weg dorthin steht ganz oben und heißt "Richtung …". Räume mit anderen
  Markierungen der Handy-Karte (Nebenaufgaben) folgen dahinter.
- Umschalt+F3 nennt den nächsten Schritt der Geschichte und den Weg mit seinen Räumen.


TÖNE
- Peilton (Navigator): kurzer Ton aus der Richtung des Ziels. Stereo = Seite, höher = Ziel liegt weiter oben (hinten),
  tiefer = weiter unten (vorne), schneller = näher. Dreieck-Klang bei Ausgängen, heller Rechteck-Klang beim Ausgang
  Richtung Quest, weicher Sinus bei Läden und Personen.
- Gegner-Radar (Echolot, ab 0.4.0): ein Ton pro Schlag aus der Richtung des nächsten Gegners. Tiefer Ton = nicht
  auf deiner Linie, hoher Ton = auf deiner Linie (deine Angriffe treffen). Langsam = weit weg, immer schneller =
  näher. Leiser = Gegner hat weniger Energie, härterer Klang = bewaffnet. Wahlweise ist der tiefe Ton etwas höher
  oder tiefer, je nachdem ob der Gegner oben oder unten steht.
- Dritter Radarton, sehr hell und kurz: auf deiner Linie, nah genug und vor dir, ein Schlag trifft jetzt. Wie weit
  deine Schläge reichen, lernt der Mod aus deinen ersten 15 Treffern.
- Boss Noize, Lied: Ton von der Seite der nächsten Lücke zwischen den Noten; hoher Ton in der Mitte = stehen bleiben.
- Laser, Boden unter Strom, gefährliches Fahrgeschäft: harter fallender Ton von seiner Seite, schneller = näher.
- Hindernis (Möbel, Kiste, Auto): zweimal dumpfes Klopfen von der Seite; Wand oder Raumgrenze: Rauschen.
- Angriffswarnung: zwei kurze, helle, harte Töne von der Seite eines nahen Gegners, der gerade angreift.
- Gegner besiegt: fallender Dreiklang von seiner Seite.
- Kampfbereich gesperrt: zwei tiefe harte Töne. Bereich frei: steigender Zweiklang.
- Schaden: tiefes, quietschendes Rechteck. Heilung: steigender Ton. Unter 30 % Gesundheit: tiefer Doppelpuls alle 2,5 Sekunden.
- Wand oder Grenze: Rauschen von der Seite (tief bei unten, etwas höher bei oben).
- Abgrund in der Nähe: fallender Ton von der Seite.
- Quietschendes Spielzeug direkt vor dir (Pattinsons Haus): heller Doppelpiep von der Seite.
- Interaktion möglich: kurzer steigender Ton, danach die Ansage (zum Beispiel "Tür nach Downtown. X halten.").
- Bereich einer Tür oder eines Objekts verlassen: kurzer fallender Ton.
- Geld aufgesammelt: zwei helle Töne.
Alle Töne hörst du mit Umschalt+F6 oder im Mod-Menü unter "Alle Töne anhören"; im Mod-Menü spielt außerdem jede
Funktion ihren Ton vor.
- Gegenstand oder Essen eingesammelt: drei helle Töne, danach die Ansage.
- Gegenstand erschienen: kurzer steigender Ton von seiner Seite, danach die Ansage.
- Ziel erreicht: steigender Gleitton.
Umschalt+F6 spielt die Töne zum Kennenlernen vor.


SZENENBESCHREIBUNG AUF ABRUF
Eine KI auf deinem eigenen PC beschreibt, was auf dem Bildschirm zu sehen ist. Es geht kein Bild ins Internet, du
brauchst kein Konto, und es kostet nichts. Sie ist zunächst aus.
1. Mod-Menü (F11), Hauptebene: "Szenenbeschreibung auf Abruf" einschalten.
2. Modell wählen: LFM3, 1,25 Gigabyte, schneller, Erkennungsfehler sind durchaus möglich; oder Qwen, 3,3 Gigabyte,
   genauer, je nach Rechnerleistung aber auch langsamer. Hat ein anderer Mod by Grybyx schon eins geladen, wird es
   mitbenutzt.
3. Download bestätigen und Lizenz annehmen. Du kannst weiterspielen; der Mod meldet sich alle 25 Prozent und wenn
   alles bereit ist.
4. Im Spiel: Umschalt+F11, oder beide Sticks drücken und LB und RB dazu. Das Spiel hält an, die Beschreibung wird
   gesprochen, eine beliebige Taste macht weiter. F9 oder der rechte Stick wiederholt, Strg stoppt nur die Sprache.
Die Beschreibung kommt von einer KI und kann falsch sein. Die Dateien liegen in %LOCALAPPDATA%\Grybyx\SceneAI und
lassen sich unter "Szenenbeschreibung einrichten" löschen. Das KI-Programm ist llama.cpp.


ÜBER DAS SPIEL
River City Girls (WayForward, 2019) ist ein seitlich scrollendes Beat 'em up mit Rollenspiel-Elementen. Die
Schülerinnen Kyoko und Misako prügeln sich durch sechs Stadtteile, um ihre entführten Freunde Kunio und Riki zu finden.
Gespielt wird allein oder zu zweit an einem PC. Einen eigenen Online-Modus hat das Spiel nicht. Ansagen und Töne
richten sich nach Spieler 1.


DATEN FÜR DIE FEHLERSUCHE
Nach dem Spielen RCGAccess_Daten_sammeln.bat im Spielordner starten. Sie legt eine ZIP-Datei mit Datum und Uhrzeit
im Namen auf den Desktop (Protokolle, Einstellungen, Raumkarte). Diese ZIP bitte schicken, am besten mit einem Satz,
was auffällig war und ungefähr wann (zum Beispiel "17:35 Menü nicht vorgelesen").


DEINSTALLATION
winhttp.dll, doorstop_config.ini, .doorstop_version, changelog.txt sowie die Ordner BepInEx und RCGAccess
aus dem Spielordner löschen.
Die KI-Dateien der Szenenbeschreibung gehören allen Mods gemeinsam und bleiben liegen; wenn du sie nicht mehr
brauchst, lösche sie vorher im Mod-Menü.


LINKS
- Donation: https://buymeacoffee.com/blindretrogamer/
- Accessibility Mods by Grybyx: https://github.com/grybyx/
