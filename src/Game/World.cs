using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace RCGAccess
{
    /// <summary>The game's complete room map (read from the scene files of the Steam version): which room leads where,
    /// which event opens a locked door, and where the main story goes next. The phone map has no marker for some parts
    /// of the story (for example after Abobo), so the navigator takes the next story room from here.</summary>
    public static class World
    {
        private static readonly string[] Rooms =
        {
            "world_1_lobby:world_2_schoolentrance,world_1_cafeteria",
            "world_1_gympool:world_1_1stfloora,world_1_gymbasketball,world_1_lockerroom",
            "world_1_cafeteria:world_1_gymbasketball,world_1_lobby,world_1_kitchen",
            "world_1_gymbasketball:world_1_cafeteria,world_1_gympool",
            "world_1_sexed:world_1_1stfloorb,world_1_1stfloora",
            "world_1_chemistry:world_1_2ndfloorb,world_1_2ndfloora",
            "world_1_detention:world_1_3rdfloor",
            "world_1_freezer:world_1_kitchen",
            "world_1_1stfloorb:world_1_2ndfloorb,world_1_sexed",
            "world_1_1stfloora:world_1_sexed,world_1_gympool",
            "world_1_2ndfloorb:world_1_chemistry,world_1_1stfloorb",
            "world_1_2ndfloora:world_1_3rdfloor,world_1_chemistry",
            "world_1_3rdfloor:world_1_rooftop,world_1_detention,world_1_2ndfloora,world_1_restroom",
            "world_1_kitchen:world_1_freezer,world_1_cafeteria",
            "world_1_lockerroom:world_1_gympool",
            "world_1_restroom:world_1_3rdfloor",
            "world_1_rooftop:world_1_3rdfloor",
            "world_2_schoolentrance:world_2_beanballcourt,world_1_lobby,world_2_frontgate",
            "world_2_alleyway:world_2_windingway,world_2_mallrear,world_2_pattinsonbackyard",
            "world_2_beanballcourt:world_2_schoolentrance",
            "world_2_constructionpit:world_4_citystreets1,world_2_mallentrance,world_2_constructionsite",
            "world_2_constructionsite:world_2_constructionpit",
            "world_2_foodcourt:world_2_mallexit,world_2_storeentrances",
            "world_2_frontgate:world_2_northravinelane,world_2_schoolentrance",
            "world_2_mallentrance:world_2_malllobby,world_2_windingway,world_2_constructionpit",
            "world_2_malllobby:world_2_storeentrances,world_2_mallentrance",
            "world_2_mallrear:world_2_alleyway,world_3_shoppingentrance",
            "world_2_mallexit:world_3_shoppingentrance,world_2_foodcourt",
            "world_2_northravinelane:world_2_frontgate,world_2_pattinsonhouse,world_2_windingway",
            "world_2_pattinsonbackyard:world_2_pattinsonhouse,world_2_alleyway",
            "world_2_pattinsonhouse:world_2_northravinelane,world_2_pattinsonbackyard",
            "world_2_storeentrances:world_2_malllobby,world_2_foodcourt",
            "world_2_windingway:world_2_alleyway,world_2_northravinelane,world_2_mallentrance",
            "world_3_arcade:world_3_shoppingvideogames",
            "world_3_backalley:world_3_sweatshop,world_4_citystreets1",
            "world_3_fashionfactory:world_3_sweatshop",
            "world_3_floor1:world_3_shoppingtoys,world_3_floor2,world_3_floor8",
            "world_3_floor2:world_3_floor1,world_3_floor3",
            "world_3_floor3:world_3_floor2,world_3_floor4",
            "world_3_floor4:world_3_floor3,world_3_floor5",
            "world_3_floor5:world_3_floor6,world_3_floor4",
            "world_3_floor6:world_3_floor5,world_3_floor7",
            "world_3_floor7:world_3_floor6,world_3_floor8",
            "world_3_floor8:world_3_floor7,world_3_floor1,world_3_pawnshop",
            "world_3_pawnshop:world_3_floor8",
            "world_3_runway:world_3_shoppingfashion,world_3_sweatshop",
            "world_3_shoppingentrance:world_2_mallrear,world_2_mallexit,world_3_shoppingvideogames",
            "world_3_shoppingfashion:world_3_runway,world_3_shoppingtoys",
            "world_3_shoppingtoys:world_3_floor1,world_3_shoppingfashion,world_3_shoppingvideogames",
            "world_3_shoppingvideogames:world_3_shoppingtoys,world_3_arcade,world_3_shoppingentrance",
            "world_3_sweatshop:world_3_runway,world_3_backalley,world_3_fashionfactory",
            "world_4_backalley:world_4_barinterior,world_4_citystreets2",
            "world_4_barinterior:world_4_citystreets1,world_4_backalley",
            "world_4_basketball:world_4_park",
            "world_4_citystreets1:world_4_barinterior,world_4_shantytown,world_2_constructionpit",
            "world_4_citystreets2:world_4_backalley,world_4_junkyard",
            "world_4_junkyard:world_4_citystreets2,world_4_skidrow,world_4_transitstation",
            "world_4_park:world_4_basketball,world_4_shantytown,world_4_transitstation",
            "world_4_shantytown:world_4_citystreets1,world_4_park",
            "world_4_skidrow:world_4_subway,world_4_junkyard",
            "world_4_subway:world_4_skidrow,world_4_undergroundtemple",
            "world_4_transitstation:world_4_tunnel,world_4_park,world_4_junkyard",
            "world_4_tunnel:world_4_transitstation,world_5_beachstorefront",
            "world_4_undergroundtemple:world_4_subway",
            "world_5_beach:world_5_beachstorefront,world_5_piersboats",
            "world_5_aquarium:world_5_publicpark,world_5_fancyhotellobby",
            "world_5_beachhomes:world_5_fancyhotellobby,world_5_beachstorefront",
            "world_5_beachstorefront:world_4_tunnel,world_5_beach,world_5_beachhomes",
            "world_5_fancyhotellobby:world_5_beachhomes,world_5_aquarium",
            "world_5_fishmarket:world_5_piersboats,world_5_themepark",
            "world_5_piersboats:world_5_fishmarket,world_5_beach,world_5_yachtconcert",
            "world_5_publicpark:world_6_towerentrance,world_5_aquarium,world_5_restroom,world_5_themepark",
            "world_5_restroom:world_5_publicpark",
            "world_5_themepark:world_5_fishmarket,world_5_publicpark",
            "world_5_yachtconcert:world_5_piersboats",
            "world_6_balcony:world_6_floor13,world_6_floor21",
            "world_6_casino:world_6_lobby,world_6_floor8",
            "world_6_floor8:world_6_hotelroom,world_6_floor13,world_6_casino",
            "world_6_floor13:world_6_moneylaundering,world_6_floor8,world_6_balcony",
            "world_6_floor21:world_6_balcony,world_6_scienceexperiments",
            "world_6_floor50:world_6_scienceexperiments,world_6_weaponsroom,world_6_penthouse",
            "world_6_hotelroom:world_6_floor8",
            "world_6_lobby:world_6_restroom,world_6_towerentrance,world_6_casino",
            "world_6_moneylaundering:world_6_floor13",
            "world_6_penthouse:world_6_floor50",
            "world_6_restroom:world_6_lobby",
            "world_6_scienceexperiments:world_6_floor50,world_6_floor21",
            "world_6_towerentrance:world_5_publicpark,world_6_lobby",
            "world_6_weaponsroom:world_6_floor50",
        };

        /// <summary>from>to|events: the door is open when one of the events (separated by /) has happened;
        /// "!" = open as long as that event has not happened.</summary>
        private static readonly string[] Locks =
        {
            "world_1_gympool>world_1_lockerroom|Kill Misuzu",
            "world_1_cafeteria>world_1_kitchen|Kill Misuzu",
            "world_1_3rdfloor>world_1_restroom|Kill Misuzu",
            "world_1_3rdfloor>world_1_rooftop|Kill Misuzu",
            "world_1_kitchen>world_1_freezer|Complete Gross Appetite!",
            "world_2_alleyway>world_2_mallrear|Kill Yamada",
            "world_2_constructionpit>world_4_citystreets1|Kill Seamstress",
            "world_2_mallentrance>world_2_malllobby|Complete Open for Business!",
            "world_2_mallentrance>world_2_constructionpit|Accept Construction Unlock",
            "world_2_mallexit>world_3_shoppingentrance|Kill Yamada",
            "world_2_northravinelane>world_2_pattinsonhouse|Accept Open for Business!",
            "world_2_pattinsonbackyard>world_2_pattinsonhouse|Collect Open for Business!",
            "world_2_pattinsonhouse>world_2_northravinelane|!Collect Open for Business!/Complete Open for Business!",
            "world_2_pattinsonhouse>world_2_pattinsonbackyard|Collect Open for Business!",
            "world_2_windingway>world_2_alleyway|Collect Open for Business!",
            "world_3_floor1>world_3_floor8|Collect Fashion Gold!",
            "world_3_floor1>world_3_floor2|!Collect Fashion Gold!/Complete Fashion Gold!",
            "world_3_floor8>world_3_floor7|!Collect Fashion Gold!/Complete Fashion Gold!",
            "world_3_floor8>world_3_floor1|Collect Fashion Gold!",
            "world_3_shoppingentrance>world_3_shoppingvideogames|Accept Mayor Statues be Golden!",
            "world_3_shoppingtoys>world_3_floor1|Accept Fashion Gold!",
            "world_3_shoppingfashion>world_3_runway|!RCG_Event_PassiveDialog_Scene_045/Collect Fashion Gold!",
            "world_3_sweatshop>world_3_backalley|Kill Seamstress",
            "world_3_sweatshop>world_3_fashionfactory|Complete Fashion Gold!",
            "world_4_skidrow>world_4_subway|Complete Zombie Crusher!",
            "world_4_transitstation>world_4_tunnel|Kill Abobo",
            "world_5_beachstorefront>world_5_beachhomes|Reach BeachHomes",
            "world_5_piersboats>world_5_yachtconcert|Complete We're on the list!",
            "world_5_publicpark>world_6_towerentrance|Kill NOIZE",
            "world_6_floor50>world_6_scienceexperiments|!Complete Things that Make You Go BOOM!/Things that Make You Go BOOM! Explosion",
            "world_6_floor50>world_6_weaponsroom|!Complete Things that Make You Go BOOM!/Things that Make You Go BOOM! Explosion",
            "world_6_floor50>world_6_penthouse|Things that Make You Go BOOM! Explosion",
        };

        private static readonly Dictionary<string, List<string>> _next = new Dictionary<string, List<string>>();
        private static readonly Dictionary<string, string[]> _lock = new Dictionary<string, string[]>();

        static World()
        {
            foreach (string r in Rooms)
            {
                int i = r.IndexOf(':');
                _next[r.Substring(0, i)] = new List<string>(r.Substring(i + 1).Split(','));
            }
            foreach (string l in Locks)
            {
                int i = l.IndexOf('|');
                _lock[l.Substring(0, i)] = l.Substring(i + 1).Split('/');
            }
        }

        /// <summary>One name per room: the boss rooms have extra scenes for their intro ("..._Cutscene").</summary>
        public static string Canon(string scene)
        {
            if (string.IsNullOrEmpty(scene)) return "";
            string s = scene.ToLowerInvariant();
            foreach (string suf in new[] { "_cutscenetobonus", "_cutscene2", "_cutscene", "_bonus" })
                if (s.EndsWith(suf, StringComparison.Ordinal)) return s.Substring(0, s.Length - suf.Length);
            return s;
        }

        public static bool Knows(string scene) { return _next.ContainsKey(Canon(scene)); }

        /// <summary>True if the story event with this name has happened in the current save.</summary>
        public static bool Happened(string ev)
        {
            try { return EventManager.instance != null && EventManager.instance.GetEventCalled(ev) != null; }
            catch { return false; }
        }

        /// <summary>False for a door the story keeps shut for now.</summary>
        public static bool Open(string from, string to)
        {
            string[] alt;
            if (!_lock.TryGetValue(Canon(from) + ">" + Canon(to), out alt)) return true;
            if (EventManager.instance == null || Happened("Force Unlock All Doors")) return true;
            foreach (string a in alt)
                if (a[0] == '!' ? !Happened(a.Substring(1)) : Happened(a)) return true;
            return false;
        }

        /// <summary>Rooms from "from" (not included) to "to"; null if there is no way. Locked doors count as walls.</summary>
        public static List<string> Way(string from, string to, bool ignoreLocks)
        {
            from = Canon(from); to = Canon(to);
            List<string> res = new List<string>();
            if (from == to) return res;
            Dictionary<string, string> prev = new Dictionary<string, string> { { from, null } };
            Queue<string> q = new Queue<string>();
            q.Enqueue(from);
            while (q.Count > 0)
            {
                string n = q.Dequeue();
                List<string> next;
                if (!_next.TryGetValue(n, out next)) continue;
                foreach (string m in next)
                {
                    if (prev.ContainsKey(m) || (!ignoreLocks && !Open(n, m))) continue;
                    prev[m] = n;
                    if (m == to)
                    {
                        for (string x = m; x != from; x = prev[x]) res.Insert(0, x);
                        return res;
                    }
                    q.Enqueue(m);
                }
            }
            return null;
        }

        /// <summary>Way that respects locked doors, otherwise the way without them (null if the room is unknown).</summary>
        public static List<string> Way(string from, string to) { return Way(from, to, false) ?? Way(from, to, true); }

        // ---------------- main story ----------------
        /// <summary>Room of the next story step and the text key of what to do there; null when the story is done or
        /// cannot be read. The steps go from the end of the story to its start: the first one that has begun counts.</summary>
        public static string Story(out string what)
        {
            what = null;
            if (EventManager.instance == null) return null;
            string[][] steps =
            {
                // begun when,                                   done when,                                       room,                      text
                new[] { "Things that Make You Go BOOM! Explosion", "Kill Sabuko", "world_6_penthouse", "story_penthouse" },
                new[] { "Complete Things that Make You Go BOOM!", "Things that Make You Go BOOM! Explosion", "world_6_floor50", "story_explosion" },
                new[] { "Kill NOIZE", "Accept Things that Make You Go BOOM!", "world_6_floor50", "story_floor50" },
                new[] { "Complete We're on the list!", "Kill NOIZE", "world_5_yachtconcert", "story_noize" },
                new[] { "Complete Super Fans!", "Complete We're on the list!", "world_5_piersboats", "story_tickets" },
                new[] { "Accept We're on the list!", "Accept Super Fans!", "world_5_fancyhotellobby", "story_hotel" },
                new[] { "Kill Abobo", "Accept We're on the list!", "world_5_piersboats", "story_piers" },
                new[] { "Complete Zombie Crusher!", "Kill Abobo", "world_4_undergroundtemple", "story_abobo" },
                new[] { "Collect Zombie Crusher!", "Complete Zombie Crusher!", "world_4_junkyard", "story_kenji_back" },
                new[] { "Accept Zombie Crusher!", "Collect Zombie Crusher!", "world_4_junkyard", "story_crusher" },
                new[] { "Kill Seamstress", "Accept Zombie Crusher!", "world_4_junkyard", "story_kenji" },
                new[] { "Complete Fashion Gold!", "Kill Seamstress", "world_3_fashionfactory", "story_hibari" },
                new[] { "Collect Fashion Gold!", "Complete Fashion Gold!", "world_3_sweatshop", "story_sweatshop" },
                new[] { "Accept Fashion Gold!", "Collect Fashion Gold!", "world_3_pawnshop", "story_pawnshop" },
                new[] { "RCG_Event_PassiveDialog_Scene_045", "Accept Fashion Gold!", "world_3_shoppingfashion", "story_hasebe" },
                new[] { "RCG_Event_PortraitDialog_Scene_043", "RCG_Event_PassiveDialog_Scene_045", "world_3_sweatshop", "story_sweatshop" },
                new[] { "Kill Yamada", "RCG_Event_PortraitDialog_Scene_043", "world_3_shoppingvideogames", "story_yoko" },
                new[] { "Accept Construction Unlock", "Kill Yamada", "world_2_constructionsite", "story_yamada" },
                new[] { "Complete Open for Business!", "Accept Construction Unlock", "world_2_foodcourt", "story_foodcourt" },
                new[] { "Collect Open for Business!", "Complete Open for Business!", "world_2_mallentrance", "story_keys_back" },
                new[] { "Accept Open for Business!", "Collect Open for Business!", "world_2_pattinsonhouse", "story_pattinson" },
                new[] { "Complete A Burger to Godai For!", "Accept Open for Business!", "world_2_mallentrance", "story_mall" },
                new[] { "Collect A Burger to Godai For!", "Complete A Burger to Godai For!", "world_2_northravinelane", "story_burger_back" },
                new[] { "Accept A Burger to Godai For!", "Collect A Burger to Godai For!", "world_2_mallentrance", "story_burger" },
                new[] { "Kill Misuzu", "Accept A Burger to Godai For!", "world_2_northravinelane", "story_godai" },
                new[] { "Accept Lets Beat It!", "Kill Misuzu", "world_1_lobby", "story_misuzu" },
            };
            if (Happened("Kill Sabuko")) return null;
            foreach (string[] s in steps)
            {
                if (!Happened(s[0])) continue;
                if (Happened(s[1])) return null; // between two steps with own map markers (e.g. collecting the explosives)
                what = s[3];
                return s[2];
            }
            return null;
        }

        /// <summary>"Next in the story: ... Way: A, B, C." for the quest overview; "" when the story gives no hint.</summary>
        public static string StoryText()
        {
            string what;
            string goal = Story(out what);
            if (goal == null) return "";
            string cur = Canon(GameInfo.SceneName);
            string s = Loc.T("story_next", Loc.T(what));
            if (goal == cur) return s + " " + Loc.T("story_here");
            List<string> way = Way(cur, goal);
            if (way == null || way.Count == 0) return s;
            List<string> names = new List<string>();
            foreach (string r in way) { names.Add(GameInfo.RoomName(r)); if (names.Count >= 6) break; }
            if (way.Count > names.Count) names[names.Count - 1] = Loc.T("way_more", names[names.Count - 1], way.Count - names.Count);
            return s + " " + Loc.T("story_way", string.Join(", ", names.ToArray()));
        }

        // ---------------- Sabu statues ----------------
        private static readonly string[] Statues =
        {
            "World_1_GymPool", "World_1_Chemistry", "World_2_SchoolEntrance", "World_2_Alleyway", "World_2_ConstructionPit",
            "World_2_MallLobby", "World_2_WindingWay", "World_3_Arcade", "World_3_BackAlley", "World_3_PawnShop",
            "World_3_ShoppingFashion", "World_3_ShoppingToys", "World_3_SweatShop", "World_4_BackAlley", "World_4_CityStreets2",
            "World_4_JunkYard", "World_4_Park", "World_4_ShantyTown", "World_4_TransitStation", "World_5_Beach",
            "World_5_BeachHomes", "World_5_BeachStorefront", "World_5_FancyHotelLobby", "World_6_Floor8", "World_6_MoneyLaundering",
        };

        /// <summary>Statues destroyed so far and the nearest room (that can be reached now) with one left.</summary>
        public static string StatueText()
        {
            try
            {
                List<string> left = new List<string>();
                foreach (string s in Statues)
                    if (!RCG_Moments.Moments.Contains("GameObject: SabuBust | Scene: " + s)) left.Add(s);
                int done = Statues.Length - left.Count;
                if (left.Count == 0) return Loc.T("statues_all", Statues.Length);
                string cur = GameInfo.SceneName, best = null;
                int bl = int.MaxValue;
                foreach (string s in left)
                {
                    List<string> w = Way(cur, s, false);
                    if (w != null && w.Count < bl) { bl = w.Count; best = s; }
                }
                string t = Loc.T("statues", done, Statues.Length);
                if (best != null) t += " " + (bl == 0 ? Loc.T("statue_here") : Loc.T("statue_near", GameInfo.RoomName(best), bl));
                return t;
            }
            catch (Exception e) { Log.Error("StatueText", e); return ""; }
        }
    }
}
