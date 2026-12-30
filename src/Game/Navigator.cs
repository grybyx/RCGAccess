using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using RCG;
using UnityEngine;
using UnityEngine.AI;

namespace RCGAccess
{
    /// <summary>Exits and points of interest, beacon tone, guided walking ("Hinführen"), room announcements,
    /// dead-end hints, pit warnings, interaction hints and a learned room map for quest directions.</summary>
    public static class Navigator
    {
        public enum Kind { Exit, Shop, Person, Thing, Climb, Weapon, Item, Beggar, Boss }

        public class Target
        {
            public Kind Kind;
            public string Name;
            public Component Obj;
            public Door Door;
            public Collider Trigger;
            public DoorEnterDirection Dir;
            public bool IsEdge;
            public bool Seen = true;
            public bool QuestRoute;
            public string ToScene = "";
            public string RoomGoal;          // marked room this target leads to (navigator "room" target)
            public bool GoalHere;            // that marked room is the main goal (furthest area)
            public bool BusMain;             // bus stop that leads toward the main goal
            public bool BossWay;             // exit to a boss room or into the boss fight
            public Collider Area;            // walk-in area (quest trigger): the goal is a point inside it
            public string Hint;              // own arrival hint
            public Collider Hit;             // breakable quest object (Sabu statue, fancy car): its hit box

            public Vector3 RawPos
            {
                get
                {
                    if (Trigger != null) return Trigger.bounds.center;
                    return Obj != null ? Obj.transform.position : Vector3.zero;
                }
            }

            private Vector3 _goal, _goalFrom;
            private float _goalAt = -10f;

            /// <summary>Walkable point next to the target (doors often sit in the wall, outside the walkable floor).</summary>
            public Vector3 Pos
            {
                get
                {
                    // doors: the spot of the interaction area nearest to the player
                    if (Kind == Kind.Exit && Door != null && !IsEdge)
                    {
                        RCG.Player pl = GameInfo.Player;
                        Vector3 cp;
                        if (pl != null && Geometry.ClosestPoint(Door, pl.transform.position, out cp)) return cp;
                    }
                    // people, shops and objects: the spot of their interaction area nearest to the player
                    if ((Kind == Kind.Person || Kind == Kind.Shop || Kind == Kind.Thing) && Obj is InteractEntity && !(Obj is PickupObject))
                    {
                        RCG.Player pl = GameInfo.Player;
                        Vector3 cp;
                        if (pl != null && Geometry.ClosestPoint((InteractEntity)Obj, pl.transform.position, out cp)) return cp;
                    }
                    // walk-in areas: a reachable point inside
                    if (Area != null)
                    {
                        RCG.Player pl = GameInfo.Player;
                        Vector3 ip;
                        if (pl != null && Geometry.InsidePoint(Area, pl.transform.position, out ip)) return ip;
                    }
                    // breakables: beside the object on its line, on the player's side, so an attack hits it
                    if (Hit != null)
                    {
                        RCG.Player pl = GameInfo.Player;
                        if (pl != null) return BreakSpot(Hit, pl.transform.position);
                    }
                    // climbing spots: the side of the climbing surface facing the player, at the player's height
                    if (Kind == Kind.Climb && Obj is Climable)
                    {
                        RCG.Player pl = GameInfo.Player;
                        if (pl != null) return ClimbSpot((Climable)Obj, pl.transform.position);
                    }
                    Vector3 raw = RawPos;
                    float now = Time.realtimeSinceStartup;
                    if (now - _goalAt > 1f || (raw - _goalFrom).sqrMagnitude > 0.09f)
                    {
                        _goalFrom = raw;
                        _goalAt = now;
                        _goal = Walkable(raw);
                    }
                    return _goal;
                }
            }

            public bool Locked { get { return Kind == Kind.Exit && Door != null && DoorLocked(Door); } }

            public string Label()
            {
                string s = Name;
                if (RoomGoal != null) return s + (Locked ? ", " + Loc.T("locked") : "");
                if (Kind == Kind.Exit)
                {
                    if (Locked) s += ", " + Loc.T("locked");
                    else if (QuestRoute) s += ", " + Loc.T("quest_route");
                    else if (!Seen) s += ", " + Loc.T("unvisited");
                }
                return s;
            }
        }

        private static readonly List<Target> _targets = new List<Target>();
        private static int _sel;
        private static Component _selObj;
        private static string _selRoom;
        private static float _nextBuild;
        private static bool _beacon;
        private static bool _beaconByWalk; // beacon was switched on only for guided walking
        private static float _nextBeep;
        private static bool _arrivedSaid;
        private static Component _arrivedObj;

        // room announcement
        private static string _scene = "";
        private static float _announceAt = -1f;

        // guided walking
        public static bool AutoWalk;
        private static Target _walkTarget;
        private static float _walkStart;
        private static readonly List<Vector3> _path = new List<Vector3>();
        private static readonly List<int> _pathJumps = new List<int>();
        private static int _pathIdx;
        private static float _replanAt;
        private static Vector3 _stuckPos;
        private static float _stuckSince;
        private static int _stuckMode;
        private static float _pushUntil;

        // dead end
        private static float _deTimer;
        private static Vector3 _dePos;
        private static int _deDirH, _deDirV;
        private static float _deToneAt, _deSpeechAt;
        private static int _deVCount;

        // hazards
        private static readonly Dictionary<int, float> _hazardWarned = new Dictionary<int, float>();
        private static float _hazardSpeechAt;
        private static float _nextHazardScan;
        private static List<Collider> _pits = new List<Collider>();
        private static readonly HashSet<int> _hazardSpoken = new HashSet<int>();

        // interaction hints
        private static readonly Dictionary<int, float> _interactSaid = new Dictionary<int, float>();
        private static readonly HashSet<int> _inRange = new HashSet<int>();

        /// <summary>True while the game shows the interaction symbol of this object for player 1.</summary>
        public static bool InRange(Component c) { return c != null && _inRange.Contains(c.GetInstanceID()); }
        private static readonly Dictionary<int, InteractEntity> _inRangeObj = new Dictionary<int, InteractEntity>();

        /// <summary>True when the player stands at a person, shop or other object that needs X held (not a pickup).</summary>
        public static bool HoldTargetInRange()
        {
            foreach (KeyValuePair<int, InteractEntity> kv in _inRangeObj)
            {
                InteractEntity e = kv.Value;
                if (e == null || !_inRange.Contains(kv.Key) || e is PickupObject || e is Door) continue;
                if (e._howLongToHold > 0f && e.isActiveAndEnabled) return true;
            }
            return false;
        }

        // room map (learned)
        private static readonly Dictionary<string, HashSet<string>> _graph = new Dictionary<string, HashSet<string>>();
        private static bool _graphLoaded;

        private static FieldInfo _dtnDoor = typeof(DoorTrigger_Normal).GetField("myDoor", BindingFlags.Instance | BindingFlags.NonPublic);
        private static FieldInfo _storeName = typeof(InteractEntity_Store).GetField("_storeName", BindingFlags.Instance | BindingFlags.NonPublic);
        private static FieldInfo _npcName = typeof(InteractEntity_QuestNPC).GetField("_npcName", BindingFlags.Instance | BindingFlags.NonPublic);
        private static FieldInfo _envType = typeof(InteractEntity_Environment).GetField("_interactType", BindingFlags.Instance | BindingFlags.NonPublic);

        private static float _sceneAt;
        private static Door _cameDoor;
        private static bool _cameDone, _cameSaid;
        private static float _cameHeldSince = -1f;
        private static Vector3 _spawnPos;
        private static bool _spawnKnown;

        /// <summary>Remembers where the player appeared in the new room (first frame with a player).</summary>
        private static void TrackSpawn()
        {
            if (_spawnKnown || Time.realtimeSinceStartup - _sceneAt < 0.5f) return;
            RCG.Player p = GameInfo.Player;
            if (p == null) return;
            _spawnPos = p.transform.position;
            _spawnKnown = true;
        }

        /// <summary>True while the player still stands in the door they came through: holding X there (often still held
        /// from entering, or pressed for an attack) would take them straight back.</summary>
        public static bool BlockCameDoor(bool xHeld)
        {
            if (_cameDoor == null) return false;
            float now = Time.realtimeSinceStartup;
            RCG.Player cp = GameInfo.Player;
            bool movedAway = cp != null && _spawnKnown && Vector3.Distance(cp.transform.position, _spawnPos) > 3f;
            if (!InRange(_cameDoor) || movedAway)
            {
                _cameDoor = null; _cameDone = true;
                return false;
            }
            if (xHeld)
            {
                if (_cameHeldSince < 0) _cameHeldSince = now;
                if (!_cameSaid && now - _cameHeldSince > 0.5f && now - _sceneAt > 1.5f)
                {
                    _cameSaid = true;
                    Speech.Say(Loc.T("door_came"), false);
                }
            }
            else _cameHeldSince = -1f;
            return true;
        }

        public static void OnSceneLoaded(string scene)
        {
            _sceneAt = Time.realtimeSinceStartup;
            Guide = false; _guideTarget = null;
            _cameDoor = null; _cameDone = false; _cameSaid = false; _cameHeldSince = -1f; _spawnKnown = false;
            PathGrid.OnSceneLoaded();
            try
            {
                if (_lastDoorInRange != null && !string.IsNullOrEmpty(_scene)) ForgetLocked(_scene, _lastDoorInRange);
            }
            catch { }
            _lastDoorInRange = null;
            _targets.Clear();
            _selObj = null;
            _sel = 0;
            _nextBuild = 0;
            _hazardWarned.Clear();
            _interactSaid.Clear();
            _inRange.Clear();
            _inRangeObj.Clear();
            _pits.Clear();
            _nextHazardScan = 0;
            _knownItems.Clear();
            Geometry.OnSceneLoaded();
            _pendingItems.Clear();
            _nextItemScan = Time.realtimeSinceStartup + 1.5f;
            if (AutoWalk) StopWalk(null);
            if (scene != _scene)
            {
                _scene = scene;
                _announceAt = Time.realtimeSinceStartup + 0.8f;
            }
        }

        // ---------------- targets ----------------
        /// <summary>False for doors that are only arrival points (e.g. "DoorBusStopSpawn": where the bus drops you),
        /// with no switched-on trigger apart from the player spawn markers.</summary>
        private static bool HasEntry(Door d)
        {
            try
            {
                if (d.name.IndexOf("Spawn", StringComparison.OrdinalIgnoreCase) < 0) return true;
                foreach (Collider c in d.GetComponentsInChildren<Collider>(false))
                {
                    if (!c.enabled || !c.isTrigger) continue;
                    if (c.name.StartsWith("Player", StringComparison.OrdinalIgnoreCase)) continue;
                    return true;
                }
                return false;
            }
            catch { return true; }
        }

        private static readonly HashSet<string> _loggedOnce = new HashSet<string>();
        private static void LogOnce(string s) { if (_loggedOnce.Add(s)) Log.Write(s); }

        public static void BuildTargets()
        {
            _targets.Clear();
            try
            {
                Dictionary<Door, Collider> triggers = new Dictionary<Door, Collider>();
                foreach (DoorTrigger_Normal t in UnityEngine.Object.FindObjectsOfType<DoorTrigger_Normal>())
                {
                    Door d = _dtnDoor != null ? _dtnDoor.GetValue(t) as Door : null;
                    Collider c = t.GetComponent<Collider>();
                    if (d != null && c != null && !triggers.ContainsKey(d)) triggers[d] = c;
                }
                foreach (Door d in UnityEngine.Object.FindObjectsOfType<Door>())
                {
                    if (!d.isActiveAndEnabled) continue;
                    DoorData dd = d.DoorData;
                    if (string.IsNullOrEmpty(dd.ToScene)) continue;
                    // City Streets: the secret passage from Uptown comes out high above the street, there is no way back up
                    if (World.Canon(dd.ToScene) == "world_3_backalley" && World.Canon(GameInfo.SceneName) == "world_4_citystreets1")
                    { LogOnce("Tuer nur von oben erreichbar, uebergangen: " + d.name); continue; }
                    Target t = new Target();
                    t.Kind = Kind.Exit;
                    t.Obj = d;
                    t.Door = d;
                    t.ToScene = dd.ToScene;
                    t.Dir = dd.DoorEnterDirection;
                    Collider c;
                    if (triggers.TryGetValue(d, out c)) { t.Trigger = c; t.IsEdge = true; }
                    else if (d.GetComponent<DoorTrigger_Normal>() != null) { t.Trigger = d.GetComponent<Collider>(); t.IsEdge = true; }
                    else if (!HasEntry(d)) { LogOnce("Tuer ohne Eingang uebergangen: " + d.name + " nach " + dd.ToScene); continue; }
                    try { t.Seen = PlayerGlobalInventory.instance == null || PlayerGlobalInventory.instance.HaveYouSeenScene(dd.ToScene); } catch { }
                    t.Name = Loc.T(t.IsEdge ? "exit_to" : "door_to", GameInfo.RoomName(dd.ToScene), Loc.T("edir_" + dd.DoorEnterDirection.ToString().ToLower()));
                    if (d.GetComponent<DoorTrigger>() != null && t.Trigger == null) { t.Trigger = d.GetComponent<Collider>(); t.IsEdge = true; }
                    if (World.Canon(dd.ToScene) == World.Canon(GameInfo.SceneName))
                    {
                        // a trigger into the same room's next part, e.g. "ToBossFight" in the abandoned subway
                        bool boss = d.name.IndexOf("Boss", StringComparison.OrdinalIgnoreCase) >= 0 || d.name.IndexOf("Fight", StringComparison.OrdinalIgnoreCase) >= 0;
                        t.Name = Loc.T(boss ? "boss_fight_on" : "pass_on");
                        t.BossWay = boss;
                        t.Seen = false;
                    }
                    _targets.Add(t);
                }
                foreach (InteractEntity_Store s in UnityEngine.Object.FindObjectsOfType<InteractEntity_Store>())
                {
                    if (!s.isActiveAndEnabled) continue;
                    _targets.Add(new Target { Kind = Kind.Shop, Obj = s, Name = Loc.T("shop", StoreName(s)) });
                }
                foreach (InteractEntity_QuestNPC q in UnityEngine.Object.FindObjectsOfType<InteractEntity_QuestNPC>())
                {
                    if (!q.isActiveAndEnabled) continue;
                    string n = _npcName != null ? _npcName.GetValue(q) as string : null;
                    _targets.Add(new Target { Kind = Kind.Person, Obj = q, Name = Loc.T("person", NiceName(n, q.name)) });
                }
                // the sleeping security guard in Pattinson's house: take the keys
                HashSet<InteractEntity> special = new HashSet<InteractEntity>();
                foreach (Quest_MallEntrance_SecurityGuard g in UnityEngine.Object.FindObjectsOfType<Quest_MallEntrance_SecurityGuard>())
                {
                    InteractEntity gi = g.GetComponent<InteractEntity>();
                    if (gi == null || !gi.isActiveAndEnabled || !gi.CanInteract) continue;
                    special.Add(gi);
                    _targets.Add(new Target { Kind = Kind.Thing, Obj = gi, Name = Loc.T("guard_keys") });
                }
                foreach (InteractEntity_Environment en in UnityEngine.Object.FindObjectsOfType<InteractEntity_Environment>())
                {
                    if (!en.isActiveAndEnabled || !en.CanInteract || special.Contains(en)) continue;
                    _targets.Add(new Target { Kind = Kind.Thing, Obj = en, Name = EnvName(en) });
                }
                foreach (BusStop b in UnityEngine.Object.FindObjectsOfType<BusStop>())
                {
                    if (!b.isActiveAndEnabled || !b.CanInteract) continue;
                    _targets.Add(new Target { Kind = Kind.Thing, Obj = b, Name = Loc.T("busstop_target"), Hint = " " + Loc.T("hint_busstop") });
                }
                AddItemTargets();
                foreach (EnemyEnitity e in Combat.Enemies())
                    if (Combat.IsBegging(e)) _targets.Add(new Target { Kind = Kind.Beggar, Obj = e, Name = Loc.T("beggar_target", Combat.EnemyName(e)) });
                if (BossHelp.Boss != null && BossHelp.BossVulnerable(BossHelp.Boss))
                    _targets.Add(new Target { Kind = Kind.Boss, Obj = BossHelp.Boss, Name = Loc.T("boss_target", Combat.EnemyName(BossHelp.Boss)) });
                foreach (Climable cl in UnityEngine.Object.FindObjectsOfType<Climable>())
                {
                    if (!cl.isActiveAndEnabled) continue;
                    _targets.Add(new Target { Kind = Kind.Climb, Obj = cl, Name = Loc.T("climb") });
                }
                AddQuestAreas();
                AddSabuStatues();
            }
            catch (Exception e) { Log.Error("BuildTargets", e); }

            LearnGraph();
            MarkQuestRoute();
            AddRoomTargets();

            RCG.Player p = GameInfo.Player;
            Vector3 pp = p != null ? p.transform.position : Vector3.zero;
            // order: exits on the quest route, unvisited exits, other exits, then the rest; each by distance
            _targets.Sort(delegate (Target a, Target b)
            {
                int ra = Rank(a), rb = Rank(b);
                if (ra != rb) return ra.CompareTo(rb);
                return Vector3.Distance(pp, a.Pos).CompareTo(Vector3.Distance(pp, b.Pos));
            });
            _sel = 0;
            if (_selObj != null)
                for (int i = 0; i < _targets.Count; i++) if (_targets[i].Obj == _selObj && _targets[i].RoomGoal == _selRoom) { _sel = i; break; }
            if (_targets.Count > 0) { _selObj = _targets[_sel].Obj; _selRoom = _targets[_sel].RoomGoal; }
        }

        private static int Rank(Target t)
        {
            if (t.Area != null) return _areasEntered.Contains(t.Area.GetInstanceID()) ? 4 : -3;
            if (t.BossWay && t.RoomGoal == null) return -2;
            if (t.RoomGoal != null) return t.GoalHere ? -1 : 1;
            if (t.BusMain) return -1;
            if (t.Kind == Kind.Boss) return -5;
            if (t.Kind == Kind.Beggar) return -2;
            if (t.Kind == Kind.Item) return 0;
            if (t.Kind == Kind.Exit)
            {
                if (t.Locked) return 5;
                return t.QuestRoute ? 1 : (!t.Seen ? 2 : 3);
            }
            return 4;
        }

        // ---------------- quest areas and Sabu statues ----------------
        private static readonly HashSet<int> _areasEntered = new HashSet<int>();
        private static FieldInfo _usesTrigger = typeof(Quest_GivePlayerQuestItem).GetField("_usesTrigger", BindingFlags.Instance | BindingFlags.NonPublic);

        /// <summary>Areas that start something when you walk into them: a dialog (PortraitSceneTrigger) or a quest item.</summary>
        private static readonly System.Reflection.FieldInfo _crusherTrigger = typeof(Quest_Zombie_CarCrusher_Walls).GetField("_triggerCollider", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        // room|end of the trigger's name
        private static readonly string[] StoryTalks =
        {
            "world_3_sweatshop|_045", "world_3_shoppingfashion|_048", "world_4_skidrow|_064", "world_4_skidrow|_071",
            "world_5_beachstorefront|_77", "world_5_piersboats|_79", "world_5_fishmarket|_85", "world_6_floor8|PassiveDialogVolume", "world_6_floor50|_111",
        };

        private static void AddQuestAreas()
        {
            HashSet<Collider> seen = new HashSet<Collider>();
            List<MonoBehaviour> list = new List<MonoBehaviour>();
            foreach (PortraitSceneTrigger t in UnityEngine.Object.FindObjectsOfType<PortraitSceneTrigger>()) list.Add(t);
            foreach (Quest_GivePlayerQuestItem q in UnityEngine.Object.FindObjectsOfType<Quest_GivePlayerQuestItem>())
            {
                bool trig = false;
                try { trig = _usesTrigger != null && (bool)_usesTrigger.GetValue(q); } catch { }
                if (trig) list.Add(q);
            }
            // Zombie Crusher (Junk Yard): walking into the car crusher starts the fight for the crane keys
            foreach (Quest_Zombie_CarCrusher_Walls q in UnityEngine.Object.FindObjectsOfType<Quest_Zombie_CarCrusher_Walls>())
            {
                if (q == null || !q.isActiveAndEnabled) continue;
                Collider c = _crusherTrigger != null ? _crusherTrigger.GetValue(q) as Collider : null;
                if (c == null || !c.enabled || !seen.Add(c)) continue;
                _targets.Add(new Target { Kind = Kind.Thing, Obj = q, Trigger = c, Area = c, Name = Loc.T("crusher_area"), Hint = " " + Loc.T("hint_crusher") });
                LogOnce("Schrottpresse: " + GameInfo.Path(c.transform) + " " + c.bounds.min.ToString("F2") + " bis " + c.bounds.max.ToString("F2"));
            }
            // short talks between the girls that move the story on (e.g. on arrival in Ocean Heights)
            string room = World.Canon(GameInfo.SceneName);
            foreach (PassiveSceneTrigger t in UnityEngine.Object.FindObjectsOfType<PassiveSceneTrigger>())
            {
                string pn = t.transform.parent != null ? t.transform.parent.name : t.name;
                foreach (string st in StoryTalks)
                {
                    int bar = st.IndexOf('|');
                    if (room == st.Substring(0, bar) && pn.EndsWith(st.Substring(bar + 1), StringComparison.Ordinal)) { list.Add(t); break; }
                }
            }
            foreach (MonoBehaviour mb in list)
            {
                if (mb == null || !mb.isActiveAndEnabled) continue;
                Collider c = mb.GetComponent<Collider>();
                if (c == null || !c.enabled || !c.isTrigger || !seen.Add(c)) continue;
                bool entered = _areasEntered.Contains(c.GetInstanceID());
                _targets.Add(new Target
                {
                    Kind = Kind.Thing, Obj = mb, Trigger = c, Area = c,
                    Name = Loc.T(entered ? "quest_area_done" : "quest_area"),
                    Hint = " " + Loc.T("hint_area")
                });
            }
        }

        /// <summary>Sabu statues (side quest): destroy them by attacking.</summary>
        private static void AddSabuStatues()
        {
            foreach (DefenseCollider d in UnityEngine.Object.FindObjectsOfType<DefenseCollider>())
            {
                if (d == null || !d.isActiveAndEnabled || d.GetComponentInParent<CombatEntity>() != null) continue;
                Transform r = d.transform;
                while (r.parent != null && QuestBreakKind(r.name) == null) r = r.parent;
                string kind = QuestBreakKind(r.name);
                if (kind == null || !r.gameObject.activeInHierarchy) continue;
                WorldBreakable wb = r.GetComponentInChildren<WorldBreakable>();
                if (wb != null && !wb.CanGetHit()) continue;
                bool dup = false;
                foreach (Target t in _targets) if (t.Obj != null && t.Obj.transform == r) { dup = true; break; }
                if (dup) continue;
                Collider c = d.GetComponent<Collider>();
                _targets.Add(new Target { Kind = Kind.Thing, Obj = r, Hit = c, Name = Loc.T(kind), Hint = " " + Loc.T(kind == "car_target" ? "hint_car" : kind == "mayor_target" ? "hint_mayor" : "hint_sabu") });
            }
        }

        /// <summary>" It stands 3 meters high: ..." for breakables out of reach from the floor.</summary>
        private static string HeightNote(Collider c, Vector3 pp)
        {
            float up = c.bounds.min.y - pp.y;
            return up > 1.2f ? " " + Loc.T("break_high", GameInfo.Meters(up)) : "";
        }

        /// <summary>Breakable objects of side quests: Sabu statues (mayor statues quest) and Godai's fancy cars.</summary>
        public static string QuestBreakKind(string name)
        {
            if (name.IndexOf("Sabu", StringComparison.OrdinalIgnoreCase) >= 0) return "sabu_statue";
            if (name.IndexOf("FancyCar", StringComparison.OrdinalIgnoreCase) >= 0) return "car_target";
            if (name.IndexOf("MayorStatue", StringComparison.OrdinalIgnoreCase) >= 0) return "mayor_target";
            return null;
        }

        /// <summary>Spot beside a breakable on its depth line, on the player's side, about 0.5 m from its edge.</summary>
        private static Vector3 BreakSpot(Collider c, Vector3 pp)
        {
            Bounds b = c.bounds;
            bool left = pp.x < b.center.x;
            float x = left ? b.min.x - 0.5f : b.max.x + 0.5f;
            float z = Mathf.Clamp(pp.z, b.min.z + 0.1f, b.max.z - 0.1f);
            if (b.size.z < 0.2f) z = b.center.z;
            Vector3 spot = Walkable(new Vector3(x, pp.y, z));
            return spot;
        }

        /// <summary>True when the player stands beside the breakable on its line, close enough to hit it.</summary>
        private static bool AtBreakable(Collider c, Vector3 pp, out string side)
        {
            Bounds b = c.bounds;
            side = pp.x < b.center.x ? "right" : "left";
            float gap = pp.x < b.min.x ? b.min.x - pp.x : pp.x > b.max.x ? pp.x - b.max.x : 0f;
            bool onLine = pp.z >= b.min.z - 0.3f && pp.z <= b.max.z + 0.3f;
            return gap < 1.0f && onLine && pp.y < b.max.y - 0.2f;
        }

        /// <summary>Called every frame: notes walk-in areas the player has entered.</summary>
        private static void CheckAreas(Vector3 pp)
        {
            foreach (Target t in _targets)
            {
                if (t.Area == null || _areasEntered.Contains(t.Area.GetInstanceID())) continue;
                Bounds b = t.Area.bounds;
                if (!b.Contains(new Vector3(pp.x, Mathf.Clamp(pp.y + 1f, b.min.y, b.max.y), pp.z))) continue;
                Vector3 cp;
                try { cp = Physics.ClosestPoint(pp + Vector3.up, t.Area, t.Area.transform.position, t.Area.transform.rotation); } catch { cp = pp; }
                if ((cp - (pp + Vector3.up)).sqrMagnitude > 0.01f) continue;
                _areasEntered.Add(t.Area.GetInstanceID());
                t.Name = Loc.T("quest_area_done");
                Log.Write("Aufgabenbereich betreten: " + GameInfo.Path(t.Area.transform));
            }
        }

        // ---------------- locked doors ----------------
        private static FieldInfo _noInteract = typeof(InteractEntity).GetField("_noInteract", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly HashSet<string> _lockedDoors = new HashSet<string>();
        private static bool _lockedLoaded;

        private static string DoorKey(Door d) { return (GameInfo.SceneName + "/" + d.name).ToLower(); }

        private static string LockedFile { get { return Path.Combine(Mod.DataDir, "verschlossen.txt"); } }

        /// <summary>Doors the game keeps shut (no entry, no interaction, or the "locked out" tutorial appeared there).</summary>
        public static bool DoorLocked(Door d)
        {
            if (d == null) return false;
            // the game's own story conditions (the door itself reports "shut" during its first two seconds)
            bool known = World.Knows(GameInfo.SceneName) && World.Knows(d.DoorData.ToScene) && EventManager.instance != null;
            if (known && Time.realtimeSinceStartup - _sceneAt < 4f) return !World.Open(GameInfo.SceneName, d.DoorData.ToScene);
            try
            {
                if (!d.CanEnter) return true;
                if (_noInteract != null && (bool)_noInteract.GetValue(d)) return true;
            }
            catch { }
            if (known) return false; // nothing to remember: the conditions of all doors are known
            if (!_lockedLoaded)
            {
                _lockedLoaded = true;
                // 0.5.5: locks remembered before a boss fight were never forgotten (e.g. the tunnel after Abobo): start fresh once
                try
                {
                    string mark = Path.Combine(Mod.DataDir, "verschlossen_neu_0.5.5.txt");
                    if (!File.Exists(mark)) { if (File.Exists(LockedFile)) File.Delete(LockedFile); File.WriteAllText(mark, "ok"); Log.Write("Gemerkte verschlossene Tueren einmalig zurueckgesetzt"); }
                }
                catch { }
                try { if (File.Exists(LockedFile)) foreach (string l in File.ReadAllLines(LockedFile)) if (l.Trim().Length > 0) _lockedDoors.Add(l.Trim()); } catch { }
            }
            return _lockedDoors.Contains(DoorKey(d));
        }

        /// <summary>A tutorial while standing at a door that did not open = the door is locked for now ("Ausgeschlossen").</summary>
        private static string _lastDoorInRange;

        public static void OnTutorialShown(string keys, string text)
        {
            string k0 = (keys ?? "").ToUpper(), t0 = (text ?? "").ToLower();
            bool lockTutorial = k0.Contains("LOCK") || t0.Contains("verschlossen") || t0.Contains("locked") || t0.Contains("noch nicht rein");
            Log.Write("Tutorial-Schluessel: " + keys + (lockTutorial ? " (verschlossene Tuer)" : ""));
            if (!lockTutorial) return;
            try
            {
                foreach (Door d in UnityEngine.Object.FindObjectsOfType<Door>())
                {
                    if (!InRange(d)) continue;
                    string k = DoorKey(d);
                    if (_lockedDoors.Add(k))
                    {
                        Log.Write("Tuer als verschlossen gemerkt: " + k);
                        try { File.AppendAllText(LockedFile, k + "\r\n"); } catch { }
                    }
                }
            }
            catch (Exception e) { Log.Error("OnTutorialShown", e); }
        }

        /// <summary>Called when the player really went through a door: it is not locked (any more).</summary>
        /// <summary>A boss was defeated: the story usually opens doors now (e.g. the tunnel to Ocean Heights after
        /// Abobo), so locked doors remembered in this area are forgotten and checked again.</summary>
        public static void OnBossDefeated()
        {
            try
            {
                if (!_lockedLoaded)
                {
                    _lockedLoaded = true;
                    if (File.Exists(LockedFile)) foreach (string l in File.ReadAllLines(LockedFile)) if (l.Trim().Length > 0) _lockedDoors.Add(l.Trim());
                }
                string world = WorldOf(GameInfo.SceneName) + "_";
                int n = _lockedDoors.RemoveWhere(k => k.StartsWith(world));
                if (n == 0) return;
                File.WriteAllText(LockedFile, string.Join("\r\n", new List<string>(_lockedDoors).ToArray()) + "\r\n");
                Log.Write("Boss besiegt: " + n + " gemerkte verschlossene Tueren in " + world + "* vergessen");
            }
            catch (Exception e) { Log.Error("OnBossDefeated", e); }
        }

        private static void ForgetLocked(string scene, string doorName)
        {
            string k = (scene + "/" + doorName).ToLower();
            if (!_lockedDoors.Remove(k)) return;
            try
            {
                List<string> rest = new List<string>(_lockedDoors);
                File.WriteAllText(LockedFile, string.Join("\r\n", rest.ToArray()) + "\r\n");
            }
            catch { }
        }

        private static NavMeshQueryFilter Filter()
        {
            if (_agentType < 0)
            {
                _agentType = 0;
                try
                {
                    NavMeshSurface s = UnityEngine.Object.FindObjectOfType<NavMeshSurface>();
                    if (s != null) _agentType = s.agentTypeID;
                }
                catch { }
            }
            NavMeshQueryFilter f = new NavMeshQueryFilter();
            f.agentTypeID = _agentType;
            f.areaMask = NavMesh.AllAreas;
            return f;
        }

        /// <summary>Point of a climbing surface's bounds nearest to the player, at the player's height.</summary>
        public static Vector3 ClimbSpot(Climable c, Vector3 from)
        {
            Bounds b;
            try { b = c.Bounds(); } catch { return c.transform.position; }
            float x = b.size.x > 0.8f ? Mathf.Clamp(from.x, b.min.x + 0.4f, b.max.x - 0.4f) : b.center.x;
            float z = Mathf.Clamp(from.z, b.min.z, b.max.z);
            return new Vector3(x, from.y, z);
        }

        /// <summary>True if the player stands above the middle of the climbing surface (climbs down).</summary>
        private static bool ClimbFromTop(Climable c, Vector3 pos)
        {
            try { return pos.y > c.Bounds().center.y; } catch { return false; }
        }

        public static Vector3 Walkable(Vector3 p)
        {
            try
            {
                NavMeshHit hit;
                if (NavMesh.SamplePosition(p, out hit, 6f, Filter())) return new Vector3(hit.position.x, p.y, hit.position.z);
            }
            catch { }
            return p;
        }

        /// <summary>A begging enemy becomes the navigator target, so a short right stick press walks into it to grab it.</summary>
        public static void FocusBeggar(EnemyEnitity e)
        {
            if (e == null || AutoWalk) return;
            _selObj = e;
            _selRoom = null;
            BuildTargets();
        }

        // ---------------- items lying around ----------------
        private static readonly HashSet<int> _knownItems = new HashSet<int>();
        private static readonly List<InteractEntity> _pendingItems = new List<InteractEntity>();
        private static float _nextItemScan;

        private static void AddItemTargets()
        {
            if (!Settings.ItemNav) return;
            foreach (InteractEntity e in UnityEngine.Object.FindObjectsOfType<InteractEntity>())
            {
                if (!(e is InteractEntity_DropV2) && !(e is InteractEntity_Drop)) continue;
                if (!e.isActiveAndEnabled) continue;
                bool imp;
                string n = Pickups.Describe(e, out imp);
                if (n == null || !imp) continue;
                _targets.Add(new Target { Kind = Kind.Item, Obj = e, Name = Loc.T("item_target", n) });
            }
        }

        /// <summary>Announce important items that appeared (dropped by enemies, from boxes) and point the navigator to them.</summary>
        private static void ScanNewItems(RCG.Player p, float now)
        {
            if (!Settings.ItemNav || now < _nextItemScan) return;
            _nextItemScan = now + 0.7f;
            foreach (InteractEntity e in UnityEngine.Object.FindObjectsOfType<InteractEntity>())
            {
                if (!(e is InteractEntity_DropV2) && !(e is InteractEntity_Drop)) continue;
                if (!e.isActiveAndEnabled) continue;
                int id = e.GetInstanceID();
                if (_knownItems.Contains(id)) continue;
                _knownItems.Add(id);
                bool imp;
                string n = Pickups.Describe(e, out imp);
                if (n == null || !imp) continue;
                _pendingItems.Add(e);
            }
            if (_pendingItems.Count == 0 || Combat.InFight || AutoWalk) return;
            InteractEntity best = null;
            float bd = 9999f;
            foreach (InteractEntity e in _pendingItems)
            {
                if (e == null || !e.isActiveAndEnabled) continue;
                float d = Vector3.Distance(p.transform.position, e.transform.position);
                if (d < bd) { bd = d; best = e; }
            }
            int count = 0;
            foreach (InteractEntity e in _pendingItems) if (e != null && e.isActiveAndEnabled) count++;
            _pendingItems.Clear();
            if (best == null) return;
            bool imp2;
            string name = Pickups.Describe(best, out imp2);
            _selObj = best;
            _selRoom = null;
            BuildTargets();
            Speech.Tone(Snd.Item, 1046, 80, Combat.StrongPan(best.transform.position.x - p.transform.position.x), 0.6f, 0, 1568, 0);
            string s = Loc.T("item_appeared", name, GameInfo.Direction(p.transform.position, Walkable(best.transform.position)));
            if (count > 1) s = Loc.T("items_appeared", count) + " " + s;
            if (Settings.PadKeys) s += " " + Loc.T("item_guide_help");
            Speech.Say(s, false);
        }

        private static FieldInfo _storeData = typeof(InteractEntity_Store).GetField("_storeToDisplay", BindingFlags.Instance | BindingFlags.NonPublic);

        /// <summary>Shop name: the store data the shop really opens (the "_storeName" text on the stands is often a copy
        /// from another shop, e.g. every stand in the mall entrance says "Tony's Toiletries"), else the object name.</summary>
        private static string StoreName(InteractEntity_Store s)
        {
            string on = s.name;
            if (on.StartsWith("StoreInteract_", StringComparison.OrdinalIgnoreCase) && on.Length > 14) on = on.Substring(14).Trim();
            if (on.IndexOf(' ') > 0 || on.IndexOf('\'') > 0) return on; // a real shop name like "Merv's Burger"
            try
            {
                Data_Store ds = _storeData != null ? _storeData.GetValue(s) as Data_Store : null;
                if (ds != null && !string.IsNullOrEmpty(ds.StoreName))
                {
                    string t = GameInfo.Translate(ds.StoreName);
                    if (!string.IsNullOrEmpty(t) && t != "null") return t;
                    if (ds.StoreName.IndexOf('_') < 0 || ds.StoreName.IndexOf(' ') >= 0) return ds.StoreName;
                }
            }
            catch { }
            return GameInfo.Readable(on);
        }

        private static string NiceName(string key, string fallback)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string t = GameInfo.Translate(key);
                if (!string.IsNullOrEmpty(t) && t != "null") return t;
                return GameInfo.Readable(key);
            }
            return GameInfo.Readable(fallback);
        }

        private static string EnvName(InteractEntity_Environment en)
        {
            try
            {
                object v = _envType != null ? _envType.GetValue(en) : null;
                if (v != null) return Loc.T("env_" + v.ToString().ToLower());
            }
            catch { }
            return GameInfo.Readable(en.name);
        }

        public static Target Current
        {
            get
            {
                if (_targets.Count == 0) return null;
                if (_sel < 0 || _sel >= _targets.Count) _sel = 0;
                Target t = _targets[_sel];
                if (t.Obj == null) return null;
                return t;
            }
        }

        public static void Cycle(int dir)
        {
            BuildTargets();
            if (_targets.Count == 0) { Speech.Say(Loc.T("no_targets"), true); return; }
            _sel = (_sel + dir + _targets.Count) % _targets.Count;
            _selObj = _targets[_sel].Obj;
            _selRoom = _targets[_sel].RoomGoal;
            _arrivedSaid = false;
            SayTarget(true);
        }

        public static void SayTarget(bool withIndex)
        {
            Target t = Current;
            RCG.Player p = GameInfo.Player;
            if (t == null || p == null) { Speech.Say(Loc.T("no_targets"), true); return; }
            string s = t.Label() + ", " + GameInfo.Direction(p.transform.position, t.Pos);
            if (withIndex) s += ". " + Loc.T("pos", _sel + 1, _targets.Count);
            Speech.Say(s, true);
        }

        public static void ToggleBeacon()
        {
            _beacon = !_beacon;
            _beaconByWalk = false;
            if (_beacon)
            {
                if (_targets.Count == 0) BuildTargets();
                _arrivedSaid = false;
                Target t = Current;
                Speech.Say(Loc.T("nav_on") + (t != null ? ": " + t.Label() + ", " + GameInfo.Direction(GameInfo.Player != null ? GameInfo.Player.transform.position : t.Pos, t.Pos) : ". " + Loc.T("no_targets")), true);
            }
            else Speech.Say(Loc.T("nav_off"), true);
        }

        public static void DescribeRoom(bool full, bool interrupt = true)
        {
            BuildTargets();
            RCG.Player p = GameInfo.Player;
            List<string> parts = new List<string>();
            parts.Add(GameInfo.RoomName(GameInfo.SceneName));
            int exits = 0, unseen = 0;
            foreach (Target t in _targets) if (t.Kind == Kind.Exit) { exits++; if (!t.Seen) unseen++; }
            if (exits == 0) parts.Add(Loc.T("no_exits"));
            else if (!full)
            {
                parts.Add(unseen > 0 ? Loc.T("exits_n_new", exits, unseen) : Loc.T("exits_n", exits));
                foreach (Target t in _targets) if (t.QuestRoute) { parts.Add(Loc.T("quest_dir", t.Name, p != null ? GameInfo.Direction(p.transform.position, t.Pos) : "")); break; }
                if (StoryHere && StoryWhat != null) parts.Add(Loc.T(StoryWhat));
                else if (QuestHere) parts.Add(Loc.T("mark_here"));
            }
            if (full && p != null)
            {
                foreach (Target t in _targets)
                    parts.Add(t.Label() + ", " + GameInfo.Direction(p.transform.position, t.Pos));
            }
            if (Combat.ScreenLockRunning) parts.Add(Loc.T("st_locked"));
            Speech.Say(string.Join(". ", parts.ToArray()), interrupt);
        }

        public static void PreviewBeacon()
        {
            Beep(new Vector3(0, 0, 0), new Vector3(4, 0, 0), Kind.Exit, false);
            Beep(new Vector3(0, 0, 0), new Vector3(-4, 0, 2.5f), Kind.Exit, true, 350);
        }

        private static void Beep(Vector3 from, Vector3 to, Kind kind, bool quest, float delay = 0)
        {
            float dx = to.x - from.x, dz = to.z - from.z;
            float f = 330f;
            if (dz > 0.5f) f *= Mathf.Lerp(1.25f, 2f, Mathf.Clamp01((dz - 0.5f) / 4f));
            else if (dz < -0.5f) f *= Mathf.Lerp(0.8f, 0.5f, Mathf.Clamp01((-dz - 0.5f) / 4f));
            int wave = quest ? 2 : (kind == Kind.Exit ? 1 : 0);
            float vol = quest ? 0.45f : 0.7f;
            Speech.Tone(Snd.Beacon, f, 70, GameInfo.Pan(dx, 8f), vol, wave, f, delay);
        }

        // ---------------- update ----------------
        public static void Update()
        {
            TrackSpawn();
            float now = Time.realtimeSinceStartup;
            RCG.Player p = GameInfo.Player;
            bool quiet = GameInfo.Quiet;

            if (_announceAt > 0 && now >= _announceAt)
            {
                if (p != null && !quiet && !GameInfo.Fading)
                {
                    _announceAt = -1f;
                    BuildTargets();
                    if (Settings.RoomAnnounce) DescribeRoom(false, false);
                    Geometry.Protocol("Raumeintritt", true);
                }
                else if (now - _announceAt > 20f) _announceAt = -1f;
            }
            if (p == null || quiet) return;

            if (now >= _nextBuild) { _nextBuild = now + 3f; BuildTargets(); }

            Target t = Current;
            Vector3 pp = p.transform.position;
            try { CheckAreas(pp); } catch { }
            if (Guide) UpdateGuide(p, now);
            else if (_beacon && t != null)
            {
                float dist = Vector3.Distance(new Vector3(pp.x, 0, pp.z), new Vector3(t.Pos.x, 0, t.Pos.z));
                if (dist < 1.0f)
                {
                    if (!_arrivedSaid)
                    {
                        _arrivedSaid = true;
                        Speech.Tone(Snd.Beacon, 392, 250, 0, 0.7f, 0, 784, 0);
                        // say it only once per target, never in the middle of a fight
                        if (!AutoWalk && _arrivedObj != t.Obj && !Combat.InFight && !Combat.ScreenLockRunning && now - _lastArrivalAt > 3f)
                        {
                            _arrivedObj = t.Obj;
                            SayArrival(Loc.T("arrived", t.Label()) + ArrivalHint(t));
                        }
                    }
                }
                else
                {
                    if (dist > 2f) _arrivedSaid = false;
                    if (dist > 4f && _arrivedObj == t.Obj) _arrivedObj = null;
                    // the beacon pauses while an enemy is close (the enemy knock has priority), unless guiding to a beggar
                    bool enemyClose = Settings.AutoWalkStopForEnemies && Combat.NearestHostileDist < 4.5f && !IgnoresEnemies(t);
                    if (now >= _nextBeep && !enemyClose)
                    {
                        _nextBeep = now + Mathf.Lerp(0.2f, 1.2f, Mathf.Clamp01(dist / 30f));
                        Beep(pp, t.Pos, t.Kind, t.QuestRoute);
                    }
                }
            }
            UpdateHazards(p, now);
            ScanNewItems(p, now);
        }

        private static string ArrivalHint(Target t)
        {
            if (t.Hint != null) return t.Hint;
            if (t.Locked) return " " + Loc.T("door_locked_long");
            switch (t.Kind)
            {
                case Kind.Exit: return t.IsEdge ? " " + Loc.T("hint_walk", Loc.T("edir_" + t.Dir.ToString().ToLower())) : " " + Loc.T("hint_hold", GameInfo.ButtonName(2));
                case Kind.Climb: return " " + Loc.T("hint_climb");
                case Kind.Beggar: return " " + Loc.T("hint_beggar");
                case Kind.Boss: return " " + Loc.T("hint_boss");
                case Kind.Item:
                    {
                        InteractEntity ie = t.Obj as InteractEntity;
                        if (Pickups.IsFood(ie) && Pickups.HealthFull()) return " " + Loc.T("hint_food_full");
                        if (ie != null && ie.AutoInteract) return " " + Loc.T("hint_touch");
                        return " " + Loc.T("hint_press", GameInfo.ButtonName(2));
                    }
                default:
                    {
                        InteractEntity ie = t.Obj as InteractEntity;
                        bool hold = ie != null && ie._howLongToHold > 0f;
                        return " " + Loc.T(hold ? "hint_hold" : "hint_press", GameInfo.ButtonName(2));
                    }
            }
        }


        // ---------------- guided navigation (the player walks, tones and hints show the way) ----------------
        public static bool Guide;
        private static Target _guideTarget;
        private static readonly List<Vector3> _gPath = new List<Vector3>();
        private static readonly List<int> _gJumps = new List<int>();
        private static int _gIdx;
        private static float _gReplanAt, _gToneAt, _gSaidAt, _gJumpSaidAt, _gEdgeToneAt, _gBlockedSaidAt = -100f;
        private static Vector3 _gSaidWp = new Vector3(9999, 0, 9999);
        private static string _gLastHint;

        /// <summary>Right stick press / Alt+F8: guided navigation to the selected target on or off.</summary>
        public static void ToggleGuide()
        {
            if (Guide) { StopGuide(Loc.T("guide_off")); return; }
            if (AutoWalk) StopWalk(null);
            if (_targets.Count == 0 || (BossHelp.Boss != null && BossHelp.BossVulnerable(BossHelp.Boss))) BuildTargets();
            Target t = BossTarget() ?? Current;
            RCG.Player p = GameInfo.Player;
            if (t == null || p == null) { Speech.Say(Loc.T("no_targets"), true); return; }
            if (t.Obj != null && t.Obj == _cameDoor) { _cameDoor = null; _cameDone = true; }
            Guide = true;
            _guideTarget = t;
            _gPath.Clear(); _gJumps.Clear(); _gIdx = 0;
            _gReplanAt = 0; _gToneAt = 0; _gSaidAt = Time.realtimeSinceStartup; _gJumpSaidAt = -10f;
            _gSaidWp = new Vector3(9999, 0, 9999);
            _gLastHint = null;
            _arrivedSaid = false;
            Log.Write("Gefuehrt zu " + t.Label() + " ab " + p.transform.position.ToString("F2"));
            Speech.Say(Loc.T("guide_on", t.Label(), GameInfo.Direction(p.transform.position, t.Pos)), true);
        }

        public static void StopGuide(string say)
        {
            Guide = false;
            _guideTarget = null;
            _gPath.Clear();
            if (say != null) Speech.Say(say, true);
        }

        private static bool GuideArrived(Target t, Vector3 pos)
        {
            Component c = t.Obj;
            bool interact = (t.Kind == Kind.Exit && !t.IsEdge && t.Door != null) || t.Kind == Kind.Climb
                || ((t.Kind == Kind.Person || t.Kind == Kind.Shop || t.Kind == Kind.Thing) && t.Obj is InteractEntity && !(t.Obj is PickupObject));
            if (interact && c != null && InRange(c)) return true;
            if (t.Kind == Kind.Climb && GameInfo.Player != null && GameInfo.Player.Climb != null && GameInfo.Player.Climb.TouchingClimbSurface) return true;
            float dx = t.Pos.x - pos.x, dz = t.Pos.z - pos.z;
            return !interact && dx * dx + dz * dz < 0.8f * 0.8f;
        }

        private static void UpdateGuide(RCG.Player p, float now)
        {
            Target t = _guideTarget;
            if (t == null || t.Obj == null || !t.Obj.gameObject.activeInHierarchy)
            {
                bool picked = t != null && t.Kind == Kind.Item;
                StopGuide(picked ? null : Loc.T("guide_lost"));
                return;
            }
            if (t.Kind == Kind.Boss && !BossHelp.BossVulnerable(t.Obj as EnemyEnitity)) { StopGuide(Loc.T("boss_walk_over")); return; }
            Vector3 pos = p.transform.position;
            Vector3 goal = t.Pos;
            if (GuideArrived(t, pos))
            {
                StopGuide(null);
                Speech.Tone(Snd.Beacon, 392, 250, 0, 0.7f, 0, 784, 0);
                _arrivedSaid = true;
                _arrivedObj = t.Obj;
                string text = t.Kind == Kind.Exit && t.IsEdge ? Loc.T("guide_edge", t.Label(), EdgeWord(t.Dir)) : Loc.T("arrived", t.Label()) + ArrivalHint(t);
                SayArrival(text);
                Log.Write("Gefuehrt angekommen bei " + pos.ToString("F2"));
                return;
            }
            bool inAir = false;
            try { inAir = p.Fsm != null && (p.Fsm.IsCurrentState<PlayerJump>() || p.Fsm.IsCurrentState<PlayerFall>() || p.Climb.IsClimbing); } catch { }
            if ((now >= _gReplanAt || _gPath.Count == 0) && !inAir)
            {
                _gReplanAt = now + 1f;
                _gPath.Clear(); _gJumps.Clear(); _gIdx = 0;
                PathGrid.Ignore = t.Obj != null ? t.Obj.transform : null;
                List<Vector3> way = PathGrid.Find(p, pos, goal);
                if (way != null && way.Count > 0) { _gPath.AddRange(way); _gJumps.AddRange(PathGrid.LastJumps); }
                Vector3 last = _gPath.Count > 0 ? _gPath[_gPath.Count - 1] : pos;
                if (_gPath.Count > 0 && (Mathf.Abs(last.x - goal.x) < 0.6f && Mathf.Abs(last.z - goal.z) < 0.6f)) _gPath[_gPath.Count - 1] = new Vector3(goal.x, pos.y, goal.z);
                else
                {
                    if (_gPath.Count > 0 && now - _gBlockedSaidAt > 20f) { _gBlockedSaidAt = now; Speech.Say(Loc.T("guide_partial"), false); Log.Write("Gefuehrt: kein ganzer Weg, Teilweg bis " + last.ToString("F2")); }
                    _gPath.Add(new Vector3(goal.x, pos.y, goal.z));
                }
            }
            // the waypoint to head for: skip the ones already reached
            while (_gIdx < _gPath.Count - 1 && Mathf.Abs(_gPath[_gIdx].x - pos.x) < 0.35f && Mathf.Abs(_gPath[_gIdx].z - pos.z) < 0.25f) _gIdx++;
            Vector3 w = _gPath[Mathf.Min(_gIdx, _gPath.Count - 1)];
            float dx = w.x - pos.x, dz = w.z - pos.z;
            float gdx = goal.x - pos.x, gdz = goal.z - pos.z;
            float gdist = Mathf.Sqrt(gdx * gdx + gdz * gdz);
            bool enemyClose = Settings.AutoWalkStopForEnemies && Combat.NearestHostileDist < 4.5f && !IgnoresEnemies(t);

            // spoken hints: a new stretch of the way, and jumps
            bool landing = _gJumps.Contains(_gIdx);
            bool nextLanding = _gJumps.Contains(_gIdx + 1);
            if ((landing || nextLanding) && now - _gJumpSaidAt > 8f && !enemyClose)
            {
                Vector3 edge = landing ? pos : _gPath[_gIdx];
                float toEdge = Mathf.Abs(edge.x - pos.x) + Mathf.Abs(edge.z - pos.z);
                if (landing || toEdge < 2f)
                {
                    int li = landing ? _gIdx : _gIdx + 1;
                    Vector3 land = _gPath[Mathf.Min(li, _gPath.Count - 1)];
                    Vector3 take = li > 0 ? _gPath[li - 1] : pos;
                    _gJumpSaidAt = now;
                    _gSaidAt = now;
                    Speech.Say(Loc.T("guide_gap", Loc.T(land.x > take.x ? "dir_right" : "dir_left"), GameInfo.Meters(Mathf.Abs(land.x - take.x))), true);
                }
            }
            // at the edge before a jump: high double tone = jump now
            if (landing && !inAir && Mathf.Abs(dx) > 0.3f)
            {
                int hs = dx > 0 ? 1 : -1;
                if (EdgeDistance(pos, hs) < 0.5f && now - _gEdgeToneAt > 0.4f)
                {
                    _gEdgeToneAt = now;
                    Speech.Tone(Snd.Beacon, 1400, 50, GameInfo.Pan(hs, 1f) * 0.6f, 0.8f, 1, 1400, 0);
                    Speech.Tone(Snd.Beacon, 1870, 70, GameInfo.Pan(hs, 1f) * 0.6f, 0.8f, 1, 1870, 70);
                }
            }
            if (!inAir && (Mathf.Abs(dx) > 0.12f || Mathf.Abs(dz) > 0.1f))
            {
                Vector3 dir = new Vector3(dx, 0, dz).normalized;
                Vector3 near = pos + new Vector3(dir.x * 0.6f, 0, dir.z * 0.4f);
                float top = PathGrid.SurfaceY(near.x, near.z, pos.y);
                if (!float.IsNaN(top) && top > pos.y + 0.3f && now - _gJumpSaidAt > 4f && !enemyClose)
                {
                    _gJumpSaidAt = now;
                    _gSaidAt = now;
                    Speech.Say(Loc.T("guide_step"), true);
                }
            }
            if ((w - _gSaidWp).sqrMagnitude > 1f && now - _gSaidAt > 1.2f && !enemyClose)
            {
                string hint = GuideHint(dx, dz);
                if (hint != null && (hint != _gLastHint || now - _gSaidAt > 6f))
                {
                    _gSaidWp = w;
                    _gSaidAt = now;
                    _gLastHint = hint;
                    Speech.Say(hint, false);
                }
            }

            // the guide tone: from the side to walk to; pitch = your depth compared to the way
            // (lower = you are too far down, higher = too far up, steady = on the line)
            if (now < _gToneAt || enemyClose) return;
            _gToneAt = now + (gdist < 2.5f ? 0.25f : 0.45f);
            float f = 520f;
            float off = pos.z - w.z; // > 0: player above the way
            if (Mathf.Abs(dx) < 0.5f && Mathf.Abs(dz) >= 0.25f) off = -dz; // the way leads straight up or down
            if (off > 0.2f) f *= Mathf.Lerp(1.15f, 1.9f, Mathf.Clamp01((off - 0.2f) / 3f));
            else if (off < -0.2f) f *= Mathf.Lerp(0.87f, 0.5f, Mathf.Clamp01((-off - 0.2f) / 3f));
            float pan = Mathf.Abs(dx) < 0.3f ? 0f : GameInfo.Pan(dx, 3f);
            Speech.Tone(Snd.Beacon, f, 70, pan, 0.6f, 0, f, 0);
        }

        /// <summary>"rechts 3 Meter, 1 Meter nach oben" for the next stretch of the way.</summary>
        private static string GuideHint(float dx, float dz)
        {
            if (Mathf.Abs(dx) < 0.6f && Mathf.Abs(dz) < 0.6f) return _gIdx >= _gPath.Count - 1 ? Loc.T("guide_close") : null;
            return GameInfo.Direction(Vector3.zero, new Vector3(dx, 0, dz));
        }

        // ---------------- hazards ----------------
        private static void UpdateHazards(RCG.Player p, float now)
        {
            UpdateToys(p.transform.position, now); // the toy list is also needed by the path finder
            if (!Settings.Hazards) return;
            if (now >= _nextHazardScan)
            {
                _nextHazardScan = now + 2f;
                _pits.Clear();
                try
                {
                    foreach (Pit pit in UnityEngine.Object.FindObjectsOfType<Pit>())
                        foreach (Collider c in pit.GetComponentsInChildren<Collider>())
                            if (c.enabled) _pits.Add(c);
                }
                catch { }
            }
            Vector3 pp = p.transform.position;
            UpdateHazardZones(pp, now);
            foreach (Collider c in _pits)
            {
                if (c == null) continue;
                Vector3 cp = c.bounds.ClosestPoint(pp);
                float d = Vector2.Distance(new Vector2(cp.x, cp.z), new Vector2(pp.x, pp.z));
                if (d > 4f) _hazardSpoken.Remove(c.GetInstanceID());
                if (d > 1.6f) continue;
                int id = c.GetInstanceID();
                float last;
                if (_hazardWarned.TryGetValue(id, out last) && now - last < 6f) continue;
                _hazardWarned[id] = now;
                float pan = GameInfo.Pan(cp.x - pp.x, 3f);
                Speech.Tone(Snd.Hazard, 300, 260, pan, 0.8f, 0, 150, 0);
                // spoken once when coming to this pit, again only after having been away from it
                if (!_hazardSpoken.Contains(id) && !AutoWalk)
                {
                    _hazardSpoken.Add(id);
                    _hazardSpeechAt = now;
                    string where = Mathf.Abs(cp.x - pp.x) > Mathf.Abs(cp.z - pp.z) ? GameInfo.SideWord(cp.x - pp.x) : Loc.T(cp.z > pp.z ? "dir_up" : "dir_down");
                    Speech.Say(Loc.T("pit_warn", where), false);
                }
            }
        }

        // lasers (tower floor 13), electrified floor (floor 50), rides in the theme park: they hurt on touch
        private static readonly List<Hazard> _zones = new List<Hazard>();
        private static float _nextZoneScan, _zoneToneAt, _zoneSpokenAt = -30f;

        private static void UpdateHazardZones(Vector3 pp, float now)
        {
            if (now >= _nextZoneScan)
            {
                _nextZoneScan = now + 3f;
                _zones.Clear();
                try { _zones.AddRange(UnityEngine.Object.FindObjectsOfType<Hazard>()); } catch { }
            }
            if (_zones.Count == 0 || now < _zoneToneAt) return;
            Hazard near = null;
            float best = 1.8f;
            Vector3 at = pp;
            foreach (Hazard h in _zones)
            {
                if (h == null || !h.isActiveAndEnabled) continue;
                foreach (Collider c in h.GetComponentsInChildren<Collider>())
                {
                    if (!c.enabled) continue;
                    Vector3 cp = c.bounds.ClosestPoint(pp + Vector3.up * 0.5f);
                    float d = Vector2.Distance(new Vector2(cp.x, cp.z), new Vector2(pp.x, pp.z));
                    if (d < best) { best = d; near = h; at = cp; }
                }
            }
            if (near == null) return;
            _zoneToneAt = now + Mathf.Lerp(0.15f, 0.7f, Mathf.Clamp01(best / 1.8f));
            Speech.Tone(Snd.Hazard, at.z > pp.z + 0.2f ? 620 : at.z < pp.z - 0.2f ? 410 : 510, 45, GameInfo.Pan(at.x - pp.x, 2f), 0.7f, 2, 380, 0);
            if (now - _zoneSpokenAt > 25f)
            {
                _zoneSpokenAt = now;
                string n = near.name.ToLowerInvariant();
                Speech.Say(Loc.T(n.Contains("laser") ? "zone_laser" : n.Contains("electri") ? "zone_electric" : "zone_other"), false);
            }
        }

        // squeaky toys in Pattinson's house: stepping on one wakes the guard, who throws you out
        private static readonly List<Collider> _toys = new List<Collider>();
        private static float _nextToyScan, _toySpeechAt = -20f;
        private static string _toyScene;

        public static List<Collider> Toys { get { return _toys; } }

        private static bool KeysTaken(Quest_MallEntrance_SecurityGuard g)
        {
            try
            {
                RCG_Event ev = UiReader.Traverse(g, "_keysCollectedEvent") as RCG_Event;
                return ev != null && EventManager.instance != null && EventManager.instance.GetEventCalled(ev);
            }
            catch { return false; }
        }

        /// <summary>No squeaky floor and no abyss on the straight line (the last half meter at the goal is not checked
        /// for floor: door areas often reach into the wall).</summary>
        private static bool StraightIsSafe(Vector3 a, Vector3 b)
        {
            bool floor = PathGrid.HasFloor(a);
            float len = new Vector2(b.x - a.x, b.z - a.z).magnitude;
            for (int i = 1; i <= 10; i++)
            {
                Vector3 p = Vector3.Lerp(a, b, i / 10f);
                if (_toys.Count > 0 && PathGrid.ToyNear(p, 0.4f, 0.1f)) return false;
                if (floor && len * (1f - i / 10f) > 0.5f && !PathGrid.HasFloor(new Vector3(p.x, a.y, p.z))) return false;
            }
            return true;
        }

        private static void UpdateToys(Vector3 pp, float now)
        {
            if (now >= _nextToyScan || _toyScene != GameInfo.SceneName)
            {
                _nextToyScan = now + 2f;
                bool first = _toyScene != GameInfo.SceneName;
                _toyScene = GameInfo.SceneName;
                _toys.Clear();
                try
                {
                    foreach (Quest_MallEntrance_FloorOnTriggerEnter f in UnityEngine.Object.FindObjectsOfType<Quest_MallEntrance_FloorOnTriggerEnter>())
                        foreach (Collider c in f.GetComponentsInChildren<Collider>())
                            if (c.enabled && c.gameObject.activeInHierarchy) _toys.Add(c);
                }
                catch { }
                Quest_MallEntrance_SecurityGuard guard = UnityEngine.Object.FindObjectOfType<Quest_MallEntrance_SecurityGuard>();
                if (guard != null && KeysTaken(guard)) _toys.Clear(); // the guard cannot wake up any more
                if (first && _toys.Count > 0 && guard != null)
                {
                    Log.Write("Spielzeug im Raum: " + _toys.Count);
                    Speech.Say(Loc.T("toys_room", _toys.Count), false);
                }
            }
            if (!Settings.Hazards) return;
            foreach (Collider c in _toys)
            {
                if (c == null) continue;
                Bounds tb = c.bounds;
                Vector3 q = new Vector3(pp.x, Mathf.Clamp(0.02f, tb.min.y, tb.max.y), pp.z);
                Vector3 cp;
                try { cp = c.ClosestPoint(q); } catch { cp = tb.ClosestPoint(q); }
                float dx = cp.x - pp.x, dz = cp.z - pp.z;
                // the feet are about 70 cm wide: warn when a toy is within reach of the next steps
                if (Mathf.Abs(dx) > 1.0f || Mathf.Abs(dz) > 0.4f) continue;
                int id = c.GetInstanceID();
                float last;
                if (_hazardWarned.TryGetValue(id, out last) && now - last < 1.5f) continue;
                _hazardWarned[id] = now;
                float pan = Combat.StrongPan(dx);
                Speech.Tone(Snd.Hazard, 1400, 40, pan, 0.6f, 0, 2100, 0);
                Speech.Tone(Snd.Hazard, 1400, 40, pan, 0.6f, 0, 2100, 90);
                if (now - _toySpeechAt > 4f && !AutoWalk)
                {
                    _toySpeechAt = now;
                    string where = Mathf.Abs(dx) >= Mathf.Abs(dz) * 2f ? GameInfo.SideWord(dx) : Loc.T(dz > 0 ? "dir_up" : "dir_down");
                    Speech.Say(Loc.T("toy_warn", where), true);
                }
            }
        }

        // ---------------- interaction hints (from patch) ----------------
        private static readonly Dictionary<string, float> _weaponNameSaid = new Dictionary<string, float>();

        public static void OnInteractSymbol(InteractEntity e, int player, bool enabled)
        {
            try
            {
                if (player != 0 || e == null) return;
                int rid = e.GetInstanceID();
                Door door = e as Door;
                bool locked = door != null && (Combat.ScreenLockRunning || !door.CanEnter);
                if (!enabled)
                {
                    // leaving the area of a door or object: short falling tone
                    if (_inRange.Remove(rid) && !locked && Settings.Interact && !e.AutoInteract && !GameInfo.Quiet && !(e is PickupObject))
                        Speech.Tone(Snd.Interact, 880, 120, 0, 0.45f, 1, 440, 0);
                    return;
                }
                _inRange.Add(rid);
                _inRangeObj[rid] = e;
                if (door != null) _lastDoorInRange = door.name;
                // the door the player came through: the player spawns inside its area
                RCG.Player cp = GameInfo.Player;
                if (door != null && !_cameDone && _cameDoor == null && Time.realtimeSinceStartup - _sceneAt < 8f
                    && cp != null && (!_spawnKnown || Vector3.Distance(cp.transform.position, _spawnPos) < 2.5f))
                {
                    _cameDoor = door;
                    Log.Write("Ankunftstuer: " + door.name + " (X dort gesperrt, bis der Bereich verlassen wird)");
                    return;
                }
                if (door != null && door == _cameDoor) return;
                if (locked) return; // doors cannot be used during a fight: stay silent
                if (door != null && DoorLocked(door))
                {
                    float nowL = Time.realtimeSinceStartup, lastL;
                    if (_interactSaid.TryGetValue(rid, out lastL) && nowL - lastL < 20f) return;
                    _interactSaid[rid] = nowL;
                    if (Settings.Interact && !GameInfo.Quiet) Speech.Say(Describe(e) + ", " + Loc.T("locked"), false);
                    return;
                }
                if (AutoWalk && _walkTarget != null && _walkTarget.Obj == e && !_walkTarget.IsEdge) return; // arrival is announced by the guide
                if (!Settings.Interact) return;
                if (e.AutoInteract) return;
                if (GameInfo.Quiet) return;
                if (e is PickupObject && ((PickupObject)e).HasOwner()) return;
                int id = e.GetInstanceID();
                float now = Time.realtimeSinceStartup;
                float last;
                bool isWeapon = e is PickupObject;
                if (_interactSaid.TryGetValue(id, out last) && now - last < (isWeapon ? 20f : 15f)) return;
                _interactSaid[id] = now;
                string what = Describe(e);
                // several objects of the same kind (benches, crates): name each kind only now and then, rarely in a fight
                if (isWeapon)
                {
                    float lastName;
                    if (_weaponNameSaid.TryGetValue(what, out lastName) && now - lastName < (Combat.InFight ? 40f : 15f)) return;
                    _weaponNameSaid[what] = now;
                }
                bool hold = e is Door || e._howLongToHold > 0f;
                string act = hold ? Loc.T("hint_hold", GameInfo.ButtonName(2)) : Loc.T("hint_press", GameInfo.ButtonName(2));
                Speech.Tone(Snd.Interact, 660, 60, 0, 0.5f, 1, 990, 0);
                if (isWeapon) Speech.Say(Loc.T("weapon_short", what, GameInfo.ButtonName(2)), false);
                else Speech.Say(what + ". " + act, !Combat.InFight);
            }
            catch (Exception ex) { Log.Error("OnInteractSymbol", ex); }
        }

        private static string Describe(InteractEntity e)
        {
            Door d = e as Door;
            if (d != null) return Loc.T("door_to", GameInfo.RoomName(d.DoorData.ToScene), Loc.T("edir_" + d.DoorData.DoorEnterDirection.ToString().ToLower()));
            if (e is InteractEntity_Store) return Loc.T("shop", StoreName((InteractEntity_Store)e));
            if (e is InteractEntity_QuestNPC) return Loc.T("person", NiceName(_npcName.GetValue(e) as string, e.name));
            if (e is InteractEntity_Environment) return EnvName((InteractEntity_Environment)e);
            Weapon w = e as Weapon;
            if (w != null)
            {
                try { Data_WeaponItem wd = w.GetWeaponData(); if (wd != null) return Loc.T("weapon", NiceName(wd.ItemName, w.name)); } catch { }
                return Loc.T("weapon", GameInfo.Readable(w.name));
            }
            if (e is PickupObject) return Loc.T("object", GameInfo.Readable(e.name));
            return GameInfo.Readable(e.name);
        }

        /// <summary>Targets that are walked to although enemies are close (begging enemy, stunned boss).</summary>
        private static bool IgnoresEnemies(Target t) { return t.Kind == Kind.Beggar || t.Kind == Kind.Boss; }

        /// <summary>A stunned boss always comes first: pressing the stick then leads straight to it.</summary>
        private static Target BossTarget()
        {
            foreach (Target x in _targets) if (x.Kind == Kind.Boss) return x;
            return null;
        }

        // ---------------- guided walking ----------------
        public static void ToggleWalk()
        {
            if (AutoWalk) { StopWalk(Loc.T("walk_off")); return; }
            if (GameInfo.Quiet) return;
            BuildTargets();
            Target t = BossTarget() ?? Current;
            RCG.Player p = GameInfo.Player;
            if (t == null || p == null) { Speech.Say(Loc.T("no_targets"), true); return; }
            if (Settings.AutoWalkStopForEnemies && Combat.NearestHostileDist < 4.5f && !IgnoresEnemies(t)) { Speech.Say(Loc.T("walk_enemy_no"), true); return; }
            if (t.Obj != null && t.Obj == _cameDoor) { _cameDoor = null; _cameDone = true; } // the player wants to go back
            if (Guide) { Guide = false; _guideTarget = null; }
            _walkTarget = t;
            AutoWalk = true;
            _walkStart = Time.realtimeSinceStartup;
            _path.Clear();
            _pathIdx = 0;
            _replanAt = 0;
            _stuckSince = Time.realtimeSinceStartup;
            _stuckPos = p.transform.position;
            _walkGroundY = p.transform.position.y;
            _climbPhase = false;
            _gapPhase = 0;
            _stuckMode = 0;
            _pushUntil = 0;
            if (!_beacon) { _beacon = true; _beaconByWalk = true; }
            Speech.Say(Loc.T("walk_on", t.Label(), GameInfo.Direction(p.transform.position, t.Pos)), true);
        }

        public static void StopWalk(string say)
        {
            AutoWalk = false;
            _walkTarget = null;
            _path.Clear();
            // a beacon that only came on for guiding goes off with it
            if (_beaconByWalk) { _beacon = false; _beaconByWalk = false; }
            if (say != null) Speech.Say(say, true);
        }

        private static int _agentType = -1;
        private static float _lastArrivalAt = -10f;
        private static float _traceAt;
        private static int _failProtocols;

        private static string _mapScene;

        private static void Plan(RCG.Player p, Vector3 from, Vector3 to)
        {
            _path.Clear();
            _pathIdx = 0;
            PathGrid.Ignore = _walkTarget != null && _walkTarget.Obj != null ? _walkTarget.Obj.transform : null;
            bool map = _toys.Count > 0 && _mapScene != GameInfo.SceneName;
            if (map) { _mapScene = GameInfo.SceneName; PathGrid.RequestMap(); }
            List<Vector3> grid = PathGrid.Find(p, from, to);
            if (map && PathGrid.LastMap != null) Log.Write(PathGrid.LastMap);
            _pathJumps.Clear();
            if (grid != null && grid.Count > 0)
            {
                _path.AddRange(grid);
                _pathJumps.AddRange(PathGrid.LastJumps);
                // reachable end close to the goal: finish on the exact goal
                Vector3 last = _path[_path.Count - 1];
                if (Mathf.Abs(last.x - to.x) < 0.3f && Mathf.Abs(last.z - to.z) < 0.3f) _path[_path.Count - 1] = new Vector3(to.x, last.y, to.z);
                return;
            }
            _path.Add(to);
        }

        private static void Arrive(Target t, string text)
        {
            StopWalk(null);
            Speech.Tone(Snd.Beacon, 392, 250, 0, 0.7f, 0, 784, 0);
            _arrivedSaid = true;
            _arrivedObj = t.Obj;
            if (text != null) SayArrival(text);
            _lastArrivalAt = Time.realtimeSinceStartup;
        }

        private static string _lastArrivalText;

        /// <summary>One arrival announcement, never the same one twice within 3 seconds.</summary>
        private static void SayArrival(string text)
        {
            float now = Time.realtimeSinceStartup;
            if (text == _lastArrivalText && now - _lastArrivalAt < 3f) { Log.Write("Ankunft doppelt unterdrueckt, Aufruf: " + new System.Diagnostics.StackTrace(1, false).ToString().Replace("\r", "").Replace("\n", " | ")); return; }
            _lastArrivalText = text;
            _lastArrivalAt = now;
            Speech.Say(text, true);
        }

        public static bool WalkRun;
        public static bool WalkJump;
        private static int _gapPhase;          // jump across an abyss: 1 step back for a run-up, 2 run to the edge, 3 in the air
        private static float _gapBackX, _gapPhaseAt, _edgeLogAt;

        /// <summary>Distance to the edge of the floor in walking direction (sideways), up to 3 m.</summary>
        public static float EdgeDistance(Vector3 pos, int h)
        {
            for (float d = 0.1f; d <= 3f; d += 0.1f)
                if (!PathGrid.HasFloor(pos + new Vector3(h * d, 0, 0))) return d;
            return 3f;
        }
        private static float _lastJumpAt = -10f;
        private static InteractEntity _autoEnterDoor;
        private static float _autoEnterUntil;

        /// <summary>After guiding to an open door: hold the interact button until the game takes the player through.</summary>
        public static bool AutoEnter(int rawH, int rawV)
        {
            if (_autoEnterDoor == null) return false;
            float now = Time.realtimeSinceStartup;
            if (now > _autoEnterUntil || rawH != 0 || rawV != 0 || !_autoEnterDoor.gameObject.activeInHierarchy || !InRange(_autoEnterDoor))
            {
                _autoEnterDoor = null;
                return false;
            }
            return true;
        }

        public static bool WalkInput(RCG.Player p, int rawH, int rawV, out int h, out int v)
        {
            h = 0; v = 0;
            WalkRun = false;
            WalkJump = false;
            if (!AutoWalk) return false;
            float now = Time.realtimeSinceStartup;
            Target t = _walkTarget;
            if (t == null || t.Obj == null || !t.Obj.gameObject.activeInHierarchy)
            {
                // an item that vanished was picked up (announced by the pickup hook)
                bool picked = t != null && t.Kind == Kind.Item;
                StopWalk(picked ? null : Loc.T("walk_lost"));
                return false;
            }
            if ((rawH != 0 || rawV != 0) && now - _walkStart > 0.6f) { StopWalk(Loc.T("walk_manual")); return false; }
            if (t.Kind == Kind.Climb && ClimbInput(p, t, now, out h, out v)) return true;
            if (!AutoWalk) return false;
            // fell down (abyss, pit): stop instead of walking on from the respawn point
            Vector3 here = p.transform.position;
            bool grounded = false;
            try { grounded = p.IsGrounded; } catch { }
            if (grounded) _walkGroundY = here.y;
            else if (here.y < _walkGroundY - 1.5f && !PathGrid.HasFloor(here))
            {
                Log.Write("Hinfuehren: Absturz bei " + here.ToString("F2") + " (Boden vorher " + _walkGroundY.ToString("F2") + ")");
                StopWalk(Loc.T("walk_fell"));
                return false;
            }
            if (t.Hit != null)
            {
                string side;
                if (!t.Hit.enabled || !t.Hit.gameObject.activeInHierarchy) { StopWalk(Loc.T("break_gone")); return false; }
                if (AtBreakable(t.Hit, p.transform.position, out side))
                {
                    Arrive(t, Loc.T("break_arrived", t.Name.Split(',')[0], Loc.T("side_" + side)) + HeightNote(t.Hit, p.transform.position));
                    return false;
                }
            }
            bool beggar = t.Kind == Kind.Beggar;
            if (beggar)
            {
                EnemyEnitity be = t.Obj as EnemyEnitity;
                if (p.Puppet != null && p.Puppet.IsMaster) { Arrive(t, null); return false; } // grabbed: the grab message follows
                if (be == null || !Combat.IsBegging(be)) { StopWalk(Loc.T("beg_over")); return false; }
            }
            else if (t.Kind == Kind.Boss)
            {
                EnemyEnitity bo = t.Obj as EnemyEnitity;
                if (bo == null || !BossHelp.BossVulnerable(bo)) { StopWalk(Loc.T("boss_walk_over")); return false; }
                Vector3 bp = bo.transform.position, mp = p.transform.position;
                if (Mathf.Abs(bp.x - mp.x) < 0.9f && Mathf.Abs(bp.z - mp.z) < 0.25f)
                {
                    Arrive(t, Loc.T("boss_arrived", Combat.EnemyName(bo)));
                    return false;
                }
                beggar = true; // walk straight in, replan often
            }
            else if (Settings.AutoWalkStopForEnemies && Combat.NearestHostileDist < 4.5f) { StopWalk(Loc.T("walk_enemy")); return false; }
            Vector3 pos = p.transform.position;
            Vector3 goal = t.Pos;

            // edge exits: keep walking through the exit
            if (now < _pushUntil)
            {
                DirOf(t.Dir, out h, out v);
                return true;
            }
            float gdx = goal.x - pos.x, gdz = goal.z - pos.z;
            // doors: stop in the middle of the door's area, as soon as the game lets us use the door
            bool realDoor = t.Kind == Kind.Exit && !t.IsEdge && t.Door != null;
            if (realDoor && InRange(t.Door))
            {
                bool locked = Combat.ScreenLockRunning || !_walkTarget_DoorCanEnter(t) || t.Locked;
                _interactSaid[t.Door.GetInstanceID()] = now;
                if (!locked && Settings.AutoDoor)
                {
                    InteractEntity door = t.Door;
                    Arrive(t, Loc.T("door_auto", t.Name));
                    _autoEnterDoor = door;
                    _autoEnterUntil = now + 1.8f;
                    Log.Write("Tuer automatisch: " + door.name);
                    return false;
                }
                Arrive(t, Loc.T("arrived", t.Label()) + (t.Locked ? ArrivalHint(t) : locked ? " " + Loc.T("door_locked") : ArrivalHint(t) + " " + Loc.T("door_stay")));
                return false;
            }
            // items: arrived when the game offers the pickup, or when standing right on it
            if (t.Kind == Kind.Item)
            {
                InteractEntity ie = t.Obj as InteractEntity;
                if ((ie != null && InRange(ie) && !ie.AutoInteract) || (Mathf.Abs(gdx) < 0.25f && Mathf.Abs(gdz) < 0.15f))
                {
                    Arrive(t, Loc.T("arrived", t.Label()) + ArrivalHint(t));
                    return false;
                }
            }
            else if ((t.Kind == Kind.Person || t.Kind == Kind.Shop || t.Kind == Kind.Thing) && t.Obj is InteractEntity && !(t.Obj is PickupObject))
            {
                // people, shops, objects: arrived when the game offers the interaction (otherwise X does nothing)
                InteractEntity ie = (InteractEntity)t.Obj;
                bool close = Mathf.Abs(gdx) < 0.5f && Mathf.Abs(gdz) < 0.45f;
                if (InRange(ie) || (close && now - _stuckSince > 1.5f))
                {
                    if (!InRange(ie)) Log.Write("Angekommen ohne Interaktionsangebot: " + ie.name);
                    _interactSaid[ie.GetInstanceID()] = now;
                    Arrive(t, Loc.T("arrived", t.Label()) + ArrivalHint(t));
                    return false;
                }
            }
            else if (!beggar && !realDoor && Mathf.Abs(gdx) < 0.5f && Mathf.Abs(gdz) < 0.45f)
            {
                if (t.Kind == Kind.Exit && t.IsEdge)
                {
                    _pushUntil = now + 2.5f;
                    DirOf(t.Dir, out h, out v);
                    return true;
                }
                Arrive(t, Loc.T("arrived", t.Label()) + ArrivalHint(t));
                return false;
            }
            bool inAir = false;
            try { inAir = p.Fsm != null && (p.Fsm.IsCurrentState<PlayerJump>() || p.Fsm.IsCurrentState<PlayerFall>()); } catch { }
            if ((now >= _replanAt || _path.Count == 0) && !inAir && _gapPhase == 0)
            {
                _replanAt = now + (beggar ? 0.5f : 1.5f);
                Plan(p, pos, goal);
            }
            if (_path.Count == 0) return true; // in the air without a plan: wait for the landing
            if (now >= _traceAt)
            {
                _traceAt = now + 0.5f;
                Log.Write("Hinfuehren: Spieler " + pos.ToString("F2") + " Ziel " + goal.ToString("F2") + " Wegpunkte " + _path.Count + " (" + (_pathIdx + 1) + ")");
            }
            Vector3 w = _path[Mathf.Min(_pathIdx, _path.Count - 1)];
            float dx = w.x - pos.x, dz = w.z - pos.z;
            while (Mathf.Abs(dx) < 0.18f && Mathf.Abs(dz) < 0.13f && _pathIdx < _path.Count - 1)
            {
                _pathIdx++;
                w = _path[_pathIdx];
                dx = w.x - pos.x; dz = w.z - pos.z;
            }
            if (beggar && _pathIdx >= _path.Count - 1) { dx = gdx; dz = gdz; } // walk right into the begging enemy to grab it
            // doors: the path grid keeps a safety margin to walls; for the last bit walk straight into the door area
            bool interactTarget = (t.Kind == Kind.Exit && !t.IsEdge && t.Door != null) || t.Kind == Kind.Climb
                || ((t.Kind == Kind.Person || t.Kind == Kind.Shop || t.Kind == Kind.Thing) && t.Obj is InteractEntity && !(t.Obj is PickupObject));
            bool doorFinal = interactTarget && _pathIdx >= _path.Count - 1 && Mathf.Abs(gdx) < 1.5f && Mathf.Abs(gdz) < 2f;
            if (doorFinal && !StraightIsSafe(pos, goal)) doorFinal = false; // never cut across squeaky floor or an abyss
            if (doorFinal) { dx = gdx; dz = gdz; }
            h = Mathf.Abs(dx) > 0.12f ? (dx > 0 ? 1 : -1) : 0;
            v = Mathf.Abs(dz) > 0.08f ? (dz > 0 ? 1 : -1) : 0;
            // run on long horizontal stretches (the game only runs sideways)
            float gdist = Mathf.Sqrt(gdx * gdx + gdz * gdz);
            WalkRun = Settings.WalkRun && h != 0 && Mathf.Abs(dx) > 1.6f && gdist > 3f && (!beggar || t.Kind == Kind.Boss) && t.Kind != Kind.Item;
            // squeaky floor in the way: jump over it (the path finder only crosses it where it has to, at its narrowest)
            // furniture or a step in the way that the path goes over: jump onto it
            WalkJump = false;
            // jump across an abyss: run toward the landing, jump at the edge, keep the direction in the air
            bool toLanding = _pathJumps.Contains(_pathIdx);
            bool beforeLanding = _pathJumps.Contains(_pathIdx + 1) && _pathIdx + 1 < _path.Count;
            if ((toLanding || beforeLanding) && h != 0) WalkRun = true;
            if (!toLanding && !inAir) _gapPhase = 0;
            if (toLanding && !inAir && h != 0)
            {
                // a run-up is needed: first step back from the edge, then run and jump right at the edge
                float edge = EdgeDistance(pos, h);
                if (_gapPhase == 0)
                {
                    _gapPhase = edge < 1.4f ? 1 : 2;
                    _gapBackX = pos.x - h * (1.9f - edge);
                    _gapPhaseAt = now;
                    Log.Write("Abgrund: Kante in " + edge.ToString("F2") + " m, " + (_gapPhase == 1 ? "erst Anlauf holen" : "direkt Anlauf"));
                }
                if (_gapPhase == 1)
                {
                    if (Mathf.Abs(pos.x - _gapBackX) < 0.2f || now - _gapPhaseAt > 1.5f || !PathGrid.HasFloor(pos - new Vector3(h * 0.45f, 0, 0)))
                    { _gapPhase = 2; _gapPhaseAt = now; }
                    else { h = -h; v = 0; WalkRun = false; }
                }
                if (_gapPhase == 2)
                {
                    WalkRun = true;
                    if (edge < 0.35f && now - _lastJumpAt > 0.9f)
                    {
                        WalkJump = true;
                        _lastJumpAt = now;
                        _gapPhase = 3;
                        Log.Write("Sprung ueber Abgrund bei " + pos.ToString("F2") + " zu " + w.ToString("F2"));
                    }
                }
            }
            if (_gapPhase == 3 && !inAir && now - _lastJumpAt > 0.6f) _gapPhase = 0;
            if (h != 0 || v != 0)
            {
                bool airborne = inAir;
                Vector3 near = pos + new Vector3(h * 0.5f, 0, v * 0.3f);
                if (!airborne && now - _lastJumpAt > 0.9f)
                {
                    float top = PathGrid.SurfaceY(near.x, near.z, pos.y);
                    if (!float.IsNaN(top) && top > pos.y + 0.3f)
                    {
                        WalkJump = true;
                        _lastJumpAt = now;
                        Log.Write("Sprung auf Moebel/Stufe bei " + pos.ToString("F2") + " Hoehe " + (top - pos.y).ToString("F2"));
                    }
                }
                if (!WalkJump && _toys.Count > 0 && pos.y < 0.4f)
                {
                    bool onToy = PathGrid.ToyNear(pos, 0.3f, 0.06f);
                    Vector3 far = pos + new Vector3(h * 1.6f, 0, v * 0.6f);
                    bool toyNear = PathGrid.ToyNear(near, 0.3f, 0.06f);
                    if (!airborne && h != 0 && PathGrid.ToyNear(far, 0.3f, 0.06f)) WalkRun = Settings.WalkRun; // take a run-up
                    if (!airborne && !onToy && toyNear && now - _lastJumpAt > 0.9f)
                    {
                        WalkJump = true;
                        _lastJumpAt = now;
                        Log.Write("Sprung ueber Quietschboden bei " + pos.ToString("F2") + " Richtung " + h + "/" + v + (WalkRun ? " rennend" : ""));
                    }
                }
            }

            // never walk over an edge into an abyss unless jumping across it on purpose
            if (!WalkJump && !inAir && _gapPhase == 0 && (h != 0 || v != 0) && PathGrid.HasFloor(pos))
            {
                if (h != 0 && !PathGrid.HasFloor(pos + new Vector3(h * 0.45f, 0, 0))) h = 0;
                if (v != 0 && !PathGrid.HasFloor(pos + new Vector3(0, 0, v * 0.3f))) v = 0;
                if (h == 0 && v == 0 && now - _edgeLogAt > 2f) { _edgeLogAt = now; Log.Write("Hinfuehren: Kante zum Abgrund bei " + pos.ToString("F2") + ", halte an"); }
            }

            // stuck handling
            if (Vector3.Distance(pos, _stuckPos) > 0.25f) { _stuckPos = pos; _stuckSince = now; }
            else
            {
                float st = now - _stuckSince;
                float gd = Mathf.Sqrt(gdx * gdx + gdz * gdz);
                if (st > 1.5f && gd < 2.5f && !beggar)
                {
                    if (t.Kind == Kind.Exit && t.IsEdge) { _pushUntil = now + 2.5f; DirOf(t.Dir, out h, out v); return true; }
                    Arrive(t, Loc.T("arrived_near", t.Label(), GameInfo.Direction(pos, t.RawPos)) + ArrivalHint(t));
                    return false;
                }
                if (st > 4f)
                {
                    Log.Write("Hinfuehren blockiert bei " + pos.ToString("F2") + ", Ziel " + goal.ToString("F2") + ", roh " + t.RawPos.ToString("F2"));
                    PathGrid.RequestMap();
                    PathGrid.Find(p, pos, goal);
                    if (PathGrid.LastMap != null) Log.Write(PathGrid.LastMap);
                    if (_failProtocols++ < 3) Geometry.Protocol("Hinfuehren blockiert", false);
                    // a locked door or a fight area: the way is closed for now, not a problem of the path
                    bool closedNow = t.Locked || Combat.ScreenLockRunning || Combat.NearestHostileDist < 12f;
                    StopWalk(closedNow ? Loc.T("walk_blocked_closed", GameInfo.Direction(pos, goal)) : Loc.T("walk_blocked", GameInfo.Direction(pos, goal)));
                    return false;
                }
                if (st > 1.0f && now >= _replanAt - 1.0f) _replanAt = now; // replan now and then while stuck
            }
            return true;
        }

        private static float _walkGroundY;
        private static bool _climbPhase;
        private static bool _climbMoved;
        private static float _climbStart;

        /// <summary>At a climbing spot: hold up (or down from the top) until the climb is over. False = not climbing (yet).</summary>
        private static bool ClimbInput(RCG.Player p, Target t, float now, out int h, out int v)
        {
            h = 0; v = 0;
            Climable cl = t.Obj as Climable;
            Climb c = p.Climb;
            if (cl == null || c == null) return false;
            bool down = _climbPhase ? _climbDown : ClimbFromTop(cl, p.transform.position);
            bool climbing = false, topUp = false, topDown = false, grounded = false;
            try
            {
                climbing = c.IsClimbing;
                topUp = p.Fsm != null && p.Fsm.IsCurrentState<PlayerClimbTopUp>();
                topDown = p.Fsm != null && p.Fsm.IsCurrentState<PlayerClimbTopDown>();
                grounded = p.IsGrounded;
            }
            catch { }
            bool start = down ? c.ProbeDownTouching : c.TouchingClimbSurface;
            if (!_climbPhase)
            {
                if (!start && !climbing) return false;
                _climbPhase = true;
                _climbDown = down;
                _climbMoved = false;
                _climbStart = now;
                _climbFromY = p.transform.position.y;
                Log.Write("Klettern " + (down ? "runter" : "hoch") + " ab " + p.transform.position.ToString("F2"));
                Speech.Say(Loc.T(down ? "climb_go_down" : "climb_go_up"), true);
            }
            if (climbing || topUp || topDown) _climbMoved = true;
            float dy = p.transform.position.y - _climbFromY;
            if (_climbMoved && !climbing && !topUp && !topDown && grounded && Mathf.Abs(dy) > 0.8f)
            {
                _climbPhase = false;
                Log.Write("Klettern fertig bei " + p.transform.position.ToString("F2"));
                Arrive(t, Loc.T(_climbDown ? "climb_done_down" : "climb_done_up"));
                return false;
            }
            if (now - _climbStart > (_climbMoved ? 15f : 3f))
            {
                _climbPhase = false;
                Log.Write("Klettern klappt nicht bei " + p.transform.position.ToString("F2") + ", bewegt " + _climbMoved);
                StopWalk(Loc.T("climb_fail"));
                return false;
            }
            v = _climbDown ? -1 : 1;
            return true;
        }

        private static bool _climbDown;
        private static float _climbFromY;

        private static bool _walkTarget_DoorCanEnter(Target t)
        {
            try { return t.Door == null || t.Door.CanEnter; } catch { return true; }
        }

        private static string EdgeWord(DoorEnterDirection d)
        {
            switch (d)
            {
                case DoorEnterDirection.Left: return Loc.T("dir_left");
                case DoorEnterDirection.Up: return Loc.T("dir_up");
                case DoorEnterDirection.Down: return Loc.T("dir_down");
                default: return Loc.T("dir_right");
            }
        }

        private static void DirOf(DoorEnterDirection d, out int h, out int v)
        {
            h = 0; v = 0;
            switch (d)
            {
                case DoorEnterDirection.Left: h = -1; break;
                case DoorEnterDirection.Right: h = 1; break;
                case DoorEnterDirection.Up: v = 1; break;
                case DoorEnterDirection.Down: v = -1; break;
            }
        }

        // ---------------- dead end ----------------
        private static int _obstSaid;
        private static float _obstSaidAt = -100f;
        /// <summary>Called after PlayerInput.Update with the player's own stick input.</summary>
        public static void CheckDeadEnd(RCG.Player p, int h, int v)
        {
            if (!Settings.DeadEnd || AutoWalk || GameInfo.Quiet) { _deTimer = 0; return; }
            float now = Time.realtimeSinceStartup;
            Vector3 pos = p.transform.position;
            if ((h == 0 && v == 0) || h != _deDirH || v != _deDirV)
            {
                _deDirH = h; _deDirV = v; _deTimer = now; _dePos = pos;
                return;
            }
            bool climbing = false;
            try { climbing = p.Climb != null && (p.Climb.IsClimbing || p.Climb.TouchingClimbSurface); } catch { }
            if (p.IsGettingHit || p.InKnockdown || p.IsLying || p.IsBlocking || p.IsDodging || climbing || Mathf.Abs(pos.y - _dePos.y) > 0.15f)
            { _deTimer = now; _dePos = pos; return; }
            float span = now - _deTimer;
            if (span < 0.7f) return;
            bool blockedH = h != 0 && Mathf.Abs(pos.x - _dePos.x) < 0.1f;
            bool blockedV = v != 0 && Mathf.Abs(pos.z - _dePos.z) < 0.06f;
            _deTimer = now; _dePos = pos;
            if (!blockedH && !blockedV) return;
            // what is in the way: wall, obstacle or an enemy
            Collider what;
            int kind = PathGrid.Blocker(pos, blockedH ? h : 0, blockedH ? 0 : v, out what);
            if (kind == 3) return; // an enemy or another character: the radar tells about it
            if (now - _deToneAt > 1.5f)
            {
                _deToneAt = now;
                float pan = blockedH ? h : 0;
                if (kind == 2)
                {
                    Speech.Tone(Snd.Wall, 170, 45, pan * 0.8f, 0.8f, 1, 150, 0);
                    Speech.Tone(Snd.Wall, 170, 45, pan * 0.8f, 0.8f, 1, 150, 120);
                }
                else
                {
                    float f = blockedV && !blockedH ? (v > 0 ? 140 : 70) : 90;
                    Speech.Tone(Snd.Wall, f, 160, pan, 0.8f, 3, f, 0);
                }
            }
            if (kind == 2)
            {
                // an obstacle: say once how to get around it, no dead end text
                int oid = what != null ? what.GetInstanceID() : 0;
                if (oid != _obstSaid || now - _obstSaidAt > 20f)
                {
                    _obstSaid = oid; _obstSaidAt = now;
                    Log.Write("Hindernis " + (what != null ? GameInfo.Path(what.transform) : "?") + " bei " + pos.ToString("F2"));
                    Speech.Say(Loc.T(blockedH ? "obstacle_h" : "obstacle_v"), true);
                }
                _deVCount = 0;
                return;
            }
            if (blockedV && !blockedH) _deVCount++; else _deVCount = 0;
            if (Combat.InFight) return;
            // speech: always for sideways, for up/down only when pushed for about two seconds
            if (now - _deSpeechAt < 8f) return;
            if (!blockedH && _deVCount < 3) return;
            _deSpeechAt = now;
            string dirWord = blockedH ? Loc.T(h > 0 ? "blk_right" : "blk_left") : Loc.T(v > 0 ? "blk_up" : "blk_down");
            if (Combat.ScreenLockRunning) { Speech.Say(Loc.T("blocked_lock"), true); return; }
            BuildTargets();
            Target best = null;
            float bestScore = 9999f;
            foreach (Target t in _targets)
            {
                if (t.Kind != Kind.Exit) continue;
                float score = Vector3.Distance(pos, t.Pos);
                if (t.QuestRoute) score -= 1000f;
                else if (!t.Seen) score -= 50f;
                if (score < bestScore) { bestScore = score; best = t; }
            }
            Log.Write("Sackgasse " + dirWord + " bei " + pos.ToString("F2") + (best != null ? ", Ausgang " + best.Pos.ToString("F2") + " roh " + best.RawPos.ToString("F2") : ""));
            string s = Loc.T("blocked", dirWord);
            if (best != null)
            {
                s += " " + Loc.T("blocked_exit", best.Label(), GameInfo.Direction(pos, best.Pos));
                List<Vector3> way = PathGrid.Find(p, pos, best.Pos);
                if (way != null && way.Count > 1) s += " " + Loc.T("way", PathGrid.Describe(pos, way));
            }
            if (Settings.PadKeys) s += " " + Loc.T("blocked_help");
            Speech.Say(s, true);
        }

        // ---------------- learned room map + quest direction ----------------
        private static string GraphFile { get { return Path.Combine(Mod.DataDir, "raumkarte.txt"); } }

        private static void LoadGraph()
        {
            _graphLoaded = true;
            try
            {
                if (!File.Exists(GraphFile)) return;
                foreach (string line in File.ReadAllLines(GraphFile, Encoding.UTF8))
                {
                    int i = line.IndexOf('>');
                    if (i <= 0) continue;
                    AddEdge(line.Substring(0, i).Trim(), line.Substring(i + 1).Trim());
                }
            }
            catch (Exception e) { Log.Error("LoadGraph", e); }
        }

        private static bool AddEdge(string a, string b)
        {
            a = a.ToLower(); b = b.ToLower();
            if (a.Length == 0 || b.Length == 0) return false;
            HashSet<string> set;
            if (!_graph.TryGetValue(a, out set)) { set = new HashSet<string>(); _graph[a] = set; }
            return set.Add(b);
        }

        private static void LearnGraph()
        {
            if (!_graphLoaded) LoadGraph();
            string cur = GameInfo.SceneName;
            if (string.IsNullOrEmpty(cur)) return;
            bool changed = false;
            foreach (Target t in _targets) if (t.Kind == Kind.Exit) changed |= AddEdge(cur, t.ToScene);
            if (!changed) return;
            try
            {
                StringBuilder sb = new StringBuilder();
                foreach (KeyValuePair<string, HashSet<string>> kv in _graph)
                    foreach (string b in kv.Value) sb.Append(kv.Key).Append('>').Append(b).Append("\r\n");
                File.WriteAllText(GraphFile, sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception e) { Log.Error("SaveGraph", e); }
        }

        private static string _questLogged = "";

        public static List<Data_QuestItem> ActiveQuests()
        {
            List<Data_QuestItem> list = new List<Data_QuestItem>();
            try
            {
                if (!Singleton<QuestManager>.HasInstance()) return list;
                QuestManager qm = Singleton<QuestManager>.instance;
                if (qm == null || qm.QuestInventory == null || qm.QuestInventory.Items == null) return list;
                foreach (Data_Item it in qm.QuestInventory.Items)
                {
                    Data_QuestItem q = it as Data_QuestItem;
                    if (q == null) continue;
                    if (q.QuestState == QuestStates.New || q.QuestState == QuestStates.InProgress) list.Add(q);
                }
                // main quests first
                list.Sort((a, b) => ((int)a.QuestType).CompareTo((int)b.QuestType));
            }
            catch (Exception e) { Log.Error("ActiveQuests", e); }
            return list;
        }

        private static bool SceneMatches(string scene, string locKey)
        {
            if (string.IsNullOrEmpty(locKey) || string.IsNullOrEmpty(scene)) return false;
            if (scene.ToUpper() == locKey.ToUpper()) return true;
            string a = GameInfo.Translate(scene.ToUpper());
            string b = GameInfo.Translate(locKey);
            return !string.IsNullOrEmpty(a) && a != "null" && a == b;
        }

        /// <summary>Rooms with a marker on the phone map (exclamation = mission, question = optional).</summary>
        public static List<string> MarkedScenes(out bool mission)
        {
            List<string> ex = new List<string>(), qu = new List<string>();
            mission = false;
            PhoneHelp.RefreshMapData();
            try
            {
                MapDataManager mdm = MapDataManager.Instance;
                if (mdm == null || mdm.MapData == null) return ex;
                foreach (MapData md in mdm.MapData)
                {
                    if (md == null || md.Icons == null || string.IsNullOrEmpty(md.SceneName)) continue;
                    if (md.SceneName.Contains("Cutscene")) continue;
                    foreach (MapData.IconData ic in md.Icons)
                    {
                        if (ic == null || ic.Icon == null || !ic.ShowingIcon || !ic.ShowRequirementsMet) continue;
                        string n = ic.Icon.name.ToLower();
                        if (n.Contains("exclamation")) { if (!ex.Contains(md.SceneName.ToLower())) ex.Add(md.SceneName.ToLower()); }
                        else if (n.Contains("question")) { if (!qu.Contains(md.SceneName.ToLower())) qu.Add(md.SceneName.ToLower()); }
                    }
                }
            }
            catch (Exception e) { Log.Error("MarkedScenes", e); }
            if (ex.Count > 0) { mission = true; return ex; }
            return qu;
        }

        /// <summary>Next room on the shortest known way from the current room to the goal, or null.</summary>
        private static string NextHop(string cur, string goal)
        {
            if (World.Knows(cur) && World.Knows(goal))
            {
                List<string> way = World.Way(cur, goal);
                if (way != null && way.Count > 0) return way[0];
            }
            Dictionary<string, string> prev = new Dictionary<string, string>();
            Queue<string> queue = new Queue<string>();
            queue.Enqueue(cur);
            prev[cur] = null;
            while (queue.Count > 0)
            {
                string n = queue.Dequeue();
                HashSet<string> next;
                if (!_graph.TryGetValue(n, out next)) continue;
                foreach (string m in next)
                {
                    if (prev.ContainsKey(m)) continue;
                    prev[m] = n;
                    if (m == goal)
                    {
                        string hop = m;
                        while (prev[hop] != null && prev[hop] != cur) hop = prev[hop];
                        return hop;
                    }
                    queue.Enqueue(m);
                }
            }
            return null;
        }

        /// <summary>Rooms marked on the phone map become navigator targets: the exit on the way there is named after
        /// the marked room(s). Several marks through the same exit share one entry; marks in the current area come first.</summary>
        private static void AddRoomTargets()
        {
            bool mission;
            List<string> marks = MarkedScenes(out mission);
            string cur = World.Canon(GameInfo.SceneName);
            string what;
            string story = World.Story(out what);
            if (story != null && story != cur) { marks.Remove(story); marks.Insert(0, story); mission = true; }
            if (marks.Count == 0) return;
            // the story goal first; without one, the mark in the furthest area counts as the story goal
            marks.Sort(delegate (string x, string y)
            {
                if (x == story || y == story) return (x == story ? 0 : 1).CompareTo(y == story ? 0 : 1);
                return WorldNo(y).CompareTo(WorldNo(x));
            });
            int mainWorld = WorldNo(marks[0]);
            RCG.Player p = GameInfo.Player;
            Vector3 pp = p != null ? p.transform.position : Vector3.zero;
            List<Target> order = new List<Target>();
            Dictionary<Target, List<string>> rooms = new Dictionary<Target, List<string>>();
            Dictionary<Target, string> fmt = new Dictionary<Target, string>();
            Dictionary<Target, string> first = new Dictionary<Target, string>();
            foreach (string m in marks)
            {
                if (m == cur) continue;
                string room = GameInfo.RoomName(m);
                string hop = NextHop(cur, m);
                Target via = null;
                string f;
                if (hop != null)
                    foreach (Target t in _targets) if (t.Kind == Kind.Exit && t.RoomGoal == null && World.Canon(t.ToScene) == World.Canon(hop) && !t.Locked) { via = t; break; }
                if (via != null) f = World.Canon(hop) == World.Canon(m) ? "room_goal_direct" : "room_goal_via";
                else
                {
                    // way unknown yet: suggest the nearest exit to a room not visited yet
                    float best = float.MaxValue;
                    foreach (Target t in _targets)
                    {
                        if (t.Kind != Kind.Exit || t.RoomGoal != null || t.Seen || t.Locked) continue;
                        float d = Vector3.Distance(pp, t.Pos);
                        if (d < best) { best = d; via = t; }
                    }
                    if (via == null) continue;
                    f = "room_goal_unknown";
                }
                if (!rooms.ContainsKey(via)) { rooms[via] = new List<string>(); fmt[via] = f; first[via] = m; order.Add(via); }
                if (!rooms[via].Contains(room)) rooms[via].Add(room);
            }
            foreach (Target via in order)
            {
                string doorName = via.Name;
                List<string> rl = rooms[via];
                string roomText = rl.Count == 1 ? rl[0] : rl.Count == 2 ? rl[0] + " " + Loc.T("and") + " " + rl[1] : Loc.T("more_n", rl[0], rl.Count - 1);
                via.Name = Loc.T(fmt[via], roomText, doorName);
                via.RoomGoal = first[via];
                via.GoalHere = story != null ? first[via] == story : WorldNo(first[via]) == mainWorld;
                via.QuestRoute |= mission;
            }
            // story goal in another area and a bus stop here: name the stop to ride to
            try
            {
                string main = marks[0];
                if (main != cur)
                {
                    Target bus = null;
                    foreach (Target t in _targets) if (t.Obj is BusStop) { bus = t; break; }
                    BusStopData bd = bus != null ? Singleton<BusStopData>.instance : null;
                    if (bd != null)
                    {
                        string bestScene = null; int bestLen = int.MaxValue;
                        foreach (KeyValuePair<string, BusStopData.BusStopEntry> kv in bd.m_Entries)
                        {
                            string sc = (kv.Value.m_SceneName ?? "").ToLower();
                            if (World.Canon(sc) == cur || !bd.IsStopUnlocked(kv.Key)) continue;
                            int len = PathLen(sc, main);
                            if (len < bestLen) { bestLen = len; bestScene = sc; }
                        }
                        // only when riding saves at least two rooms
                        if (bestScene != null && bestLen + 2 < PathLen(cur, main))
                        {
                            bus.Name = Loc.T("busstop_goal", GameInfo.RoomName(bestScene), GameInfo.RoomName(main));
                            bus.BusMain = true;
                        }
                    }
                }
            }
            catch (Exception e) { Log.Error("Bus-Ziel", e); }
        }

        /// <summary>Area number: 4 for "world_4_junkyard".</summary>
        private static int WorldNo(string scene)
        {
            string w = WorldOf(scene);
            int i = w.LastIndexOf('_'), n;
            return i >= 0 && int.TryParse(w.Substring(i + 1), out n) ? n : 0;
        }

        /// <summary>Rooms on the shortest known way (0 = same room), or a large number if unknown.</summary>
        private static int PathLen(string from, string to)
        {
            if (World.Knows(from) && World.Knows(to))
            {
                List<string> way = World.Way(from, to);
                return way != null ? way.Count : 1000;
            }
            if (from == to) return 0;
            Dictionary<string, int> dist = new Dictionary<string, int> { { from, 0 } };
            Queue<string> q = new Queue<string>();
            q.Enqueue(from);
            while (q.Count > 0)
            {
                string n = q.Dequeue();
                HashSet<string> next;
                if (!_graph.TryGetValue(n, out next)) continue;
                foreach (string m in next)
                {
                    if (dist.ContainsKey(m)) continue;
                    dist[m] = dist[n] + 1;
                    if (m == to) return dist[m];
                    q.Enqueue(m);
                }
            }
            return 1000;
        }

        /// <summary>"world_4" from "world_4_junkyard".</summary>
        private static string WorldOf(string scene)
        {
            if (string.IsNullOrEmpty(scene)) return "";
            string[] p = scene.ToLower().Split('_');
            return p.Length >= 2 ? p[0] + "_" + p[1] : scene.ToLower();
        }

        private static string _markLogged = "";
        public static bool QuestHere;

        private static void MarkQuestRoute()
        {
            QuestHere = false;
            string cur = GameInfo.SceneName.ToLower();
            List<Data_QuestItem> quests = ActiveQuests();
            StringBuilder ql = new StringBuilder();
            foreach (Data_QuestItem q in quests) ql.Append(q.ItemName).Append('@').Append(q.Locattion).Append("; ");
            if (ql.ToString() != _questLogged)
            {
                bool first = _questLogged == null || _questLogged.Length == 0;
                _questLogged = ql.ToString();
                Log.Write("Aktive Quests: " + _questLogged);
                // a new quest may switch on objects in this room (e.g. the car crusher): protocol the room again
                if (!first) Geometry.Protocol("Aufgabe geaendert", false);
            }
            bool mission;
            List<string> marks = MarkedScenes(out mission);
            string ml = string.Join(", ", marks.ToArray());
            if (ml != _markLogged) { _markLogged = ml; Log.Write("Kartenmarkierungen" + (mission ? " (Mission)" : "") + ": " + ml); }

            // the story goal, then marked rooms, otherwise quest locations that are room names
            string here = World.Canon(cur);
            string story = World.Story(out StoryWhat);
            StoryHere = story != null && story == here;
            if (story != _storyLogged) { _storyLogged = story; Log.Write("Geschichte: naechstes Ziel " + (story ?? "keins") + " (" + StoryWhat + ")"); }
            QuestHere = marks.Contains(cur) || marks.Contains(here);
            List<string> goals = new List<string>();
            if (story != null) { if (StoryHere) return; goals.Add(story); }
            else if (marks.Count > 0) { if (QuestHere) return; goals.AddRange(marks); }
            else
                foreach (Data_QuestItem q in quests)
                    foreach (string sc in _graph.Keys)
                        if (SceneMatches(sc, q.Locattion)) { if (sc == cur) { QuestHere = true; return; } goals.Add(sc); }
            string hop = null;
            int len = int.MaxValue;
            foreach (string g in goals)
            {
                string h = NextHop(cur, g);
                if (h == null) continue;
                int l = PathLen(cur, g);
                if (l < len) { len = l; hop = h; }
            }
            if (hop == null) return;
            hop = World.Canon(hop);
            foreach (Target t in _targets)
                if (t.Kind == Kind.Exit && World.Canon(t.ToScene) == hop && !t.Locked) t.QuestRoute = true;
        }

        /// <summary>Text key of the next story step, and whether it happens in the current room.</summary>
        public static string StoryWhat;
        public static bool StoryHere;
        private static string _storyLogged = "";

        public static string QuestText()
        {
            List<Data_QuestItem> qs = ActiveQuests();
            bool mission;
            List<string> marks = MarkedScenes(out mission);
            string story = World.StoryText(), statues = World.StatueText();
            if (qs.Count == 0 && marks.Count == 0 && story.Length == 0) return Loc.T("no_quest") + " " + statues;
            List<string> parts = new List<string>();
            if (marks.Count > 0)
            {
                List<string> names = new List<string>();
                foreach (string m in marks) { names.Add(GameInfo.RoomName(m)); if (names.Count >= 4) break; }
                parts.Add(Loc.T("map_marks", string.Join(", ", names.ToArray())));
                if (QuestHere) parts.Add(Loc.T("mark_here"));
            }
            foreach (Data_QuestItem q in qs)
            {
                string name = GameInfo.TranslateOr(q.ItemName, GameInfo.Readable(q.ItemName));
                string loc = string.IsNullOrEmpty(q.Locattion) ? "" : GameInfo.TranslateOr(q.Locattion, GameInfo.Readable(q.Locattion));
                parts.Add(loc.Length > 0 ? Loc.T("quest_at", name, loc) : name);
                if (parts.Count >= 5) break;
            }
            string all = (story.Length > 0 ? story + " " : "") + (parts.Count > 0 ? Loc.T("quests") + ": " + string.Join(". ", parts.ToArray()) + ". " : "") + statues;
            return all.Trim();
        }
    }
}
