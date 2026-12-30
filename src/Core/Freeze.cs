using System;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Video;

namespace RCGAccess
{
    /// <summary>Stops the game completely (time, sound, videos) and takes the controller away from it. Used by the mod
    /// menu, the announcement of the controls and the scene description; only one of them is active at a time.</summary>
    public static class Freeze
    {
        private static bool _on;
        private static float _timeScale = 1f;
        private static readonly List<KeyValuePair<ControllerMap, bool>> _maps = new List<KeyValuePair<ControllerMap, bool>>();
        private static readonly List<VideoPlayer> _videos = new List<VideoPlayer>();
        private static EventSystem _eventSystem;
        private static bool _eventSystemWasEnabled;

        public static bool On { get { return _on; } }

        public static void Begin()
        {
            if (_on) return;
            _on = true;
            try { _timeScale = Time.timeScale; Time.timeScale = 0f; } catch { }
            _maps.Clear();
            try
            {
                if (ReInput.isReady)
                {
                    foreach (Player p in ReInput.players.GetPlayers(true))
                        foreach (ControllerMap m in p.controllers.maps.GetAllMaps())
                        {
                            _maps.Add(new KeyValuePair<ControllerMap, bool>(m, m.enabled));
                            m.enabled = false;
                        }
                }
            }
            catch (Exception e) { Log.Error("Freeze.Rewired", e); }
            try
            {
                _eventSystem = EventSystem.current;
                if (_eventSystem != null) { _eventSystemWasEnabled = _eventSystem.enabled; _eventSystem.enabled = false; }
            }
            catch { }
            _videos.Clear();
            try
            {
                foreach (VideoPlayer v in UnityEngine.Object.FindObjectsOfType<VideoPlayer>())
                    if (v.isPlaying) { v.Pause(); _videos.Add(v); }
            }
            catch { }
            Speech.SetGamePaused(true);
        }

        /// <summary>Every frame while the game is stopped: keep it so even if something else changed the time.</summary>
        public static void Hold()
        {
            if (_on && Time.timeScale != 0f) { _timeScale = Time.timeScale; Time.timeScale = 0f; }
        }

        public static void End()
        {
            if (!_on) return;
            _on = false;
            try { Time.timeScale = _timeScale; } catch { }
            foreach (KeyValuePair<ControllerMap, bool> kv in _maps)
            {
                try { if (kv.Key != null) kv.Key.enabled = kv.Value; } catch { }
            }
            _maps.Clear();
            try { if (_eventSystem != null) _eventSystem.enabled = _eventSystemWasEnabled; } catch { }
            foreach (VideoPlayer v in _videos) try { if (v != null) v.Play(); } catch { }
            _videos.Clear();
            Speech.SetGamePaused(false);
        }
    }

    /// <summary>Short texts written directly at the place where they are spoken: German and English.</summary>
    internal static class L
    {
        public static bool En { get { return !Loc.IsGerman; } }
        public static string T(string de, string en) { return Loc.IsGerman ? de : en; }
        public static string F(string de, string en, params object[] args) { return string.Format(Loc.IsGerman ? de : en, args); }
    }
}
