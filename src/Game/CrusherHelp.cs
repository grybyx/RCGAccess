using System;
using System.Reflection;
using RCG;
using UnityEngine;

namespace RCGAccess
{
    /// <summary>Junk Yard car crusher (quest "Zombie Crusher"): the walls close in while zombies come; when they are
    /// fully closed the game kills the player directly (WallCrusher.StateTranition_FullyClose → DeathEvent), so damage
    /// protection cannot help. Announces how far it has closed with the enemies left, and with "ease boss mechanics"
    /// it closes three times slower.</summary>
    public static class CrusherHelp
    {
        private static readonly FieldInfo _fOpen = typeof(WallCrusher).GetField("_CurrentOpenPercentage", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo _fSpeed = typeof(WallCrusher).GetField("_CloseSpeed", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo _fState = typeof(WallCrusher).GetField("_CurrentState", BindingFlags.Instance | BindingFlags.NonPublic);
        private static WallCrusher _crusher;
        private static int _nextMark, _pauses;
        private static string _lastState = "";
        private static readonly float[] Marks = { 0.75f, 0.5f, 0.25f, 0.1f };

        public static void OnStartClosing(WallCrusher w)
        {
            _crusher = w;
            _nextMark = 0; _pauses = 0; _lastState = "Closing";
            float speed = _fSpeed != null ? (float)_fSpeed.GetValue(w) : 0f;
            if (Settings.EaseCrusher && _fSpeed != null && speed > 0f) _fSpeed.SetValue(w, speed / 3f);
            Log.Write("Schrottpresse schliesst: Tempo " + speed.ToString("F4") + "/s" + (Settings.EaseCrusher ? ", Erleichterung: ein Drittel" : ""));
            Speech.Say(Loc.T(Settings.EaseCrusher ? "crusher_start_easy" : "crusher_start"), false);
        }

        public static void Update()
        {
            if (_crusher == null) return;
            try
            {
                if (!_crusher.isActiveAndEnabled) { _crusher = null; return; }
                string state = _fState != null ? _fState.GetValue(_crusher).ToString() : "";
                // an enemy knocked against a crusher wall stops it for a moment: short rising tone as feedback
                if (state == "WallHit" && _lastState != "WallHit")
                {
                    _pauses++;
                    Log.Write("Schrottpresse angehalten (Gegner an die Wand), " + _pauses + ". Mal");
                    Speech.Tone(Snd.Fight, 660, 70, 0, 0.7f, 0, 990, 0);
                }
                _lastState = state;
                if (state != "Closing" && state != "WallHit") { if (state == "FullyOpen" || state == "Opening") _crusher = null; return; }
                float open = _fOpen != null ? (float)_fOpen.GetValue(_crusher) : 1f;
                if (_nextMark < Marks.Length && open <= Marks[_nextMark])
                {
                    int closed = Mathf.RoundToInt((1f - Marks[_nextMark]) * 100f);
                    _nextMark++;
                    int left = Combat.LockRemaining();
                    string txt = left > 0 ? Loc.T("crusher_closed_n", closed, left) : Loc.T("crusher_closed", closed);
                    Log.Write("Schrottpresse: " + txt);
                    Speech.Tone(Snd.Hazard, 330, 160, 0, 0.8f, 1, 220, 0);
                    Speech.Say(txt, false);
                }
            }
            catch (Exception e) { Log.Error("CrusherHelp", e); _crusher = null; }
        }

        public static void OnSceneLoaded() { _crusher = null; }
    }
}
