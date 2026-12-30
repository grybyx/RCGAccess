# Changelog

**English** · [Deutsch weiter unten](#deutsch)

### 0.6.0

- The way through the story: the mod now knows the complete room map of the game, every locked door and the next step of the story, even where the phone map shows no marker (for example after Abobo). The navigator puts that door first, and Shift+F3 tells the next step, the way with its rooms, and how many Sabu statues are left and where the nearest one is.
- Bus stops are suggested only when riding is clearly shorter than walking.
- Boss Noize: her moves are announced; during her song a tone leads you into the gap between the notes. Bosses Misuzu, Yamada, Abobo, Sabuko, Hasebe and Mami: moves are announced in clear words with a tip the first time, then short.
- Videos are described: comic scenes, intro and boss entrances (can be switched off).
- On Demand Scene Description (new, optional, off): at the press of a key the game pauses and an AI on your own PC describes the picture.
- Controls announcement when you first play, also in the mod menu ("Announce the controls").
- Assists are separate switches that can be combined: invulnerable, half damage, health never below 1, easier Hibari, easier Noize, slower car crusher. Your previous choice is kept.
- Third radar tone: very bright and short = the enemy is on your line, close enough and in front of you.
- Warning tone and announcement at lasers, electrified floor and dangerous theme park rides. The golden mayor statue and the red-haired snitches (side quests) are named.
- The game sound can no longer stay lowered when a voice does not report its end. Alt+F4 always ends the game. The text log is written only with the detailed log on.
- One manual in English and German: RCGAccess_README.txt.

### 0.5.5

- Shorter navigator announcements: the door comes first, then the goal, e.g. "Door to Skid Row, toward Rear City
  Streets and Fashion District" instead of "Way to map marker …, first Door to …". With more than two markers:
  "toward Rear City Streets and 2 more". On entering a room: "Next: …".
- After a defeated boss the mod forgets the remembered locked doors of that area, because the story usually opens
  new ways (e.g. the tunnel to Ocean Heights after Abobo). Once, with this version, all remembered locked doors are
  reset.
- A passage into the boss fight inside a room is now called "On to the boss fight, walk in" and comes first.

### 0.5.4

- Car crusher: knocking a zombie so that it bounces against a crusher wall (strong attacks, throws) stops the
  crusher briefly. A bright rising tone confirms it; the tip is announced at the start.

### 0.5.3

- Car crusher (Zombie Crusher quest): when the crusher is fully closed, the game kills you directly; damage
  protection cannot prevent that. The mod now announces when it starts closing and, at 25, 50, 75 and 90 percent,
  how many zombies are left (with a warning tone).
- The switch is now called "Ease boss and quest mechanics". If it is on, the crusher closes three times slower.

### 0.5.2

- Junk Yard, quest "Zombie Crusher": the car crusher is a navigator target ("Car crusher, Zombie Crusher quest");
  walking in starts the fight.
- When you get a new quest, the mod writes the room protocol again, so newly switched-on quest objects are in it.

### 0.5.1

- Side quests to destroy things (Sabu statues, Godai's fancy cars): guiding now takes you beside the target on
  its line (before, you sometimes ended up on top of it) and says "Sabu statue is to your right, on your line.
  Hit it with X". If the target stands higher up, it says how high and that you need to jump.
- Every hit on a statue or car gives a bright tone and "Hit, 3 left"; when it breaks a double tone and "Sabu statue
  destroyed!".
- Godai's fancy cars are navigator targets ("Fancy car, breakable, Godai's side quest").

### 0.5.0

- Navigator, map markers: the marker in the furthest area counts as the story goal and comes first (e.g. Skid Row
  in Downtown); markers in earlier areas (e.g. Fashion District, a side quest) come further down. "Toward the
  quest" on entering a room now names the story goal.
- Bus stops are navigator targets ("Bus stop", hold X). If the story goal lies in another area, the entry says e.g.
  "Bus stop, the bus to Transit Station takes you to map marker Skid Row" and comes first.
- Bus menu: for every stop it says which map marker lies in its area.

### 0.4.9

- Bus stop: the destination menu is spoken. On opening: where you are and which stops the stick reaches
  ("Next: left Mall Entrance, right City Streets"). While choosing: name, price (or "too expensive"), "map marker"
  if a marker lies there, and the next stops. A travels, B cancels.
- Navigator: several map markers through the same exit now share one entry ("Way to map marker Skid Row and
  Fashion District, first Door to Junk Yard") instead of three equal entries. Markers in the current area come
  first, markers in other areas further down.

### 0.4.8

- Mode select: the name of every option is now reliably read too ("Difficulty, Normal" instead of only "Normal").
- Weapon hints ("Weapon Bench, X") come at most every 15 seconds per kind of weapon, every 40 seconds in a fight,
  instead of again for every bench.
- Bus stop arrival points no longer show up as a second door in the navigator (e.g. "Door to Back Alley" in City
  Streets 2, "Door to Junk Yard" in the Transit Station) that guiding could never reach.

### 0.4.7

- Main menu, file select: on entering, the selected save file is read completely ("File A, Completion 35%,
  Downtown, City Streets") instead of "Sub-area" and jumbled texts of the other files.
- Mode select: every option is read with its name and value ("Number of Players, 1 Player"); the hint
  "How many players? >>" is left out. When toggling (e.g. Normal/Hard) the new value is said at once, also when
  switching back and forth quickly.
- Mission messages that appear while a save file is loaded in the main menu are no longer read.

### 0.4.6

- Ease boss mechanics, Hibari: the needle now really hits every time. Before, it often did not bounce at all because
  it hit you first; now it hits Hibari as soon as it comes close to you. Hibari stays stunned 6 seconds longer.
- Stunned boss as a navigator target: while Hibari lies stunned, she is at the top of the target list. Pressing the
  left stick leads you straight to her (also past enemies, running); "At Hibari. Attack!" once you are close on her
  line. Pressing the right stick guides you there with the tone. When she gets up, guiding ends.
- The mod menu is now also shown on screen (for sighted helpers): menu name, all entries with their values, the
  selected entry highlighted, its help and the controls below. Speech stays the same.

### 0.4.5

- New under Enemies and fighting: "Damage to bosses" (normal, double, fourfold, one hit per phase). Bosses have fixed
  fight phases; with "one hit per phase" each of your hits sends the boss into its next phase, two to four hits
  defeat it. A single hit for the whole fight is not possible because the game enforces the phases. Hibari can only
  be hurt while she lies stunned on the floor.
- New under Enemies and fighting: "Ease boss mechanics" (off). With Hibari the homing needle always hits her after
  its first bounce, wherever you stand; just run under the needle. Then she falls and is stunned: the triad and the
  announcement tell you where she lies.
- Hibari, homing needle without assist: the calculation now includes depth. The needle flies at an angle towards
  you and keeps drifting in depth after bouncing; if you are not on Hibari's line it misses her. The announcement
  therefore also says up or down ("Good spot: left 2 meters, 1 meter up"); the tone gets higher when you are too
  far up, lower when too far down. In 0.4.4 the arena was not detected, so it always said "no safe spot"; fixed.
- Several new enemies at once are all named, e.g. "2 new enemies: Schoolgirl left 3 meters, Schoolgirl right
  4 meters". Before, only one was named while the radar followed the nearer one, so the tone sometimes came from
  the right although "left" was announced.

### 0.4.4

- Hibari, homing needle: the mod calculates how the needle bounces off walls, floor and ceiling and finds the
  nearest spot from where it hits Hibari. Announcement "Good spot: right 3 meters", then a tone guides you there
  (from the spot's direction); a steady high tone = stay here. When she shoots: "Needle! Run under it!" (hit
  predicted) or "Needle! Dodge!".
- Hibari stunned: the announcement also says where she lies ("right 4 meters").
- Dropped items (e.g. an apple) no longer count as obstacles.

### 0.4.3

- Own volume for each sound: in the mod menu every toggle with a sound is directly followed by its volume (0 to 200
  percent), e.g. "Enemy radar", then "Enemy radar volume". New volumes for: high on-your-line tone, boss locator,
  fight sounds, attack warning, health, recruit, beacon and guided navigation, interaction, items, wall and
  obstacle, abyss and toy, pickup, money. "Volume of all sounds" (Sounds and volume) stays the base volume. Each
  change plays the sound.
- Boss announcements with explanation only the first time, then short ("Homing needle!", "Needle storm!",
  "Stunned, attack!").
- Hibari: with the homing needle the mod says which lower corner to go to (opposite Hibari) and how far it is.
  Run under the needle there, don't jump over it; then it bounces and hits Hibari.

### 0.4.2

- Boss locator (Enemies and fighting, on): the boss has its own sound, separate from the enemy radar, which then
  follows the other enemies. Low double hum from its side = not on your line, higher double hum = on your line,
  faster = closer. Rising tone = boss in the air, cannot be reached now. Bright double tone = can be hit now.
- Announce boss moves (Enemies and fighting, on). With Hibari: "needle storm, dodge", "homing needle coming at you"
  (plus fast high ticks from the needle's direction; lower when it flies back to Hibari), "Hit, Hibari is falling",
  "Hibari is stunned on the floor, attack now" with a triad, "3 seconds left", "Hibari is back up", "needle cyclone,
  keep away". Other bosses: the name of the move.
- How to beat Hibari: she mostly flies up high and cannot be hit then. Dodge the homing needle; when it bounces and
  hits Hibari, she falls and lies stunned on the floor for about 7 seconds. Attack then.
- Recruit: one LT press was announced twice ("comes to help" and "already fighting"); fixed. "1 heart".

### 0.4.1

- Quest areas as navigator targets: spots where something starts as soon as you walk in (a conversation, a quest
  item) are called "Quest area, walk into it" and come first in the target list. Afterwards "already entered".
  Example: in the pawn shop the area on the right at the counter.
- Sabu statues (side quest) are navigator targets: "Sabu statue, breakable". Attack it until it breaks.

### 0.4.0

- Enemy radar as an echo sounder: only one tone per beat. Low tone = enemy not on your line, high tone = on your
  line (now your attacks hit). Slow when it is far away, faster and faster as it comes closer. The extra click is gone.
- New toggle "Radar: up and down in the low tone" (Enemies and fighting, off): the low tone is then a bit higher for
  enemies further up and a bit lower for enemies further down.
- Obstacles instead of walls: walking into furniture, a crate or a car gives two dull knocks and "Obstacle, walk
  around it". Walls and room boundaries make noise as before. An enemy in the way no longer gives a wall sound.
- The log notes the depth distance of your hits (to fine-tune the line).
- New version numbers: 0.4.0 follows 0.3.9 (version 0.3.10 was a counting mistake).
- The mod menu opens once by itself because of the new toggle.

### 0.3.10

- Runway: automatic guiding (left stick) takes a run-up before an abyss by itself (a bit back, then running) and
  jumps at the edge. Abysses up to about 4.5 meters are planned (before 3.5, too little).
- Guiding never walks over an edge without jumping, it stops in front of it.
- Guided navigation at an abyss: announcement of the width and how to jump; at the edge a high double tone = press
  A now. Without a complete way it says so instead of "Almost there".
- Fixed an error that disturbed guiding after a fall.

### 0.3.9

- Guided navigation: press the right stick briefly (or Alt+F8). You walk yourself, the mod shows the way:
  - A guide tone comes from the side you should walk to (left/right).
  - Pitch: steady = you are on the line, lower = you are too far down, higher = you are too far up.
  - Hints for each stretch ("right 4 meters, 1 meter up"), "Obstacle, jump up" and "Abyss, take a run-up and
    jump". At the goal the arrival sound with a hint.
  - Press the right stick again to end it.
- Automatic guiding is now on the LEFT stick (press), also to begging enemies and items. The game's taunt on the
  left stick is off for this. Switchable in the mod menu (Navigation and guiding, "Left stick: automatic guiding");
  then the old layout applies.
- Holding the right stick still switches the beacon.
- Guiding jumps across abysses (up to about 3.5 meters, with a run-up), e.g. on the runway.
- "Careful, drop" is said only once per abyss until you have moved away; the warning sound comes less often.
- The mod menu opens once by itself because of the new entry.

### 0.3.8

- Recruits (new toggle "Recruit announcements" under Enemies and fighting, on):
  - LT or LB calls your recruit: sound and "Reina comes to help, 3 of 3 hearts".
  - If nothing happens, the mod says why: no recruit, no hearts left, already fighting or not ready yet (with seconds).
  - Announcement when the recruit is hit (hearts left) and when it is ready again.
  - The status (F5 or right stick right) names the recruit with hearts and whether it is ready.
- "You fell" only comes for a real fall into the depth, no longer when stepping down from furniture, steps or stages.

### 0.3.7

- Exits you use by walking into them (e.g. in the construction building, onward from the elevator) now have the right
  goal: guiding walks to a spot really inside the exit area instead of stopping at its edge.
- The room protocol also lists the room's scripts and cutscenes (helps with troubleshooting).

### 0.3.6

- Mod menu with submenus: Speech and voice, Reading, Enemies and fighting, Navigation and guiding, Sounds and volume,
  Advanced. A or Enter opens a submenu, B or Backspace (or the entry "Back") goes back. Donation, Accessibility Mods
  by Grybyx, Save and Discard stay in the main menu.
- Only one entry "Voice for …": it lists the voices of the language the mod speaks now (the game language).
  Your previous choice is kept.
- Guiding detects abysses and holes in the floor and walks around them (e.g. at the construction site). If you
  fall anyway, guiding ends with "You fell" instead of walking on from the respawn point.
- Climbing spots: guiding walks right to the climbing spot and climbs up (or down from the top) by itself, then says
  "Reached the top". If it does not work, the mod tells you.
- The mod menu opens once by itself on the next start because of the new layout.

### 0.3.5

- New speech output choice in the mod menu (second entry "Speech output"), built with Prism by Ethin Probst:
  - OneCore, Windows voices (default, recommended): the modern Windows voices such as Microsoft Zira or David.
  - SAPI: the classic SAPI voices as before, including 32-bit voices such as Eloquence.
  - Screen reader: your running screen reader (NVDA, JAWS, ZDSR, System Access, ZoomText and others) speaks with its
    own voice and rate, and texts also appear on the braille display. If no screen reader is running, OneCore speaks
    and the mod tells you so.
- The choice applies immediately, you hear the new output right in the menu.
- The German and English voice are remembered separately for OneCore and SAPI.
- The mod menu opens once by itself on the next start because of the new entry.

### 0.3.4

- Arrival door: the guard against unwanted going back now also works when the game offers the door right as you appear
  (mall: shops and food court).
- "Way blocked" at locked doors or fight areas now says "Way closed … closed for now, usually until all enemies are
  defeated or the story opens it".

### 0.3.3

- Guiding can now jump onto furniture and steps when the way leads over them (e.g. in Pattinson's house over the couch
  and shelves to Pattinson, or onto the step in front of the backyard door). It still prefers walking around low obstacles.
- Pattinson's house: after taking the keys there are no more toy warnings and jumps.

### 0.3.2

- Pattinson's house: the squeaky spots run across the room, you have to jump over them. Guiding looks for the narrowest
  place, takes a run-up and jumps by itself (A). Jump yourself with A; the warning now says "Careful, toy …, jump over it with A".

### 0.3.1

- Pattinson's house: the squeaky spots are long diagonal strips. The mod now checks their real shape instead of a rough
  rectangle; guiding finds the way between them, and "Careful, toy" only comes when a spot really lies in front of you.
  The last bit to the goal never cuts across such a spot.

### 0.3.0

- Learning the sounds: in the mod menu every feature with its own sound plays that sound after the announcement
  (switch off with "Play sounds in the mod menu"). New entry "Listen to all sounds" plays all sounds with
  explanations, like Shift+F6.
- Pattinson's house: Pattinson is asleep, squeaky toys wake him and he throws you out. The mod says so when you enter,
  warns with a bright double beep and "Careful, toy left" when a toy lies right in front of you, and guiding walks
  around the toys. New target "Pattinson, take the keys": hold X there.
- Because of the new entries, the mod menu opens once by itself on the next start.

### 0.2.9

- Enemies on your line: if the nearest enemy stands at the same depth as you (neither further up nor further down),
  every knock is followed by a bright click; then your attacks hit. Higher up knocks clearly higher, further down
  clearly lower. Can be switched off in the mod menu ("Bright click when an enemy is on your line").
- People and shops: holding X is enough now; the mod prevents the punch that used to interrupt the holding (before,
  only X together with block helped). With an enemy closer than 3 meters, X punches as usual.
- Because of the new entry, the mod menu opens once by itself on the next start.

### 0.2.8

- Dialogs and subtitles are only read when switched on in the mod menu, also in conversations with people.
- Doors: guiding only ends when you really stand in the door area; "Open doors after guiding" then opens the door
  reliably. The goal now lies a little inside the door area instead of on its edge.

### 0.2.7

- People: if you hold X at a person for more than 1.5 seconds and the game does not start a conversation, the mod starts
  it (the game's rules still apply, e.g. no conversation during a fight). The reason is written to the log.

### 0.2.6

- People, shops and objects: guiding only ends when the game offers the interaction, and says correctly whether
  X has to be pressed or held (people like Godai: hold X).

### 0.2.5

- Nobody talks during a fight: the mod now says so instead of staying silent.

### 0.2.4

- No more unwanted going back: after changing rooms you stand in the area of the door you came through. X (held or
  pressed for attacks) no longer takes you straight back there. Step away a little first, then it works as usual.
  If you select that door in the navigator and let it guide you, it works right away.
- New enemies are announced with the side they are on at the moment of speaking; outdated announcements are dropped.
- Guiding walks around benches, garbage cans and other big objects.
- Title screen options: switches, text speed and volumes say the chosen value.
- "Save & Quit" warns: the game only saves when you enter a room.
- Shop names are also correct when you step up to a shop.

### 0.2.3

- Shops: your money is announced as soon as the shop's own announcement has finished and is no longer cut off.
  After each purchase "… dollars left" follows. In a shop, right stick right or F5 says your money at any time.
- After buying, the game asks "Use now?": the mod adds "A eats it now, B puts it in your inventory."
- "???" on items now reads "effect not known yet" (the game shows the effect only after eating it once).

### 0.2.2

- Shops now have their correct names (before, some stands were called "Tony's Toiletries", e.g. Merv's Burger and
  Discount Sushi in front of the mall).

### 0.2.1

- Begging enemies no longer count as "enemy nearby": they no longer block guiding, the beacon or fight detection.
- Shops: "Your money" is now reliably announced when entering a shop.

### 0.2.0

- Game settings: switches say their name and the chosen value ("Subtitles: On"), as do text speed and volumes in
  percent. Changing a value announces the new one.
- Shops: on opening "Your money: … dollars", after each purchase "… dollars left". Items you cannot afford say "too expensive".
- Guiding is faster: on long straight stretches the character runs (mod menu "Run while guiding").
- Doors: guiding walks the last bit straight into the door area and then holds X for you, so you go right into the
  next room (mod menu "Open doors after guiding"). Moving the left stick cancels it.
- Because of the new entries, the mod menu opens once by itself on the next start.

### 0.1.9

- Beacon: if guiding switched the beacon on, it goes off again when guiding ends. It only stays on if you switched it on
  yourself (hold the right stick or F8).
- The beacon is silent while an enemy is closer than about 4 meters; the enemy knock has priority.
- Guiding does not start at all with an enemy nearby: "Enemy nearby, fight first."
- Phone, area map: after A on an area, the area, your location, mission goals and visited rooms are announced.

### 0.1.8

- Rewards (e.g. after a boss): every reward is announced completely ("1000 experience", "100 dollars",
  "School key") with "1 of 4" and "Continue with A". A shows the next reward.
- Phone (Start, the game's pause menu): on opening "Phone, the game is paused" and which page LT and RT lead to.
  Start closes the phone.
  - Character page: level and experience; slots name the food, description and effect. A eats it.
  - Map page: areas with "You are here", mission goals and visited rooms; quests with location, A opens the details.
    A on an area opens the area map (LT/RT switch, B goes back).
  - Moves page: name, type and the complete button sequence of every move.
  - Recruits page: name and description.
- New map markers are announced. Map markers are known right after entering a room.
- Cutscene rooms are named like the room itself. Double arrival announcements are filtered.

### 0.1.7

- Locked doors are clearly explained on arrival; no double arrival announcement.
- Enemy waves: many rooms send a new wave about 20 seconds after the last enemy; the mod now announces this.
- Door goal fixed (only the real door area, not the player spawn markers). Path finder retries with a slimmer body.

### 0.1.6

- Recruiting: a begging enemy becomes the navigator target; a short right stick press walks into it to grab it.
  While holding it: "Press LT now to recruit!"; success and failure are announced.
- Food can only be picked up when your health is not full (always full when invulnerable); food is no longer offered
  as a target then. Items you only have to touch say "Just walk over it". Guiding stops more precisely at items.
- New path finder for guiding: walks around columns, desks, crates and walls.
- The dead end hint also describes the way. No double "Arrived"; door hints at most every 15 seconds.

### 0.1.5

- Damage protection in the mod menu: off, half damage or invulnerable. Hits stay audible.
- Rooms marked on the phone map are now navigator targets (right stick up/down, listed first); a short right stick press
  guides you to the exit on the way there.

### 0.1.4

- No orientation sounds during videos, tutorials, transitions and scripted scenes.
- "Arrived" only once per target and never in the middle of a fight.
- Locked doors are called "locked" and listed last (remembered in RCGAccess\verschlossen.txt).
- Shorter weapon hints, at most every 20 seconds per weapon. Game over screen announces the selected option.
- Quest direction uses the markers of the phone map. Shift+F3 names the marked rooms.
- Begging enemies and armed enemies are announced; armed enemies knock brighter.

### 0.1.3

- Guiding is now on the RIGHT stick (short press); the game uses the left stick press for taunting. Hold the right stick: beacon on/off.
- Doors stay silent while a fight area is locked. Leaving a door's area plays a short falling tone; stay in the area and hold X.
- Guiding to a door walks into the middle of the door area.

### 0.1.2

- Doors: the mod now targets the area in front of the door where you have to stand (the game's interaction area).
- Guiding to a door says "Arrived" exactly when the game makes the door usable; then hold X.
- Room protocols (doors, walls, boundaries) are written to RCGAccess\Protokolle on room entry and when guiding is blocked.

### 0.1.1

- Enemy knock, attack warning and defeat sound clearly come from the enemy's side.
- Enemy defeated: falling triad. In fight areas also "2 left" for the last three enemies.
- Number of enemies on a button the game does not use (mod menu "Button for number of enemies"); keyboard Ctrl+F5.
- Pickups are announced (food with healing, items). Important items and food are announced after fights and
  become the navigator target; press the left stick to be guided there.
- No more announcements from hidden windows (closed phone, hidden pop-ups). Narration is read.
- Guiding to doors walks to the walkable spot in front of the door.

### 0.1.0

- First version: spoken menus, dialogs, tutorials and pop-ups, enemy radar with knocking, attack warning,
  health tones, navigator with beacon to exits, shops and people, guided walking, dead end hints,
  room announcements, pit warning, own mod menu (F11).

---

<a id="deutsch"></a>
# Versionsgeschichte

### 0.6.0

- Der Weg durch die Geschichte: Der Mod kennt jetzt die vollständige Raumkarte des Spiels, alle verschlossenen Türen und den nächsten Schritt der Geschichte, auch dort, wo die Handy-Karte keine Markierung zeigt (zum Beispiel nach Abobo). Der Navigator stellt diese Tür an die erste Stelle, und Umschalt+F3 nennt den nächsten Schritt, den Weg mit seinen Räumen und wie viele Sabu-Statuen noch fehlen und wo die nächste steht.
- Bushaltestellen werden nur noch vorgeschlagen, wenn die Fahrt deutlich kürzer ist als der Fußweg.
- Boss Noize: Ihre Aktionen werden angesagt; während ihres Liedes führt dich ein Ton in die Lücke zwischen den Noten. Bosse Misuzu, Yamada, Abobo, Sabuko, Hasebe und Mami: Aktionen in klaren Worten, beim ersten Mal mit Tipp, danach kurz.
- Videos werden beschrieben: Comic-Szenen, Vorspann und Auftritte der Bosse (abschaltbar).
- Szenenbeschreibung auf Abruf (neu, wahlweise, aus): Auf Tastendruck hält das Spiel an, und eine KI auf deinem PC beschreibt das Bild.
- Steuerungsansage beim ersten Spielbeginn, auch im Mod-Menü („Steuerung ansagen“).
- Hilfen sind einzelne Schalter und frei kombinierbar: unverwundbar, halber Schaden, Gesundheit bleibt bei mindestens 1, leichtere Hibari, leichtere Noize, langsamere Schrottpresse. Deine bisherige Wahl wird übernommen.
- Dritter Radarton: sehr hell und kurz = der Gegner ist auf deiner Linie, nah genug und vor dir.
- Warnton und Ansage bei Lasern, Boden unter Strom und gefährlichen Fahrgeschäften im Freizeitpark. Die goldene Bürgermeister-Statue und die rothaarigen Spitzel (Nebenaufgaben) werden benannt.
- Das Spiel kann nicht mehr dauerhaft leise bleiben, wenn eine Stimme ihr Ende nicht meldet. Alt+F4 beendet das Spiel immer. Das Textprotokoll entsteht nur noch bei ausführlichem Protokoll.
- Eine Anleitung für Englisch und Deutsch: RCGAccess_README.txt.

### 0.5.5

- Kürzere Navigator-Ansagen: Die Tür kommt zuerst, dann das Ziel, z. B. "Tür nach Pennerviertel, Richtung Hintere
  Stadtstraßen und Modeviertel" statt "Weg zur Kartenmarkierung …, zuerst Tür nach …". Bei mehr als zwei
  Markierungen: "Richtung Hintere Stadtstraßen und 2 weitere". Beim Betreten eines Raums: "Weiter: …".
- Nach einem besiegten Boss vergisst der Mod die gemerkten verschlossenen Türen dieses Gebiets, weil die Geschichte
  meist neue Wege öffnet (z. B. den Tunnel nach Ocean Heights nach Abobo). Einmalig werden mit dieser Version alle
  gemerkten verschlossenen Türen zurückgesetzt.
- Ein Durchgang zum Bosskampf innerhalb eines Raums heißt jetzt "Weiter zum Bosskampf, hineinlaufen" und steht oben.

### 0.5.4

- Schrottpresse: Schlägst du einen Zombie so, dass er gegen eine Wand der Presse prallt (starke Angriffe, Würfe),
  hält die Presse kurz an. Ein heller, aufsteigender Ton bestätigt das; der Tipp wird beim Start angesagt.

### 0.5.3

- Schrottpresse (Aufgabe Zombie Crusher): Ist die Presse ganz zu, tötet das Spiel dich direkt; Schutz vor Schaden
  kann das nicht verhindern. Der Mod sagt jetzt an, wann sie sich zu schließen beginnt, und bei 25, 50, 75 und 90
  Prozent, wie viele Zombies noch fehlen (mit Warnton).
- Der Schalter heißt jetzt "Boss- und Aufgaben-Mechaniken erleichtern". Ist er an, schließt sich die Presse
  dreimal langsamer.

### 0.5.2

- Schrottplatz, Aufgabe "Zombie Crusher": Die Schrottpresse ist ein Navigator-Ziel ("Schrottpresse, Aufgabe
  Zombie Crusher"); Hineinlaufen startet den Kampf.
- Bekommst du eine neue Aufgabe, schreibt der Mod das Raumprotokoll neu, damit neu eingeschaltete Aufgabenobjekte
  darin stehen.

### 0.5.1

- Nebenaufgaben zum Zerstören (Sabu-Statuen, Godais schicke Autos): Das Hinführen bringt dich jetzt neben das
  Ziel auf seine Linie (vorher landetest du teils obendrauf) und sagt "Sabu-Statue ist rechts von dir, auf deiner
  Linie. Schlage mit X zu". Steht das Ziel erhöht, sagt es, wie hoch, und dass du springen musst.
- Jeder Treffer auf eine Statue oder ein Auto gibt einen hellen Ton und "Treffer, noch 3"; beim Zerbrechen ein
  Doppelton und "Sabu-Statue zerstört!".
- Godais schicke Autos stehen als Ziele im Navigator ("Schickes Auto, zerstörbar, Nebenaufgabe von Godai").

### 0.5.0

- Navigator, Kartenmarkierungen: Die Markierung im am weitesten fortgeschrittenen Gebiet gilt als Story-Ziel und
  steht ganz oben (z. B. Pennerviertel in Downtown); Markierungen in früheren Gebieten (z. B. Modeviertel, eine
  Nebenaufgabe) stehen weiter hinten. "Richtung Quest" beim Betreten eines Raums nennt jetzt das Story-Ziel.
- Bushaltestellen sind Navigator-Ziele ("Bushaltestelle", X halten). Liegt das Story-Ziel in einem anderen Gebiet,
  heißt der Eintrag z. B. "Bushaltestelle, Bus nach Bahnhof bringt dich zur Kartenmarkierung Pennerviertel" und
  steht oben.
- Bus-Menü: Bei jeder Haltestelle wird gesagt, welche Kartenmarkierung in ihrem Gebiet liegt.

### 0.4.9

- Bushaltestelle: Das Fahrtziel-Menü wird gesprochen. Beim Öffnen: wo du bist und welche Haltestellen der Stick
  erreicht ("Weiter: links Mall Entrance, rechts City Streets"). Beim Wählen: Name, Preis (oder "zu teuer"),
  "Kartenmarkierung", wenn dort eine Markierung liegt, und die nächsten Haltestellen. A fährt, B bricht ab.
- Navigator: Mehrere Kartenmarkierungen über denselben Ausgang stehen jetzt in einem Eintrag ("Weg zur
  Kartenmarkierung Skid Row und Fashion District, zuerst Tür nach Junk Yard") statt drei gleicher Einträge.
  Markierungen im aktuellen Gebiet stehen vorne, Markierungen in anderen Gebieten weiter hinten.

### 0.4.8

- Modusauswahl: Der Name jeder Option wird jetzt sicher mitgelesen ("Schwierigkeit, Normal" statt nur "Normal").
- Waffen-Hinweise ("Waffe Bank, X") kommen je Waffenart höchstens alle 15 Sekunden, im Kampf alle 40 Sekunden,
  statt bei jeder Bank erneut.
- Bushaltestellen-Ankunftspunkte erscheinen nicht mehr als zweite Tür im Navigator (z. B. "Tür nach Hintergasse"
  in Stadtstraßen 2, "Tür nach Schrottplatz" im Bahnhof), zu denen das Hinführen nie ankam.

### 0.4.7

- Hauptmenü, Dateiauswahl: Beim Betreten wird der gewählte Spielstand vollständig gelesen ("Datei A, Fertigstellung
  35 %, Downtown, Stadtstraßen") statt "Sub-area" und durcheinander gelesener Texte der anderen Spielstände.
- Modusauswahl: Jede Option wird mit Namen und Wert gelesen ("Anzahl der Spieler, 1 Spieler"), der Hinweis
  "How many players? >>" entfällt. Beim Umschalten (z. B. Normal/Schwer) wird der neue Wert sofort gesagt, auch bei
  schnellem Hin- und Herschalten.
- Missionsmeldungen, die beim Laden eines Spielstands im Hauptmenü auftauchen, werden nicht mehr vorgelesen.

### 0.4.6

- Boss-Mechaniken erleichtern, Hibari: Die Nadel trifft jetzt wirklich jedes Mal. Vorher prallte sie oft gar nicht
  ab, weil sie zuerst dich traf; jetzt trifft sie Hibari schon, wenn sie dir nahe kommt. Hibari bleibt 6 Sekunden
  länger benommen.
- Benommener Boss als Navigator-Ziel: Liegt Hibari benommen am Boden, steht sie ganz oben in der Zielliste. Linken
  Stick drücken führt dich direkt zu ihr (auch zwischen Gegnern, mit Rennen); "Bei Hibari. Angreifen!", sobald du
  nah genug auf ihrer Linie stehst. Rechten Stick drücken führt mit Ton hin. Steht sie wieder auf, endet die Führung.
- Das Mod-Menü ist jetzt auch auf dem Bildschirm zu sehen (für sehende Helfer): Menüname, alle Einträge mit Wert,
  der gewählte Eintrag hervorgehoben, darunter seine Hilfe und die Tasten. Die Sprachausgabe bleibt gleich.

### 0.4.5

- Neu unter Gegner und Kampf: "Schaden an Bossen" (normal, doppelt, vierfach, ein Treffer pro Phase). Bosse haben
  feste Kampfphasen; bei "ein Treffer pro Phase" bringt jeder deiner Treffer den Boss in die nächste Phase, nach
  zwei bis vier Treffern ist er besiegt. Ein einziger Treffer für den ganzen Kampf geht nicht, weil das Spiel die
  Phasen erzwingt. Bei Hibari zählen deine Treffer nur, wenn sie benommen am Boden liegt.
- Neu unter Gegner und Kampf: "Boss-Mechaniken erleichtern" (aus). Bei Hibari trifft die Zielnadel sie nach dem
  ersten Abprall immer, egal wo du stehst; lauf nur unter der Nadel durch. Danach stürzt sie und ist benommen:
  der Dreiklang und die Ansage sagen dir, wo sie liegt.
- Hibari, Zielnadel ohne Erleichterung: Die Berechnung beachtet jetzt auch die Tiefe. Die Nadel fliegt schräg zu
  dir und driftet nach dem Abprall weiter in der Tiefe; stehst du nicht auf Hibaris Linie, fliegt sie an ihr vorbei.
  Die Ansage nennt deshalb auch oben oder unten ("Gute Stelle: links 2 Meter, 1 Meter nach oben"); der Ton wird
  höher, wenn du zu weit oben bist, tiefer, wenn zu weit unten. Die Arena wurde in 0.4.4 nicht erkannt, daher kam
  immer "keine sichere Stelle"; behoben.
- Mehrere neue Gegner auf einmal werden alle genannt, zum Beispiel "2 neue Gegner: Schülerin links 3 Meter,
  Schülerin rechts 4 Meter". Vorher nannte der Mod nur eine, während das Radar der näheren folgte; daher kam der
  Ton manchmal von rechts, obwohl "links" angesagt wurde.

### 0.4.4

- Hibari, Zielnadel: Der Mod berechnet, wie die Nadel an Wänden, Boden und Decke abprallt, und sucht die nächste
  Stelle, von der aus sie Hibari trifft. Ansage "Gute Stelle: rechts 3 Meter", dann führt ein Ton dorthin (aus der
  Richtung der Stelle); hoher, gleichbleibender Ton = hier stehen bleiben. Beim Abschuss: "Nadel! Drunter durch!"
  (Vorhersage Treffer) oder "Nadel! Ausweichen!".
- Hibari benommen: Die Ansage nennt jetzt auch, wo sie liegt ("rechts 4 Meter").
- Fallengelassene Gegenstände (zum Beispiel ein Apfel) gelten nicht mehr als Hindernis.

### 0.4.3

- Eigene Lautstärke für jeden Ton: Im Mod-Menü folgt auf jeden Schalter mit Ton direkt seine Lautstärke (0 bis
  200 Prozent), zum Beispiel "Gegner-Radar", dann "Lautstärke Gegner-Radar". Neu sind Lautstärken für: hoher Ton
  auf deiner Linie, Boss-Ortung, Kampftöne, Angriffswarnung, Gesundheit, Rekrut, Peilton und geführte Navigation,
  Interaktion, Gegenstände, Wand und Hindernis, Abgrund und Spielzeug, Einsammeln, Geld. "Lautstärke aller Töne"
  (Töne und Lautstärke) bleibt die Grundlautstärke. Jede Änderung spielt den Ton vor.
- Boss-Ansagen mit Erklärung nur beim ersten Mal, danach kurz ("Zielnadel!", "Nadelhagel!", "Benommen, angreifen!").
- Hibari: Bei der Zielnadel sagt der Mod, in welche untere Ecke du gehen sollst (gegenüber von Hibari) und wie weit
  es ist. Dort unter der Nadel durchlaufen, nicht drüberspringen; dann prallt sie ab und trifft Hibari.

### 0.4.2

- Boss-Ortung (Gegner und Kampf, an): Der Boss hat ein eigenes Geräusch, getrennt vom Gegner-Radar, das dann den
  übrigen Gegnern folgt. Tiefes Doppel-Brummen von seiner Seite = nicht auf deiner Linie, höheres Doppel-Brummen =
  auf deiner Linie, schneller = näher. Ansteigender Ton = Boss in der Luft, gerade nicht erreichbar. Heller
  Doppelton = jetzt treffbar.
- Boss-Angriffe ansagen (Gegner und Kampf, an). Bei Hibari: "Nadelhagel, ausweichen", "Zielnadel kommt auf dich
  zu" (dazu schnelles hohes Ticken aus der Richtung der Nadel; tiefer, wenn sie zu Hibari zurückfliegt),
  "Getroffen, Hibari stürzt ab", "Hibari ist benommen am Boden, jetzt angreifen" mit Dreiklang, "Noch 3 Sekunden",
  "Hibari steht wieder auf", "Nadelwirbel, Abstand halten". Andere Bosse: der Name des Angriffs.
- So besiegst du Hibari: Sie fliegt meist oben und ist dann nicht zu treffen. Weiche der Zielnadel aus; prallt sie
  ab und trifft Hibari, stürzt sie und liegt etwa 7 Sekunden benommen am Boden. Dann angreifen.
- Rekrut: Ein Druck auf LT wurde doppelt angesagt ("kommt zu Hilfe" und "kämpft schon"); behoben. "1 Herz" statt
  "1 Herzen".

### 0.4.1

- Aufgabenbereiche als Navigator-Ziel: Stellen, an denen etwas beginnt, sobald du hineinläufst (Gespräch,
  Aufgaben-Gegenstand), heißen "Aufgabenbereich, hineinlaufen" und stehen ganz oben in der Zielliste. Danach
  heißen sie "schon betreten". Beispiel: im Pfandhaus der Bereich rechts am Tresen.
- Sabu-Statuen (Nebenaufgabe) sind Navigator-Ziele: "Sabu-Statue, zerstörbar". Angreifen, bis sie zerbricht.

### 0.4.0

- Gegner-Radar als Echolot: nur noch ein Ton pro Schlag. Tiefer Ton = Gegner nicht auf deiner Linie, hoher Ton =
  auf deiner Linie (jetzt treffen deine Angriffe). Langsam, wenn er weit weg ist, immer schneller, je näher er
  kommt. Der zusätzliche Klick entfällt.
- Neuer Schalter "Radar: oben und unten im tiefen Ton" (Gegner und Kampf, aus): Der tiefe Ton ist dann etwas
  höher bei Gegnern weiter oben und etwas tiefer bei Gegnern weiter unten.
- Hindernisse statt Wand: Läufst du gegen ein Möbelstück, eine Kiste oder ein Auto, kommt zweimal dumpfes Klopfen
  und "Hindernis, oben oder unten herumgehen". Wände und Raumgrenzen rauschen wie bisher. Steht ein Gegner im
  Weg, kommt kein Wandton mehr.
- Das Protokoll notiert, mit welchem Tiefenabstand deine Treffer landen (zum Feineinstellen der Linie).
- Neue Versionsnummern: nach 0.3.9 folgt 0.4.0 (die Version 0.3.10 war ein Zählfehler).
- Das Mod-Menü öffnet sich wegen des neuen Schalters einmal von selbst.

### 0.3.10

- Laufsteg: Automatisches Hinführen (linker Stick) holt vor einem Abgrund selbst Anlauf (ein Stück zurück, dann
  rennen) und springt an der Kante. Abgründe bis etwa 4,5 Meter werden eingeplant (vorher 3,5, zu wenig).
- Hinführen läuft nie mehr ohne Sprung über eine Kante, sondern hält davor an.
- Geführte Navigation am Abgrund: Ansage mit der Breite und wie man springt; an der Kante ein hoher Doppelton =
  jetzt A drücken. Ohne ganzen Weg sagt sie das, statt "Gleich da".
- Fehler behoben, der nach einem Sturz das Hinführen störte.

### 0.3.9

- Geführte Navigation: Rechten Stick kurz drücken (oder Alt+F8). Du läufst selbst, der Mod zeigt den Weg:
  - Ein Ortungston kommt aus der Richtung, in die du gehen sollst (links/rechts).
  - Tonhöhe: gleich = du bist auf der Linie, tiefer = du bist zu weit unten, höher = du bist zu weit oben.
  - Ansagen für jedes Wegstück ("rechts 4 Meter, 1 Meter nach oben"), "Hindernis, hochspringen" und
    "Abgrund, mit Anlauf springen". Am Ziel kommt der Ankunftston mit Hinweis.
  - Nochmal rechten Stick drücken beendet sie.
- Automatisches Hinführen jetzt mit dem LINKEN Stick (drücken), auch zu bettelnden Gegnern und Gegenständen.
  Die Verhöhnung des Spiels auf dem linken Stick entfällt dafür. Im Mod-Menü (Navigation und Hinführen,
  "Linker Stick: automatisches Hinführen") abschaltbar; dann gilt die alte Belegung.
- Rechten Stick halten schaltet weiterhin den Peilton.
- Hinführen springt über Abgründe (bis etwa 3,5 Meter, mit Anlauf), zum Beispiel auf dem Laufsteg.
- "Vorsicht, Abgrund" wird je Abgrund nur noch einmal gesagt, bis du dich entfernt hast; der Warnton kommt
  seltener.
- Das Mod-Menü öffnet sich wegen des neuen Eintrags einmal von selbst.

### 0.3.8

- Rekruten (neuer Schalter "Rekruten-Ansagen" unter Gegner und Kampf, an):
  - LT oder LB ruft deinen Rekruten: Ton und "Reina kommt zu Hilfe, 3 von 3 Herzen".
  - Passiert nichts, sagt der Mod warum: kein Rekrut, keine Herzen mehr, kämpft schon oder noch nicht bereit
    (mit Sekunden).
  - Ansage, wenn der Rekrut getroffen wird (Herzen übrig) und wenn er wieder bereit ist.
  - Der Status (F5 oder rechter Stick rechts) nennt den Rekruten mit Herzen und ob er bereit ist.
- "Abgestürzt" kommt nur noch bei einem echten Sturz in die Tiefe, nicht mehr beim Heruntersteigen von Möbeln,
  Stufen oder Bühnen.

### 0.3.7

- Ausgänge, die man durch Hineinlaufen benutzt (zum Beispiel im Baugebäude vom Aufzug aus weiter), haben jetzt das
  richtige Ziel: Hinführen läuft zu einer Stelle, die wirklich im Ausgangsbereich liegt, statt am Rand stehen zu
  bleiben.
- Das Raumprotokoll nennt zusätzlich Skripte und Zwischensequenzen des Raums (hilft bei der Fehlersuche).

### 0.3.6

- Mod-Menü mit Untermenüs: Sprache und Stimme, Vorlesen, Gegner und Kampf, Navigation und Hinführen, Töne und
  Lautstärke, Erweitert. A oder Eingabe öffnet ein Untermenü, B oder Rücktaste (oder der Eintrag "Zurück") geht
  zurück. Donation, Accessibility Mods by Grybyx, Speichern und Verwerfen stehen weiter im Hauptmenü.
- Nur noch ein Eintrag "Stimme für …": Er zeigt die Stimmen der Sprache, in der der Mod gerade spricht (also der
  Spielsprache). Deine bisherige Wahl wird übernommen.
- Hinführen erkennt Abgründe und Löcher im Boden und geht um sie herum (zum Beispiel auf der Baustelle).
  Stürzt du trotzdem ab, endet das Hinführen mit "Abgestürzt" statt vom Startpunkt aus weiterzulaufen.
- Kletterstellen: Hinführen geht direkt an die Kletterstelle und klettert selbst hoch (oder von oben runter),
  dann kommt "Oben angekommen". Klappt es nicht, sagt der Mod das.
- Das Mod-Menü öffnet sich wegen der neuen Ordnung beim nächsten Start einmal von selbst.

### 0.3.5

- Neue Wahl der Sprachausgabe im Mod-Menü (zweiter Eintrag "Sprachausgabe"), umgesetzt mit Prism von Ethin Probst:
  - OneCore, Windows-Stimmen (Standard, empfohlen): die modernen Windows-Stimmen wie Microsoft Katja oder Hedda.
  - SAPI: die klassischen SAPI-Stimmen wie bisher, auch 32-Bit-Stimmen wie Eloquence.
  - Screenreader: dein laufender Screenreader (NVDA, JAWS, ZDSR, System Access, ZoomText und andere) spricht mit
    seiner eigenen Stimme und seinem Tempo, Texte erscheinen auch auf der Braillezeile. Läuft kein Screenreader,
    spricht OneCore, und der Mod sagt das an.
- Die Wahl gilt sofort, du hörst die neue Ausgabe direkt im Menü.
- Deutsche und englische Stimme merkt sich der Mod getrennt für OneCore und SAPI.
- Das Mod-Menü öffnet sich wegen des neuen Eintrags beim nächsten Start einmal von selbst.

### 0.3.4

- Ankunftstür: Die Sperre gegen ungewolltes Zurückgehen greift jetzt auch, wenn das Spiel die Tür sofort beim Erscheinen
  anbietet (Einkaufszentrum: Läden und Fressmeile).
- "Weg blockiert" bei gesperrten Türen oder Kampfbereichen heißt jetzt "Weg versperrt … gerade gesperrt, meist bis alle
  Gegner besiegt sind oder die Geschichte ihn öffnet".

### 0.3.3

- Hinführen kann jetzt auf Möbel und Stufen springen, wenn der Weg darüber führt (zum Beispiel in Pattinsons Haus über
  Sofa und Regale zu Pattinson, oder auf die Stufe vor der Tür zum Hinterhof). Um niedrige Hindernisse läuft es weiter
  lieber herum.
- Pattinsons Haus: Nach dem Nehmen der Schlüssel gibt es keine Spielzeug-Warnungen und Sprünge mehr.

### 0.3.2

- Pattinsons Haus: Die quietschenden Stellen ziehen sich quer durch den Raum, man muss über sie springen. Das Hinführen
  sucht die schmalste Stelle, nimmt Anlauf und springt selbst (A). Selbst springst du mit A; die Warnung sagt jetzt
  "Vorsicht, Spielzeug …, mit A drüberspringen".

### 0.3.1

- Pattinsons Haus: Die quietschenden Stellen sind lange schräge Streifen. Der Mod prüft jetzt ihre echte Form statt
  eines groben Rechtecks; Hinführen findet den Weg dazwischen, und "Vorsicht, Spielzeug" kommt nur noch, wenn wirklich
  eine Stelle vor dir liegt. Das letzte Stück zum Ziel geht nie quer über eine solche Stelle.

### 0.3.0

- Töne lernen: Im Mod-Menü spielt jede Funktion mit eigenem Ton diesen Ton nach der Ansage vor (abschaltbar mit
  "Töne im Mod-Menü vorspielen"). Neuer Eintrag "Alle Töne anhören" spielt alle Töne mit Erklärung, wie Umschalt+F6.
- Pattinsons Haus: Pattinson schläft, quietschendes Spielzeug weckt ihn, dann fliegst du raus. Der Mod sagt das beim
  Betreten an, warnt mit hellem Doppelpiep und "Vorsicht, Spielzeug links", wenn Spielzeug direkt vor dir liegt, und
  das Hinführen geht um das Spielzeug herum. Neues Ziel "Pattinson, Schlüssel nehmen": dort X halten.
- Das Mod-Menü öffnet sich wegen der neuen Einträge beim nächsten Start einmal von selbst.

### 0.2.9

- Gegner auf deiner Linie: Steht der nächste Gegner auf gleicher Höhe wie du (weder weiter oben noch weiter unten),
  folgt jedem Klopfen ein heller Klick; dann treffen deine Angriffe. Steht er höher, klopft es deutlich höher,
  steht er tiefer, deutlich tiefer. Abschaltbar im Mod-Menü ("Heller Klick, wenn ein Gegner auf deiner Linie ist").
- Personen und Läden: X halten reicht jetzt; der Mod verhindert dabei den Schlag, der das Halten bisher unterbrochen
  hat (vorher half nur X zusammen mit Blocken). Ist ein Gegner näher als 3 Meter, schlägt X wie gewohnt.
- Das Mod-Menü öffnet sich wegen des neuen Eintrags beim nächsten Start einmal von selbst.

### 0.2.8

- Dialoge und Untertitel werden nur noch vorgelesen, wenn sie im Mod-Menü eingeschaltet sind, auch bei Gesprächen mit
  Personen.
- Türen: Das Hinführen endet erst, wenn du wirklich im Türbereich stehst; dann öffnet "Türen nach dem Hinführen öffnen"
  die Tür zuverlässig. Das Ziel liegt jetzt etwas innerhalb des Türbereichs statt an seinem Rand.

### 0.2.7

- Personen: Hältst du bei einer Person X länger als 1,5 Sekunden und das Spiel startet kein Gespräch, startet der Mod
  es (die Regeln des Spiels gelten weiter, etwa kein Gespräch im Kampf). Der Grund wird ins Protokoll geschrieben.

### 0.2.6

- Personen, Läden und Objekte: Das Hinführen endet erst, wenn das Spiel die Interaktion anbietet, und sagt richtig,
  ob X gedrückt oder gehalten werden muss (Personen wie Godai: X halten).

### 0.2.5

- Während eines Kampfes redet niemand: Der Mod sagt das jetzt, statt still zu bleiben.

### 0.2.4

- Kein ungewolltes Zurückgehen mehr: Nach einem Raumwechsel stehst du im Bereich der Tür, durch die du gekommen bist.
  X (gehalten oder zum Angreifen) bringt dich dort nicht mehr sofort zurück. Erst ein paar Schritte weg, dann geht
  es wie gewohnt. Wählst du diese Tür im Navigator und lässt dich hinführen, geht es sofort.
- Neue Gegner werden mit der Seite angesagt, auf der sie beim Sprechen gerade sind; veraltete Ansagen entfallen.
- Hinführen weicht Bänken, Mülltonnen und anderen großen Gegenständen aus.
- Optionen im Hauptmenü: Schalter, Textgeschwindigkeit und Lautstärken sagen den gewählten Wert.
- "Speichern & beenden" warnt: Das Spiel speichert nur beim Betreten eines Raums.
- Ladennamen auch beim Herantreten richtig.

### 0.2.3

- Läden: Dein Geld wird angesagt, sobald die Ansage des Ladens fertig ist, und wird nicht mehr abgeschnitten.
  Nach jedem Kauf folgt "Noch … Dollar". Rechter Stick nach rechts oder F5 sagt im Laden jederzeit dein Geld.
- Nach dem Kauf fragt das Spiel "Jetzt benutzen?": Der Mod ergänzt "A isst es sofort, B legt es ins Inventar."
- "???" bei Waren heißt jetzt "Wirkung noch unbekannt" (die Wirkung zeigt das Spiel erst nach dem ersten Essen).

### 0.2.2

- Läden heißen jetzt richtig (vorher hießen manche Stände "Tony's Toiletries", zum Beispiel Merv's Burger und
  Discount Sushi vor dem Einkaufszentrum).

### 0.2.1

- Bettelnde Gegner zählen nicht mehr als "Gegner in der Nähe": Hinführen, Peilton und Kampferkennung werden durch sie
  nicht mehr blockiert.
- Läden: Die Ansage "Dein Geld" kommt jetzt zuverlässig beim Betreten des Ladens.

### 0.2.0

- Einstellungen des Spiels: Schalter sagen Name und gewählten Wert ("Untertitel: An"), ebenso Textgeschwindigkeit
  und Lautstärken in Prozent. Beim Umschalten wird der neue Wert angesagt.
- Läden: Beim Öffnen "Dein Geld: … Dollar", nach jedem Kauf "Noch … Dollar". Zu teure Waren sagen "zu teuer".
- Hinführen ist schneller: Auf langen geraden Strecken rennt die Figur (Mod-Menü "Beim Hinführen rennen").
- Türen: Das Hinführen geht das letzte Stück direkt in den Türbereich und hält danach X für dich, du gehst sofort
  in den nächsten Raum (Mod-Menü "Türen nach dem Hinführen öffnen"). Linken Stick bewegen bricht ab.
- Das Mod-Menü öffnet sich wegen der neuen Einträge beim nächsten Start einmal von selbst.

### 0.1.9

- Peilton: Schaltet das Hinführen den Peilton ein, geht er mit dem Ende des Hinführens wieder aus. Er bleibt nur an,
  wenn du ihn selbst eingeschaltet hast (rechten Stick halten oder F8).
- Ist ein Gegner näher als etwa 4 Meter, schweigt der Peilton; das Klopfen des Gegners hat Vorrang.
- Hinführen bei nahem Gegner startet gar nicht erst: "Gegner in der Nähe, erst kämpfen."
- Handy, Gebietskarte: Nach A auf einem Gebiet werden Gebiet, Standort, Missionsziele und besuchte Räume angesagt.

### 0.1.8

- Belohnungen (zum Beispiel nach dem Endgegner): jede Belohnung wird vollständig angesagt ("1000 Erfahrung",
  "100 Dollar", "Schulschlüssel") mit "1 von 4" und "Weiter mit A". Mit A geht es zur nächsten Belohnung.
- Handy (Start, das Pausemenü des Spiels): beim Öffnen "Handy, das Spiel ist pausiert" und welche Seite mit LT und RT
  erreichbar ist. Start schließt das Handy.
  - Seite Charakter: Level und Erfahrung; die Fächer nennen Speise, Beschreibung und Wirkung. A isst die Speise.
  - Seite Karte: Gebiete mit "Du bist hier", Missionszielen und besuchten Räumen; Aufgaben mit Ort,
    A öffnet die Einzelheiten. A auf einem Gebiet öffnet die Gebietskarte (LT/RT wechseln, B zurück).
  - Seite Bewegungen: Name, Art und die komplette Tastenfolge jeder Technik.
  - Seite Rekruten: Name und Beschreibung.
- Neue Kartenmarkierungen werden angesagt. Kartenmarkierungen sind jetzt sofort nach dem Raumwechsel bekannt.
- Zwischensequenz-Räume heißen wie der eigentliche Raum. Doppelte Ankunftsansage zusätzlich abgefangen.

### 0.1.7

- Verschlossene Türen: Bei der Ankunft sagt der Mod jetzt klar "Diese Tür ist verschlossen. Das Spiel öffnet sie erst
  später, nimm einen anderen Ausgang." (zum Beispiel die Umkleide am Schwimmbad). Keine doppelte Ankunftsansage mehr.
- Gegnerwellen: Viele Räume schicken etwa 20 Sekunden nach dem letzten besiegten Gegner eine neue Welle.
  Der Mod sagt das jetzt an, wenn alle Gegner eines Raums besiegt sind.
- Türziel korrigiert: Der Mod peilt nur noch den echten Türbereich an, nicht mehr die Stelle, an der Spieler beim
  Betreten erscheinen (das führte im Schwimmbad am Ausgang zum Basketballplatz vorbei).
- Wegfinder: Steht die Figur dicht an einer Kante oder einem Sprungbrett, sucht er notfalls mit schmalerem Körper.

### 0.1.6

- Rekrutieren: Bettelt ein Gegner, wird er sofort zum Navigator-Ziel. Rechten Stick kurz drücken läuft direkt
  in ihn hinein, damit du ihn greifst. Sobald du ihn hältst: Griff-Ton und "Gegriffen. Jetzt LT drücken zum Rekrutieren!".
  Klappt es, hörst du einen aufsteigenden Vierklang und "Rekrutiert!". Klappt es nicht, sagt der Mod warum
  (Gegner bettelt nicht mehr, oder deine Hilfe ist gerade im Einsatz).
- Einsammeln: Essen kann das Spiel nur aufheben lassen, wenn deine Gesundheit nicht voll ist. Mit "unverwundbar"
  ist sie immer voll; deshalb ließ sich das Spicy Chili nicht einsammeln. Essen wird bei voller Gesundheit nicht
  mehr als Ziel angeboten, und der Mod sagt es dir an. Gegenstände, die man nur berühren muss, heißen jetzt
  "Einfach darüber laufen" statt "X drücken". Das Hinführen zu Gegenständen hält genauer an.
- Neuer Wegfinder für das Hinführen: Er kennt Säulen, Tische, Kisten und Wände und läuft um sie herum
  (vorher blieb er zum Beispiel im 2. Etage Flur B an einer Säule hängen).
- Sackgassen-Hinweis nennt jetzt auch den Weg, zum Beispiel "Weg: 1 Meter nach unten, dann links 4 Meter".
- "Angekommen" kommt nicht mehr doppelt. Türansagen beim Vorbeilaufen höchstens alle 15 Sekunden.

### 0.1.5

- Schutz vor Schaden (Mod-Menü, ganz oben bei den Funktionen): aus, halber Schaden oder unverwundbar.
  Treffer hörst du weiterhin; bei "unverwundbar" klingt der Treffer weicher. Das Mod-Menü öffnet sich einmal,
  damit du die neue Einstellung wählen kannst.
- Kartenmarkierungen als Ziele: Mit dem rechten Stick hoch/runter (oder Umschalt+F8) stehen die markierten Räume
  jetzt ganz oben in der Zielliste, zum Beispiel "Weg zur Kartenmarkierung Schuldach, zuerst Tür nach 2. Etage Flur A".
  Rechten Stick kurz drücken führt dich zum passenden Ausgang. Kennt der Mod den Weg noch nicht, schlägt er einen
  noch nicht besuchten Ausgang zum Erkunden vor.

### 0.1.4

- Keine Ortungstöne mehr während Videosequenzen, Tutorials, Szenenübergängen und Spielszenen, in denen das Spiel
  die Steuerung übernimmt.
- "Angekommen" beim Peilton nur noch einmal pro Ziel und nie mitten im Kampf (dann nur der Ton).
- Verschlossene Türen (zum Beispiel die Schultoilette am Anfang) heißen "verschlossen" und stehen am Ende der Zielliste.
  Der Mod merkt sie sich in RCGAccess\verschlossen.txt und vergisst sie wieder, sobald du durch die Tür gehst.
- Waffenhinweise kürzer ("Kette, X") und pro Waffe höchstens alle 20 Sekunden.
- Spiel vorbei: Fortsetzen und Beenden werden als Auswahl mit Position angesagt.
- Copyright-Texte im Titel werden nicht mehr vorgelesen.
- Richtung Quest über die Markierungen der Handy-Karte: Kennt der Mod den Weg zu einem markierten Raum,
  heißt der passende Ausgang "Richtung Quest". Umschalt+F3 nennt die markierten Räume.
- Bettelnde Gegner: zwei bittende Töne von ihrer Seite und die Ansage, wie man sie rekrutiert.
- Bewaffnete Gegner: Ansage "Schülerin hat Kette, links"; ihr Klopfen klingt heller.

### 0.1.3

- Hinführen jetzt mit dem RECHTEN Stick (kurz drücken). Den linken Stick drücken benutzt das Spiel selbst (Verhöhnung).
  Peilton an/aus: rechten Stick gedrückt halten.
- Türen schweigen, solange ein Kampfbereich gesperrt ist.
- Neuer Ton: Verlässt du den Bereich einer Tür (oder eines anderen Objekts), hörst du einen kurzen fallenden Ton.
  So weißt du genau, ob du noch an der Tür stehst. Zum Öffnen an der Tür stehen bleiben und X halten.
- Das Hinführen zu einer Tür läuft bis in die Mitte des Türbereichs und meldet dann "Angekommen".

### 0.1.2

- Türen: Der Mod peilt jetzt den Bereich vor der Tür an, in dem man stehen muss (den Interaktionsbereich des Spiels),
  statt eines geschätzten Punkts. Das gilt für Peilton, Richtungsangaben, Sackgassen-Hinweis und Hinführen.
- Beim Hinführen zu einer Tür kommt "Angekommen" genau dann, wenn das Spiel die Tür benutzbar macht; danach X halten.
- Der Mod schreibt beim Betreten jedes Raums und bei blockiertem Hinführen ein Raumprotokoll
  (Türen, Wände, Grenzen) in RCGAccess\Protokolle. Damit kann ich Ausgänge, die noch nicht gefunden werden, genau einordnen.

### 0.1.1

- Gegner-Klopfen, Angriffswarnung und Siegton kommen deutlich von der Seite des Gegners.
- Gegner besiegt: fallender Dreiklang von der Seite des Gegners. Im Kampfbereich bei den letzten drei Gegnern zusätzlich "Noch 2" usw.
- Anzahl der Gegner auf Knopfdruck: Der Mod nimmt automatisch eine Controller-Taste, die das Spiel nicht benutzt
  (einstellbar im Mod-Menü unter "Taste für Anzahl der Gegner"). Tastatur: Strg+F5.
- Eingesammeltes wird angesagt (zum Beispiel Essen mit Heilung, Gegenstände), mit drei hellen Tönen.
- Wichtige Gegenstände und Essen: Nach dem Kampf sagt der Mod, wo sie liegen, und macht sie zum Navigator-Ziel.
  Rechten Stick drücken führt hin (seit 0.1.3).
- Keine Ansagen mehr aus verdeckten Fenstern (geschlossenes Handy-Menü, versteckte Einblendungen).
- Ansagen des Rektors und andere Erzähltexte werden vorgelesen.
- Hinführen zu Türen: Der Mod läuft zum begehbaren Punkt vor der Tür und meldet die Ankunft.
- Modusauswahl: Einträge nennen jetzt auch ihren Namen, zum Beispiel "Schwierigkeit, Normal".

### 0.1.0

- Erste Version: gesprochene Menüs, Dialoge, Tutorials und Einblendungen, Gegner-Radar mit Klopfen,
  Angriffswarnung, Gesundheitstöne, Navigator mit Peilton zu Ausgängen, Läden und Personen,
  automatisches Hinführen, Hinweis bei Sackgassen, Raumansage, Gruben-Warnung, eigenes Mod-Menü (F11).
