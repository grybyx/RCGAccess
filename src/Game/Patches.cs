using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RCG;
using TMPro;
using UnityEngine;

namespace RCGAccess
{
    /// <summary>Harmony hooks into the game.</summary>
    public static class Patches
    {
        private const BindingFlags All = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        private static void Post(Harmony h, Type t, string method, string postfix, Type[] args = null)
        {
            try
            {
                MethodInfo m = args == null ? t.GetMethod(method, All) : t.GetMethod(method, All, null, args, null);
                if (m == null) { Log.Write("Patch: Methode nicht gefunden " + t.Name + "." + method); return; }
                h.Patch(m, null, new HarmonyMethod(typeof(Patches).GetMethod(postfix, BindingFlags.Static | BindingFlags.Public)));
                Log.Write("Patch aktiv: " + t.Name + "." + method);
            }
            catch (Exception e) { Log.Error("Patch " + t.Name + "." + method, e); }
        }

        public static void Apply(Harmony h)
        {
            Post(h, typeof(UI_InputSelectable), "ToggleHover", "HoverPost");
            Post(h, typeof(DefenseCollider), "Attemp_Hit", "HitPost");
            Post(h, typeof(SeamstressController), "DoNeedleCycloneAttack", "CyclonePost");
            Post(h, typeof(UI_StoreItemDisplayV2), "ToggleHover", "StoreHoverPost");
            Post(h, typeof(UI_CharacterSelectOption), "OnHover", "CharHoverPost");
            Post(h, typeof(UI_FileSelectOption), "OnHover", "FileHoverPost");
            Post(h, typeof(UI_ModeSelectOption), "ToggleHover", "ModeHoverPost");
            Post(h, typeof(UI_BusStopMenu), "OnEnable", "BusMenuPost");
            Post(h, typeof(WorldBreakable), "DamageEvent", "BreakablePost");
            Post(h, typeof(WallCrusher), "StartClosing", "CrusherPost");
            Post(h, typeof(UI_DialogSystem), "ResetCurrentDialog", "DialogPost");
            Post(h, typeof(UI_PortraitDialogSystem), "SetCurrentLineValues", "PortraitPost");
            Post(h, typeof(UI_TutorialSlideIn), "Init", "TutorialPost");
            Post(h, typeof(InteractEntity), "ToggleInteractSymbol", "InteractPost");
            Post(h, typeof(InteractEntity_Store), "ToggleInteractSymbol", "InteractPost");
            Post(h, typeof(PlayerInput), "Update", "PlayerInputPost");
            Post(h, typeof(UI_ScreenManager), "DisableOtherScreens", "ScreenPost");
            Post(h, typeof(ScreenLock), "ReportEnemyDeath", "EnemyDeathPost");
            Post(h, typeof(UI_ItemPickup), "SetWhatYouGotText", "RewardPost");
            Post(h, typeof(UI_StoreScreenV2), "OnGotoStore", "StoreOpenPost");
            Post(h, typeof(UI_StoreScreenV2), "OnLeaveStore", "StoreLeavePost");
            Post(h, typeof(UI_PhoneScreen_ExtendedMap), "ShowMapIndicators", "MapIndicatorsPost");
            Post(h, typeof(PlayerRecruit), "RecruitLastGrabbed", "RecruitPost");
            try
            {
                MethodInfo rb = typeof(PlayerRecruit).GetMethod("RecruitButtonPressed", BindingFlags.Instance | BindingFlags.Public);
                h.Patch(rb, new HarmonyMethod(typeof(Patches).GetMethod("RecruitButtonPre", BindingFlags.Static | BindingFlags.Public)),
                    new HarmonyMethod(typeof(Patches).GetMethod("RecruitButtonPost", BindingFlags.Static | BindingFlags.Public)));
                Log.Write("Patch aktiv: PlayerRecruit.RecruitButtonPressed");
            }
            catch (Exception e) { Log.Error("Patch RecruitButtonPressed", e); }
            try
            {
                MethodInfo set = AccessTools.PropertySetter(typeof(RCG.Player), "Stamina");
                h.Patch(set, new HarmonyMethod(typeof(Patches).GetMethod("StaminaPre", BindingFlags.Static | BindingFlags.Public)));
                Log.Write("Patch aktiv: Player.Stamina (Schutz vor Schaden)");
            }
            catch (Exception e) { Log.Error("Patch Player.Stamina", e); }
            try
            {
                MethodInfo set = AccessTools.PropertySetter(typeof(CombatEntity), "Stamina");
                h.Patch(set, new HarmonyMethod(typeof(Patches).GetMethod("BossStaminaPre", BindingFlags.Static | BindingFlags.Public)));
                Log.Write("Patch aktiv: CombatEntity.Stamina (Schaden an Bossen)");
            }
            catch (Exception e) { Log.Error("Patch CombatEntity.Stamina", e); }
            Post(h, typeof(InteractEntity_DropV2), "Interact", "DropV2Post", new Type[] { typeof(int), typeof(bool).MakeByRefType() });
            Post(h, typeof(InteractEntity_QuestNPC), "Interact", "QuestNpcPost", new Type[] { typeof(CombatEntity), typeof(bool).MakeByRefType() });
            Post(h, typeof(InteractEntity_QuestNPC), "Interact", "QuestNpcIdPost", new Type[] { typeof(int), typeof(bool).MakeByRefType() });
            Post(h, typeof(InteractEntity_Drop), "Interact", "DropPost", new Type[] { typeof(int), typeof(bool).MakeByRefType() });
        }

        public static void HoverPost(UI_InputSelectable __instance, int __0, bool __1)
        {
            try { if (__1) UiReader.OnHover(__instance); } catch (Exception e) { Log.Error("HoverPost", e); }
        }

        public static void StoreHoverPost(UI_StoreItemDisplayV2 __instance, bool __0)
        {
            try
            {
                if (!__0) return;
                string s = UiReader.ReadFields(__instance, "_itemName", "_itemPrice", "_itemDescription").Replace("???", Loc.T("phone_slot_unknown"));
                try
                {
                    RCG.Player pl = GameInfo.Player;
                    if (__instance.Item != null && pl != null)
                    {
                        float money = Combat.Money(pl);
                        if (money >= 0 && __instance.Item.ItemPrice > money + 0.001f) s += ", " + Loc.T("shop_expensive");
                    }
                }
                catch { }
                UiReader.OnSpecificFocus(__instance, s);
            }
            catch (Exception e) { Log.Error("StoreHoverPost", e); }
        }

        public static void CharHoverPost(UI_CharacterSelectOption __instance, int __0)
        {
            try
            {
                if (__0 != 0) return;
                UiReader.OnSpecificFocus(__instance, __instance.Character.ToString());
            }
            catch (Exception e) { Log.Error("CharHoverPost", e); }
        }

        public static void FileHoverPost(UI_FileSelectOption __instance)
        {
            try
            {
                UI_FileSelectOption f = __instance;
                UiReader.OnSpecificFocus(f, () => UiReader.ReadFields(f, "_fileText", "_progressText", "_mainAreaText", "_subAreaText"));
            }
            catch (Exception e) { Log.Error("FileHoverPost", e); }
        }

        private static readonly FieldInfo _modeOptionText = typeof(UI_ModeSelectOption).GetField("OptionText", BindingFlags.Instance | BindingFlags.NonPublic);

        /// <summary>"Title, value" of a mode option (players, difficulty, friendly fire). The title is the child named
        /// "...Title"; hint texts like "How many players? >>" are left out. Empty while the title is not shown yet.</summary>
        private static string ModeText(UI_ModeSelectOption o)
        {
            if (o == null) return "";
            TMP_Text vt = _modeOptionText != null ? _modeOptionText.GetValue(o) as TMP_Text : null;
            string value = vt != null ? GameInfo.Clean(vt.text) : "";
            // the title sits next to the value text (e.g. DifficultyOption/DifficultyTitle beside DifficultyOption/ChoiceText)
            string title = "";
            List<Transform> roots = new List<Transform>();
            if (vt != null && vt.transform.parent != null) roots.Add(vt.transform.parent);
            roots.Add(o.transform);
            foreach (Transform r in roots)
            {
                foreach (TMP_Text t in r.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (t == vt || t.name.IndexOf("Title", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    string c = GameInfo.Clean(t.text);
                    if (c.Length > 0 && !c.Contains(">>")) { title = c; break; }
                }
                if (title.Length > 0) break;
            }
            if (title.Length == 0 && Time.realtimeSinceStartup - UiReader.ScreenChangedAt < 2.4f) return "";
            if (title.Length == 0) return value;
            if (value.Length == 0 || string.Equals(title, value, StringComparison.OrdinalIgnoreCase)) return title;
            return title + ", " + value;
        }

        /// <summary>Hits on quest breakables (Sabu statues, fancy cars): tone and hits left, or "destroyed".</summary>
        public static void BreakablePost(WorldBreakable __instance, DamageInfo __0)
        {
            try
            {
                if (__0 == null || !(__0.Attacker is RCG.Player)) return;
                Transform r = __instance.transform;
                string kind = null;
                for (Transform t = r; t != null && kind == null; t = t.parent) kind = Navigator.QuestBreakKind(t.name);
                if (kind == null) return;
                int left = __instance.HitsToDie;
                string name = Loc.T(kind).Split(',')[0];
                Log.Write("Treffer auf " + __instance.name + ", noch " + left);
                if (left <= 0)
                {
                    Speech.Tone(Snd.Attack, 523, 120, 0, 0.8f, 0, 1047, 0);
                    if (kind != "car_target") Speech.Say(Loc.T("break_done", name), false); // the game itself says "Fancy car destroyed!"
                }
                else
                {
                    Speech.Tone(Snd.Attack, 880, 60, 0, 0.7f, 0, 880, 0);
                    Speech.Say(Loc.T("break_hit", left), true);
                }
            }
            catch (Exception e) { Log.Error("BreakablePost", e); }
        }

        public static void CrusherPost(WallCrusher __instance)
        {
            try { CrusherHelp.OnStartClosing(__instance); } catch (Exception e) { Log.Error("CrusherPost", e); }
        }

        public static void BusMenuPost(UI_BusStopMenu __instance)
        {
            try { BusHelp.OnEnable(__instance); } catch (Exception e) { Log.Error("BusMenuPost", e); }
        }

        public static void ModeHoverPost(UI_ModeSelectOption __instance, bool __0)
        {
            try
            {
                if (!__0) return;
                UI_ModeSelectOption o = __instance;
                UiReader.OnSpecificFocus(o, () => ModeText(o));
            }
            catch (Exception e) { Log.Error("ModeHoverPost", e); }
        }

        public static void DialogPost(UI_DialogSystem __instance)
        {
            UiReader.OnDialogReset(__instance);
        }

        public static void PortraitPost(UI_PortraitDialogSystem __instance)
        {
            UiReader.OnPortraitLine(__instance);
        }

        public static void TutorialPost(UI_TutorialSlideIn __instance, string __0, string __1)
        {
            UiReader.OnTutorial(__instance, __0, __1);
        }

        public static void InteractPost(InteractEntity __instance, int __0, bool __1)
        {
            Navigator.OnInteractSymbol(__instance, __0, __1);
        }

        /// <summary>Damage help: halves or blocks every loss of health of the players (healing is untouched).</summary>
        public static void StaminaPre(RCG.Player __instance, ref int __0)
        {
            try
            {
                int cur = __instance.Stamina;
                if (__0 >= cur || cur <= 0) return;
                if (GameState.CurrentState != GameStates.Playing && GameState.CurrentState != GameStates.Cinematic) return;
                Combat.OnPlayerHit(__instance, cur - __0);
                if (Settings.Invulnerable) __0 = cur;
                else
                {
                    if (Settings.HalfDamage) __0 = cur - Mathf.CeilToInt((cur - __0) / 2f);
                    if (Settings.KeepAlive && __0 < 1) { __0 = 1; Combat.OnKeptAlive(); }
                }
            }
            catch (Exception e) { Log.Error("StaminaPre", e); }
        }

        /// <summary>Damage to bosses: double, fourfold or down to the next phase threshold (the game's
        /// BossBaseEntity.CheckForHealthChange clamps the health to the phase limit, so a phase is never skipped).</summary>
        public static void BossStaminaPre(CombatEntity __instance, ref int __0)
        {
            try
            {
                if (Settings.BossDamage == 0) return;
                BossBaseEntity b = __instance as BossBaseEntity;
                if (b == null) return;
                int cur = b.Stamina;
                if (__0 >= cur || cur <= 0) return;
                if (GameState.CurrentState != GameStates.Playing) return;
                int loss = cur - __0;
                int nv = Settings.BossDamage == 1 ? cur - loss * 2 : Settings.BossDamage == 2 ? cur - loss * 4 : 0;
                __0 = Mathf.Max(0, nv);
                Log.Write("Boss-Schaden: " + b.name + " " + cur + " -> " + __0 + " (Spiel: -" + loss + ")");
            }
            catch (Exception e) { Log.Error("BossStaminaPre", e); }
        }

        public static void RecruitPost(PlayerRecruit __instance, bool __result)
        {
            try { if (__instance._Player != null && __instance._Player.PlayerID == 0) Combat.OnRecruit(__result); } catch { }
        }

        public static void RecruitButtonPre(PlayerRecruit __instance)
        {
            try { Combat.OnRecruitButton(__instance._Player); } catch { }
        }

        public static void CyclonePost() { try { BossHelp.OnCyclone(); } catch { } }

        private static float _hitLogAt;

        /// <summary>Hits of player 1 on enemies: depth difference, to check the radar's "on your line" range.</summary>
        public static void HitPost(DefenseCollider __instance, bool __result, object inOtherIAttacker)
        {
            try
            {
                if (!__result) return;
                RCG.Player p = inOtherIAttacker as RCG.Player;
                if (p == null || p.PlayerID != 0) return;
                EnemyEnitity e = __instance.GetComponentInParent<EnemyEnitity>();
                if (e == null) return;
                Combat.OnPlayerHitEnemy(p, e);
                float now = Time.realtimeSinceStartup;
                if (now - _hitLogAt < 0.3f) return;
                _hitLogAt = now;
                Vector3 a = p.transform.position, b = e.transform.position;
                Log.Write("Treffer auf " + Combat.EnemyName(e) + " dx " + (b.x - a.x).ToString("F2") + " dz " + (b.z - a.z).ToString("F2"));
            }
            catch { }
        }

        public static void RecruitButtonPost(PlayerRecruit __instance)
        {
            try { Combat.OnRecruitButtonDone(__instance._Player); } catch { }
        }

        public static void RewardPost(UI_ItemPickup __instance, int __0)
        {
            PhoneHelp.OnReward(__instance, __0);
        }

        public static void StoreOpenPost() { PhoneHelp.OnStoreOpened(); }
        public static void StoreLeavePost() { PhoneHelp.OnStoreLeft(); }

        public static void MapIndicatorsPost()
        {
            PhoneHelp.OnMapIndicators();
        }

        public static void EnemyDeathPost(EnemyEnitity __0)
        {
            Combat.OnEnemyDeathReported(__0);
        }

        public static void QuestNpcPost(InteractEntity_QuestNPC __instance, CombatEntity __0, ref bool __1)
        {
            try
            {
                RCG.Player pl = __0 as RCG.Player;
                if (pl == null || pl.PlayerID != 0) return;
                UiReader.OnNpcTalk(__instance, __1);
            }
            catch (Exception e) { Log.Error("QuestNpcPost", e); }
        }

        public static void QuestNpcIdPost(InteractEntity_QuestNPC __instance, int __0, ref bool __1)
        {
            NpcHelp.OnInteract(__instance, __0, __1);
        }

        public static void DropV2Post(InteractEntity_DropV2 __instance, int __0, ref bool __1)
        {
            if (__1 && __0 == 0) Pickups.OnDropV2(__instance);
        }

        public static void DropPost(InteractEntity_Drop __instance, int __0, ref bool __1)
        {
            if (__1 && __0 == 0) Pickups.OnDrop(__instance);
        }

        public static void ScreenPost(UI_ScreenManager __instance)
        {
            try
            {
                UI_MenuScreen s = __instance.CurrentScreen;
                if (s != null) { Log.Write("Menue-Bildschirm: " + s.ScreenName + " (" + __instance.name + ")"); UiReader.ScreenChangedAt = Time.realtimeSinceStartup; }
            }
            catch { }
        }

        private static MethodInfo _setH = AccessTools.PropertySetter(typeof(CombatInput), "HorizontalDir");
        private static MethodInfo _setV = AccessTools.PropertySetter(typeof(CombatInput), "VerticalDir");
        private static MethodInfo _setRun = AccessTools.PropertySetter(typeof(CombatInput), "Run");
        private static MethodInfo _setQuick = AccessTools.PropertySetter(typeof(CombatInput), "Quick");
        private static MethodInfo _setJump = AccessTools.PropertySetter(typeof(CombatInput), "Jump");
        private static MethodInfo _setTaunt = AccessTools.PropertySetter(typeof(CombatInput), "Taunt");
        private static MethodInfo _setRecruit = AccessTools.PropertySetter(typeof(CombatInput), "Recruit");
        private static MethodInfo _setBlock = AccessTools.PropertySetter(typeof(CombatInput), "Block");
        private static readonly object[] _arg = new object[1];
        private static PlayerInput _cachedInput;
        private static RCG.Player _cachedPlayer;

        public static void PlayerInputPost(PlayerInput __instance)
        {
            try
            {
                if (__instance.PlayerID != 0) return;
                if (ModMenu.IsOpen || Freeze.On) return;
                if (GameState.CurrentState != GameStates.Playing || __instance.LockInput) return;
                if (Scene.ChordBusy)
                {
                    // the chord for the scene description uses LB and RB as well: the game must not see them
                    _arg[0] = false;
                    if (_setTaunt != null) _setTaunt.Invoke(__instance, _arg);
                    if (_setRecruit != null) _setRecruit.Invoke(__instance, _arg);
                    if (_setBlock != null) _setBlock.Invoke(__instance, _arg);
                }
                if (__instance != _cachedInput || _cachedPlayer == null)
                {
                    _cachedInput = __instance;
                    _cachedPlayer = __instance.GetComponent<RCG.Player>();
                    if (_cachedPlayer == null) _cachedPlayer = __instance.GetComponentInParent<RCG.Player>();
                }
                RCG.Player p = _cachedPlayer;
                if (p == null) return;
                int rawH = __instance.HorizontalDir, rawV = __instance.VerticalDir;
                // the left stick press starts automatic guiding: no taunt then
                if (Settings.LsWalk && Settings.PadKeys && __instance.Taunt && _setTaunt != null) { _arg[0] = false; _setTaunt.Invoke(__instance, _arg); }
                if (__instance.Quick || __instance.Heavy || __instance.Special) Combat.NotePlayerAttack();
                int h, v;
                if (Navigator.BlockCameDoor(__instance.InteractQuick)) __instance.InteractQuick = false;
                // at people and shops X has to be held; the quick attack it also starts would break the holding
                // (players found that holding block at the same time helps) - so no quick attack there unless an enemy is close
                if (__instance.Quick && __instance.InInteractRange && _setQuick != null && Combat.NearestHostileDist > 3f && Navigator.HoldTargetInRange())
                { _arg[0] = false; _setQuick.Invoke(__instance, _arg); }
                if (Navigator.AutoEnter(rawH, rawV)) __instance.InteractQuick = true;
                if (Navigator.WalkInput(p, rawH, rawV, out h, out v))
                {
                    _arg[0] = h; _setH.Invoke(__instance, _arg);
                    _arg[0] = v; _setV.Invoke(__instance, _arg);
                    if (Navigator.WalkRun && _setRun != null) { _arg[0] = true; _setRun.Invoke(__instance, _arg); }
                    if (Navigator.WalkJump && _setJump != null) { _arg[0] = true; _setJump.Invoke(__instance, _arg); }
                }
                else Navigator.CheckDeadEnd(p, rawH, rawV);
            }
            catch (Exception e) { Log.Error("PlayerInputPost", e); }
        }
    }
}
