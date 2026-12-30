using System;
using System.Collections.Generic;
using System.Reflection;
using RCG;
using UnityEngine;

namespace RCGAccess
{
    /// <summary>Boss Noize: she does not use the state machine of the other bosses, so her moves are read from her own
    /// controller. While she plays on the stage, notes fly on six lanes from the back to the front; a tone leads into the
    /// nearest gap between two lanes.</summary>
    public static class NoizeHelp
    {
        private static readonly BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly FieldInfo _fState = typeof(NOIZE_Controller).GetField("_currentState", F);
        private static readonly FieldInfo _fPaths = typeof(NOIZE_GuitarStringManager).GetField("_stringPaths", F);
        private static NOIZE_Controller _nc;
        private static NOIZE_GuitarStringPath[] _paths;
        private static float _findAt, _saidAt, _toneAt, _noteScanAt;
        private static bool _notes, _pathsLogged;
        private static NOIZE_Controller.NOIZEEntityStates _state = NOIZE_Controller.NOIZEEntityStates.Count;
        private static readonly HashSet<string> _told = new HashSet<string>();

        public static bool Hittable { get; private set; }
        /// <summary>She stands still and can be hit.</summary>
        public static bool Resting { get; private set; }

        public static void OnSceneLoaded()
        {
            _nc = null; _paths = null; _findAt = 0f; _notes = false; Hittable = Resting = false;
            _state = NOIZE_Controller.NOIZEEntityStates.Count;
        }

        public static void Update()
        {
            try
            {
                if (GameInfo.SceneName.IndexOf("YachtConcert", StringComparison.OrdinalIgnoreCase) < 0) return;
                if (GameInfo.Quiet) return;
                float now = Time.realtimeSinceStartup;
                if (_nc == null)
                {
                    if (now < _findAt) return;
                    _findAt = now + 1f;
                    _nc = UnityEngine.Object.FindObjectOfType<NOIZE_Controller>();
                    if (_nc == null) return;
                }
                RCG.Player p = GameInfo.Player;
                NOIZE_State st = _fState != null ? _fState.GetValue(_nc) as NOIZE_State : null;
                if (p == null || st == null) return;
                Vector3 pp = p.transform.position;
                Hittable = st.Damageable;
                NOIZE_Controller.NOIZEEntityStates s = st.State;
                Resting = st.Damageable && (s == NOIZE_Controller.NOIZEEntityStates.Idle || s == NOIZE_Controller.NOIZEEntityStates.Taunt
                    || s == NOIZE_Controller.NOIZEEntityStates.Tired || s == NOIZE_Controller.NOIZEEntityStates.ExitStun);
                if (s != _state && s != NOIZE_Controller.NOIZEEntityStates.HitReaction)
                {
                    bool wasResting = _state == NOIZE_Controller.NOIZEEntityStates.Idle || _state == NOIZE_Controller.NOIZEEntityStates.Taunt || _state == NOIZE_Controller.NOIZEEntityStates.Tired;
                    _state = s;
                    Log.Write("Noize: " + s + ", " + st.TimeInState.ToString("F1") + " s, " + (st.Damageable ? "verwundbar" : "nicht zu treffen") + ", Ort " + _nc.transform.position.ToString("F2") + ", Spieler " + pp.ToString("F2"));
                    Announce(s, wasResting, pp, now);
                }
                Notes(s, pp, now);
            }
            catch (Exception e) { Log.Error("NoizeHelp", e); }
        }

        private static string First(string key, string longText, string shortText) { return _told.Add(key) ? longText : shortText; }

        private static void Announce(NOIZE_Controller.NOIZEEntityStates s, bool wasResting, Vector3 pp, float now)
        {
            if (!Settings.BossMoves) return;
            string t = null;
            bool important = false;
            switch (s)
            {
                case NOIZE_Controller.NOIZEEntityStates.StageSong:
                    important = true;
                    t = Settings.EaseNoize ? First("song", L.T("Noize spielt auf der Bühne, dort ist sie nicht zu treffen. Die Noten tun dir nichts, warte ab.", "Noize plays on the stage, you cannot hit her there. The notes do not hurt you, just wait."), L.T("Noize spielt, warten.", "Noize plays, wait."))
                        : First("song", L.T("Noize spielt auf der Bühne, dort ist sie nicht zu treffen. Noten fliegen auf sechs Bahnen von hinten nach vorne. Folge dem Ton in die Lücke zwischen zwei Bahnen. Klingt er hoch und in der Mitte, bleib stehen.",
                            "Noize plays on the stage, you cannot hit her there. Notes fly on six lanes from the back to the front. Follow the tone into the gap between two lanes. When it sounds high and centred, stay there."),
                            L.T("Noize spielt, in die Lücke!", "Noize plays, into the gap!"));
                    break;
                case NOIZE_Controller.NOIZEEntityStates.ExitDrop:
                    important = true;
                    t = First("drop", L.T("Sie springt von der Bühne genau auf dich: schnell weg!", "She jumps off the stage right at you: move away!"), L.T("Sprung auf dich, weg!", "Jumps at you, move!"));
                    break;
                case NOIZE_Controller.NOIZEEntityStates.ExitStun:
                case NOIZE_Controller.NOIZEEntityStates.Idle:
                case NOIZE_Controller.NOIZEEntityStates.Taunt:
                case NOIZE_Controller.NOIZEEntityStates.Tired:
                    if (!Resting || wasResting) return;
                    important = true;
                    t = First("hit", L.T("Jetzt ist sie zu treffen! Noize ist ", "You can hit her now! Noize is "), L.T("Zuschlagen! ", "Hit now! ")) + GameInfo.Direction(pp, _nc.transform.position) + ".";
                    break;
                case NOIZE_Controller.NOIZEEntityStates.AxeSpin:
                    t = First("axe", L.T("Sie wirft ihre Axt, die kreist durch den Saal: Abstand halten!", "She throws her axe, it circles through the hall: keep away!"), L.T("Axt fliegt!", "Axe flying!"));
                    break;
                case NOIZE_Controller.NOIZEEntityStates.AxeCatch: t = L.T("Axt zurück", "axe back"); break;
                case NOIZE_Controller.NOIZEEntityStates.DashAttack: t = L.T("Sturmangriff!", "Charge!"); break;
                case NOIZE_Controller.NOIZEEntityStates.Slash: t = L.T("Hieb!", "Slash!"); break;
                case NOIZE_Controller.NOIZEEntityStates.Riff:
                    t = First("riff", L.T("Gitarrenriff: Kugeln verfolgen dich, in Bewegung bleiben!", "Guitar riff: orbs chase you, keep moving!"), L.T("Riff, Kugeln!", "Riff, orbs!"));
                    break;
                case NOIZE_Controller.NOIZEEntityStates.Portal:
                    t = First("portal", L.T("Sie verschwindet in einem Portal und kommt gleich woanders mit einer Schockwelle heraus.", "She vanishes into a portal and will come out elsewhere with a shock wave."), L.T("Portal!", "Portal!"));
                    break;
                case NOIZE_Controller.NOIZEEntityStates.PortalAttack: t = L.T("Schockwelle ", "Shock wave ") + GameInfo.Direction(pp, _nc.transform.position); break;
                case NOIZE_Controller.NOIZEEntityStates.StageEnter: important = true; t = L.T("Sie springt zurück auf die Bühne.", "She jumps back onto the stage."); break;
            }
            if (t == null || (!important && now - _saidAt < 0.9f)) return;
            _saidAt = now;
            if (Resting)
            {
                Speech.Tone(Snd.Boss, 523, 70, 0, 0.8f, 1, 523, 0);
                Speech.Tone(Snd.Boss, 784, 120, 0, 0.8f, 1, 784, 80);
            }
            Speech.Say(t, true);
        }

        /// <summary>The song: tone toward the nearest gap between two lanes at the player's depth.</summary>
        private static void Notes(NOIZE_Controller.NOIZEEntityStates s, Vector3 pp, float now)
        {
            if (now >= _noteScanAt)
            {
                _noteScanAt = now + 0.2f;
                NOIZE_GuitarButton[] notes = UnityEngine.Object.FindObjectsOfType<NOIZE_GuitarButton>();
                _notes = notes.Length > 0;
                if (Settings.EaseNoize)
                    foreach (NOIZE_GuitarButton n in notes)
                        foreach (Collider c in n.GetComponentsInChildren<Collider>()) c.enabled = false;
            }
            if (Settings.EaseNoize || !Settings.BossBeacon) return;
            if (s != NOIZE_Controller.NOIZEEntityStates.StageSong && !_notes) return;
            if (_paths == null)
            {
                NOIZE_GuitarStringManager m = NOIZE_GuitarStringManager.Instance;
                if (m == null || _fPaths == null) return;
                _paths = _fPaths.GetValue(m) as NOIZE_GuitarStringPath[];
            }
            if (_paths == null || _paths.Length < 2 || now < _toneAt) return;
            List<float> xs = new List<float>();
            foreach (NOIZE_GuitarStringPath l in _paths)
            {
                if (l == null) continue;
                Vector3 a = l.startPosition, b = l.endPosition;
                float t = Mathf.Abs(b.z - a.z) < 0.01f ? 1f : Mathf.Clamp01((pp.z - a.z) / (b.z - a.z));
                xs.Add(Mathf.Lerp(a.x, b.x, t));
            }
            xs.Sort();
            if (!_pathsLogged)
            {
                _pathsLogged = true;
                List<string> o = new List<string>();
                foreach (float x in xs) o.Add(x.ToString("F2"));
                Log.Write("Noize: Bahnen auf Hoehe des Spielers (z " + pp.z.ToString("F2") + "): " + string.Join(" ", o.ToArray()));
            }
            float best = float.MaxValue, gap = 0f, half = 1f;
            for (int i = 0; i + 1 < xs.Count; i++)
            {
                float mid = (xs[i] + xs[i + 1]) / 2f;
                if (Mathf.Abs(mid - pp.x) >= best) continue;
                best = Mathf.Abs(mid - pp.x); gap = mid; half = (xs[i + 1] - xs[i]) / 2f;
            }
            if (best == float.MaxValue) return;
            float dx = gap - pp.x, v = Settings.BossVolume / 100f * 0.7f;
            if (Mathf.Abs(dx) < Mathf.Max(0.25f, half * 0.35f))
            {
                _toneAt = now + 0.8f;
                Speech.RawTone(988, 70, 0, v * 0.8f, 0, 988, 0);
            }
            else
            {
                _toneAt = now + 0.22f;
                Speech.RawTone(587, 60, dx > 0 ? 0.9f : -0.9f, v, 0, 587, 0);
            }
        }
    }
}
