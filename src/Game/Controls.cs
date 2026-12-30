using System;
using System.Collections.Generic;
using UnityEngine;

namespace RCGAccess
{
    /// <summary>Announcement of the controls when the game is played for the first time: the game stops, the mod tells how
    /// to move, how to hit and which buttons do what, and waits for any key. R3 or F9 repeats, Ctrl only stops the speech.
    /// During the first half second no key counts, and the game goes on only when everything is released.</summary>
    internal static class Controls
    {
        /// <summary>Version of the text. When it rises, "only the first time" announces once more.</summary>
        public const int TextVersion = 1;

        private static bool _active, _shownThisSession, _releasing;
        private static float _since, _playingSince = -1f;

        public static bool Active { get { return _active; } }

        private static string Key(string action, string standard)
        {
            string b = Bindings.For(action);
            return b.Length > 0 ? b : standard;
        }

        public static string Text()
        {
            string t = L.T(
                "Steuerung. Du siehst die Straße von der Seite. Vor allem läufst du nach links und rechts. Hoch geht nach hinten, runter nach vorne in die Straße hinein. " +
                "Einen Gegner triffst du nur, wenn du auf seiner Linie stehst: erst hoch oder runter, bis der Radarton hell klingt, dann nah heran und zuschlagen. " +
                "Bewegen: linker Stick oder Steuerkreuz. Zweimal schnell zur Seite und halten: rennen. Zweimal schnell hoch oder runter: ausweichen. ",
                "Controls. You see the street from the side. You mainly walk left and right. Up goes toward the back, down toward the front of the street. " +
                "You can only hit an enemy who is on your line: first go up or down until the radar tone sounds bright, then move close and hit. " +
                "Move: left stick or d-pad. Twice quickly to the side and hold: run. Twice quickly up or down: dodge. ");
            t += L.F("Schneller Schlag: {0}. Starker Schlag: {1}. Spezialangriff: {2}. Springen: {3}. Abwehren: {4}. Rekruten rufen: {5}. Tür öffnen, ansprechen, einkaufen: {0} halten. Handy mit Karte, Aufgaben und Pause: {6}. ",
                "Quick hit: {0}. Heavy hit: {1}. Special attack: {2}. Jump: {3}. Block: {4}. Call the recruit: {5}. Open a door, talk, shop: hold {0}. Phone with map, quests and pause: {6}. ",
                Key("QuickAttack", "X"), Key("HeavyAttack", "Y"), Key("SpecialAttack", "B"), Key("Jump", "A"), Key("Block", "RB"), Key("Recruit", "LB"), Key("Start", "Start"));
            if (Settings.PadKeys)
                t += L.F("Tasten des Mods: Rechter Stick hoch und runter wählt ein Ziel, {0} Rechter Stick links beschreibt den Raum, rechts sagt deine Gesundheit und dein Geld. ",
                    "Mod buttons: right stick up and down selects a target, {0} Right stick left describes the room, right tells your health and money. ",
                    Settings.LsWalk ? L.T("rechter Stick gedrückt führt dich mit Tönen hin, linker Stick gedrückt läuft von selbst hin.", "right stick pressed guides you there with tones, left stick pressed walks there by itself.")
                        : L.T("rechter Stick gedrückt läuft von selbst hin.", "right stick pressed walks there by itself."));
            t += L.T("F11 öffnet das Mod-Menü, Umschalt F3 sagt, wo die Geschichte weitergeht, Strg stoppt die Sprache. ", "F11 opens the mod menu, Shift F3 tells where the story goes on, Control stops speech. ");
            if (Settings.SceneEnabled) t += Scene.KeyText();
            return t;
        }

        private static bool Due()
        {
            if (Settings.ControlsAnnounce == 0 || _shownThisSession) return false;
            return Settings.ControlsAnnounce == 2 || Settings.ControlsShown < TextVersion;
        }

        /// <summary>Every frame; starts as soon as the player can really move for a second.</summary>
        public static void Update()
        {
            if (_active) { UpdateActive(); return; }
            if (!Due()) return;
            if (GameInfo.Quiet) { _playingSince = -1f; return; }
            float now = Time.realtimeSinceStartup;
            if (_playingSince < 0f) { _playingSince = now; return; }
            if (now - _playingSince < 1f) return;
            _active = true;
            _shownThisSession = true;
            _releasing = false;
            _since = now;
            Freeze.Begin();
            Log.Write("Steuerungsansage (Fassung " + TextVersion + ").");
            Speech.Say(Text() + L.T("Weiter mit einer beliebigen Taste. Rechter Stick gedrückt oder F9 wiederholt.", "Continue with any key. Right stick pressed or F9 repeats."), true);
        }

        private static void UpdateActive()
        {
            Freeze.Hold();
            if (_releasing)
            {
                if (!ModInput.AnyPadButton() && !Input.anyKey) End();
                return;
            }
            if (Time.realtimeSinceStartup - _since < 0.5f) return;
            if (ModInput.PadDown(Pad.RS) || ModInput.KeyPlain(KeyCode.F9))
            {
                Speech.Say(Text() + L.T("Weiter mit einer beliebigen Taste.", "Continue with any key."), true);
                return;
            }
            if (ModInput.Alt()) return; // Alt+F4 and Alt+Tab belong to Windows
            if ((Input.anyKeyDown && !ModInput.CtrlNow()) || ModInput.AnyPadDown()) _releasing = true;
        }

        private static void End()
        {
            _active = false;
            Freeze.End();
            if (Settings.ControlsShown < TextVersion) { Settings.ControlsShown = TextVersion; Settings.Save(); }
            Log.Write("Steuerungsansage beendet.");
            Speech.Say(L.T("Los geht's.", "Here we go."), true);
        }
    }
}
