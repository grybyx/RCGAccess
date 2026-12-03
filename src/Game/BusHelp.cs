using System;
using System.Collections.Generic;
using System.Reflection;
using RCG;
using UnityEngine;

namespace RCGAccess
{
    /// <summary>Speaks the bus stop menu (UI_BusStopMenu): where you are, the selected destination with price and
    /// map marker, and which stops the stick reaches from there. The game's own texts of this menu are ignored by
    /// UiReader, because they are mostly pictures.</summary>
    public static class BusHelp
    {
        private static readonly FieldInfo _fCur = typeof(UI_BusStopMenu).GetField("m_CurrentlySelectedNode", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo _fRes = typeof(UI_BusStopMenu).GetField("m_ResidentNode", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo _fSel = typeof(UI_BusStopMenu).GetField("m_SelectionMade", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo _fEntry = typeof(UI_BusStopNode).GetField("m_MyDataEntry", BindingFlags.Instance | BindingFlags.NonPublic);

        private static UI_BusStopMenu _menu;
        private static UI_BusStopNode _last;
        private static bool _open, _travelSaid;
        private static float _openAt;
        private static bool _introSaid;

        public static void OnEnable(UI_BusStopMenu m)
        {
            _menu = m; _open = true; _last = null; _travelSaid = false; _openAt = Time.realtimeSinceStartup;
            Log.Write("Bus-Menue geoeffnet");
        }

        public static void Update()
        {
            if (!_open) return;
            try
            {
                if (_menu == null || !_menu.gameObject.activeInHierarchy)
                {
                    _open = false;
                    if (!_travelSaid) { Speech.Say(Loc.T("bus_cancel"), true); Log.Write("Bus-Menue geschlossen"); }
                    return;
                }
                UI_BusStopNode cur = _fCur != null ? _fCur.GetValue(_menu) as UI_BusStopNode : null;
                UI_BusStopNode res = _fRes != null ? _fRes.GetValue(_menu) as UI_BusStopNode : null;
                bool chosen = _fSel != null && (bool)_fSel.GetValue(_menu);
                if (chosen && !_travelSaid && cur != null)
                {
                    _travelSaid = true;
                    string to = StopName(cur);
                    Log.Write("Bus: Fahrt nach " + to + " (" + cur.GetDestinationSceneName() + ")");
                    Speech.Say(Loc.T("bus_go", to), true);
                    return;
                }
                if (cur == null || cur == _last) return;
                if (Time.realtimeSinceStartup - _openAt < 0.15f) return; // the menu sets its nodes in OnEnable
                bool first = _last == null;
                _last = cur;
                string text = Describe(cur, res);
                if (first)
                {
                    string at = res != null ? StopName(res) : StopName(cur);
                    string head = Loc.T(_introSaid ? "bus_open_short" : "bus_open", at);
                    _introSaid = true;
                    text = head + " " + (cur == res ? Nexts(cur) : text);
                }
                Log.Write("Bus: " + text);
                Speech.Say(text, true);
            }
            catch (Exception e) { Log.Error("BusHelp", e); _open = false; }
        }

        private static BusStopData.BusStopEntry Entry(UI_BusStopNode n)
        {
            BusStopData.BusStopEntry e = _fEntry != null ? _fEntry.GetValue(n) as BusStopData.BusStopEntry : null;
            if (e == null) try { e = Singleton<BusStopData>.instance.GetEntry(n.m_StopName); } catch { }
            return e;
        }

        private static string NameOfEntry(BusStopData.BusStopEntry e, string fallback)
        {
            string name = null;
            if (e != null && !string.IsNullOrEmpty(e.m_SceneName)) name = GameInfo.RoomName(e.m_SceneName);
            if (string.IsNullOrEmpty(name) && e != null && !string.IsNullOrEmpty(e.m_LiveTextKey)) name = GameInfo.TranslateOr(e.m_LiveTextKey, null);
            if (string.IsNullOrEmpty(name)) name = (fallback ?? "").Replace("Bus Stop ", "");
            return name;
        }

        private static string StopName(UI_BusStopNode n) { return NameOfEntry(Entry(n), n.m_StopName); }

        /// <summary>"Mall Entrance, 10 dollars, map marker. Next: left Transit Station, right City Streets."</summary>
        private static string Describe(UI_BusStopNode n, UI_BusStopNode res)
        {
            List<string> parts = new List<string> { StopName(n) };
            if (n == res) parts.Add(Loc.T("bus_here"));
            else
            {
                float cost = n.CostToTravelTo();
                float money = Combat.Money(GameInfo.Player);
                parts.Add(cost > 0 ? (money >= 0 && money < cost ? Loc.T("bus_poor", money.ToString("0.##")) : Loc.T("bus_cost", cost.ToString("0.##"))) : "");
            }
            try
            {
                bool mission;
                List<string> marks = Navigator.MarkedScenes(out mission);
                string scene = (n.GetDestinationSceneName() ?? "").ToLower();
                string w = scene.Length > 0 ? string.Join("_", scene.Split('_'), 0, Math.Min(2, scene.Split('_').Length)) : "";
                List<string> names = new List<string>();
                foreach (string m in marks)
                    if (m == scene || (w.Length > 0 && m.StartsWith(w + "_"))) { string rn = GameInfo.RoomName(m); if (!names.Contains(rn)) names.Add(rn); }
                if (names.Count > 0) parts.Add(Loc.T("bus_mark", string.Join(" " + Loc.T("and") + " ", names.ToArray())));
            }
            catch { }
            parts.RemoveAll(string.IsNullOrEmpty);
            return string.Join(", ", parts.ToArray()) + ". " + Nexts(n);
        }

        /// <summary>Stops reachable with the stick from this one.</summary>
        private static string Nexts(UI_BusStopNode n)
        {
            List<string> dirs = new List<string>();
            BusStopData.BusStopEntry.NextDir[] all = { BusStopData.BusStopEntry.NextDir.Up, BusStopData.BusStopEntry.NextDir.Down, BusStopData.BusStopEntry.NextDir.Left, BusStopData.BusStopEntry.NextDir.Right };
            string[] keys = { "bus_dir_up", "bus_dir_down", "bus_dir_left", "bus_dir_right" };
            for (int i = 0; i < all.Length; i++)
            {
                string next;
                try
                {
                    if (!n.IsNextStopUnlocked(all[i], out next)) continue;
                    BusStopData.BusStopEntry e = Singleton<BusStopData>.instance.GetEntry(next);
                    dirs.Add(Loc.T(keys[i], NameOfEntry(e, next)));
                }
                catch { }
            }
            return dirs.Count > 0 ? Loc.T("bus_next", string.Join(", ", dirs.ToArray())) + "." : "";
        }
    }
}
