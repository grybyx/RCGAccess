using System;
using System.Collections.Generic;
using System.Globalization;

namespace RCGAccess
{
    /// <summary>Szenenbeschreibung im Mod-Menue: Schalter, Einrichtung und die Abfragen vor dem Download.</summary>
    public static partial class ModMenu
    {
        /// <summary>Eintrag, der einen Zustand nennt und beim Ausloesen selbst spricht.</summary>
        private class StateEntry : Entry
        {
            public Func<string> State; public Action Run;
            public override string Value() { return State(); }
            public override void Activate() { Run(); }
            public override bool IsAction { get { return true; } }
        }

        /// <summary>Ebene, auf der die Abfragen begannen; dorthin geht es am Ende zurueck.</summary>
        private static int _flowDepth;

        /// <summary>Vom Hilfsprozess gemeldeter Zustand gilt auch, wenn das Menue danach verworfen wird.</summary>
        public static void SetSceneEnabled(bool on)
        {
            Settings.SceneEnabled = on;
            if (_open && _snapshot != null) _snapshot["SceneEnabled"] = on;
            else Settings.Save();
        }

        private static string[] ScenePadNames
        {
            get
            {
                return L.En ? new string[] { "Off", "Both sticks plus LB and RB, L1 and R1 on PlayStation", "Both sticks plus LT and RT, L2 and R2 on PlayStation" }
                    : new string[] { "Aus", "Beide Sticks und LB und RB, bei PlayStation L1 und R1", "Beide Sticks und LT und RT, bei PlayStation L2 und R2" };
            }
        }

        private static string[] SceneKeyNames
        {
            get
            {
                return L.En ? new string[] { "Shift F11", "Control Shift F5", "Off" } : new string[] { "Umschalt F11", "Strg Umschalt F5", "Aus" };
            }
        }

        private static void BuildScene()
        {
            _root.Add(St(L.T("Szenenbeschreibung auf Abruf", "On Demand Scene Description"),
                L.T("Auf Tastendruck hält das Spiel an, und eine KI auf deinem PC beschreibt das Bild. Mit einer beliebigen Taste geht es weiter. Es geht kein Bild ins Internet, und es kostet nichts. Beim ersten Einschalten wählst du ein KI-Modell, das einmal heruntergeladen wird; alle Mods by Grybyx benutzen es gemeinsam. Die Beschreibung kann falsch sein. Die Tasten: ",
                    "At the press of a key the game pauses and an AI on your PC describes the picture. Any key continues. No picture is sent to the internet, and it costs nothing. When you first turn it on, you choose an AI model that is downloaded once; all mods by Grybyx share it. The description can be wrong. The keys: ") + Scene.KeyText(),
                SceneState, SceneToggle));

            SubMenu m = new SubMenu { Key = "scene", Children = new List<Entry>() };
            m.Title = L.T("Szenenbeschreibung einrichten, Untermenü", "Set up scene description, submenu");
            m.Help = (L.T("KI-Modell, Tasten, Testbild, Updates, Lizenz, Speicherort und Löschen.", "AI model, keys, test picture, updates, license, storage location and deleting."));
            m.Children.Add(St(L.T("KI-Modell", "AI model"),
                L.T("Wechselt das Modell. Fehlt das andere noch, folgen Abfrage, Lizenz und Download; bis dahin bleibt das bisherige aktiv. Die Wahl gilt für alle Mods.",
                    "Changes the model. If the other one is not there yet, a question, the license and the download follow; until then the previous one stays active. The choice applies to all mods."),
                delegate { Scene.Model x = Scene.Find(Scene.Selected); return x == null || !Scene.Ready ? L.T("keins installiert", "none installed") : x.Name; },
                delegate { if (Scene.Installing) AskCancel(); else FromHere(delegate { ChooseModel(); }); }));
            m.Children.Add(Act(L.T("Testbild beschreiben", "Describe the test picture"),
                L.T("Lässt die KI ein einfaches Testbild beschreiben: links ein roter Kreis, rechts ein blaues Quadrat, weißer Hintergrund. So hörst du, ob sie funktioniert und wie lange sie braucht.",
                    "Lets the AI describe a simple test picture: a red circle on the left, a blue square on the right, white background. That way you hear whether it works and how long it takes."),
                delegate { Speech.Say(L.T("Einen Moment.", "One moment."), true); Scene.TestImage(); }));
            m.Children.Add(Ch(L.T("Taste am Controller", "Controller buttons"),
                L.T("Womit du am Controller die Beschreibung startest. Erst beide Sticks drücken, dann die beiden anderen Tasten dazu. Andersherum kann das Spiel eine der Tasten noch bemerken; LB ruft zum Beispiel den Rekruten.",
                    "What starts the description on the controller. Press both sticks first, then add the other two buttons. The other way round, the game may still notice one of them; LB for example calls the recruit."),
                delegate { return new List<string>(ScenePadNames); }, delegate { return Settings.ScenePad; }, delegate(int i) { Settings.ScenePad = i; }));
            m.Children.Add(Ch(L.T("Taste auf der Tastatur", "Keyboard shortcut"),
                L.T("Womit du auf der Tastatur die Beschreibung startest.", "What starts the description on the keyboard."),
                delegate { return new List<string>(SceneKeyNames); }, delegate { return Settings.SceneKey; }, delegate(int i) { Settings.SceneKey = i; }));
            m.Children.Add(Act(L.T("Nach neuer Modellfassung suchen", "Check for a new model version"),
                L.T("Sieht sofort im Modell-Katalog auf GitHub nach: github.com/grybyx/SceneAI. Geladen wird nichts, ohne dich zu fragen.", "Looks in the model catalog on GitHub right away: github.com/grybyx/SceneAI. Nothing is downloaded without asking you."),
                delegate { Speech.Say(L.T("Ich sehe nach.", "Checking."), true); Scene.CheckNow(); }));
            m.Children.Add(Tg(L.T("Automatisch nach Modell-Updates sehen", "Check for model updates automatically"),
                L.T("Sieht bei eingeschalteter Szenenbeschreibung höchstens einmal in 7 Tagen beim Spielstart nach, für alle Mods zusammen. Dabei wird nur die Katalogdatei geladen und nichts über dich gesendet.",
                    "With scene description on, checks at most once every 7 days when the game starts, for all mods together. Only the catalog file is loaded and nothing about you is sent."),
                delegate { return Settings.SceneAutoUpdate; }, delegate(bool b) { Settings.SceneAutoUpdate = b; }));
            m.Children.Add(Act(L.T("Lizenz lesen", "Read the license"),
                L.T("Lizenz des gewählten Modells vorlesen oder im Browser öffnen.", "Have the license of the selected model read aloud or open it in the browser."),
                delegate { FromHere(ShowLicense); }));
            m.Children.Add(Act(L.T("Speicherort und Größe ansagen", "Announce storage location and size"),
                L.T("Sagt, wo die KI-Dateien liegen und wie viel Platz sie brauchen.", "Tells where the AI files are and how much space they take."),
                delegate
                {
                    Scene.Refresh(delegate
                    {
                        Speech.Say(L.F("Ordner: {0}. Belegt: {1}. Frei auf dem Laufwerk: {2}.", "Folder: {0}. Used: {1}. Free on the drive: {2}.", Scene.Root, Scene.Size(Scene.Used), Scene.Size(Scene.Free)), true);
                    });
                }));
            m.Children.Add(Act(L.T("Alte Modellfassungen löschen", "Delete old model versions"),
                L.T("Löscht Fassungen, die durch eine neuere ersetzt sind. Das aktive Modell bleibt.", "Deletes versions that have been replaced by a newer one. The active model stays."),
                delegate { FromHere(AskDeleteOld); }));
            m.Children.Add(Act(L.T("KI-Dateien löschen", "Delete the AI files"),
                L.T("Löscht das KI-Programm und alle Modelle nach einer Rückfrage. Das betrifft alle Mods.", "Deletes the AI program and all models after asking. This affects all mods."),
                delegate { FromHere(AskDeleteAll); }));
            m.Children.Add(BackEntry());
            _root.Add(m);
        }

        private static string SceneState()
        {
            if (Scene.Installing) return L.F("Download läuft, {0} Prozent", "downloading, {0} percent", Scene.Percent);
            return Settings.SceneEnabled ? L.T("an", "on") : L.T("aus", "off");
        }

        // ------------------------------------------------------------------ Abfragen

        /// <summary>Stand vom Hilfsprozess holen und dann von der aktuellen Ebene aus weitermachen.</summary>
        private static void FromHere(Action next)
        {
            Scene.Refresh(delegate
            {
                if (!_open) return;
                _flowDepth = _stack.Count;
                next();
            });
        }

        private static void Dialog(string title, string intro, bool interrupt, List<Entry> items)
        {
            _stack.Add(new KeyValuePair<List<Entry>, int>(_entries, _index));
            _entries = items;
            _index = 0;
            _sample = null;
            Speech.Say(intro, interrupt);
            SpeakEntry(false);
        }

        private static void EndFlow(string text)
        {
            while (_stack.Count > _flowDepth && _stack.Count > 0)
            {
                KeyValuePair<List<Entry>, int> top = _stack[_stack.Count - 1];
                _stack.RemoveAt(_stack.Count - 1);
                _entries = top.Key;
                _index = top.Value;
            }
            if (!string.IsNullOrEmpty(text)) Speech.Say(text, true);
            SpeakEntry(string.IsNullOrEmpty(text));
        }

        private static Entry St(string name, string help, Func<string> value, Action act)
        {
            return new StateEntry { Key = "", Title = name, Help = help, State = value, Run = act };
        }

        private static Entry Ch(string name, string help, Func<List<string>> options, Func<int> get, Action<int> set)
        {
            return new Choice { Key = "", Title = name, Help = help, Options = options, Get = get, Set = set };
        }

        private static Entry Tg(string name, string help, Func<bool> get, Action<bool> set)
        {
            return new Toggle { Key = "", Title = name, Help = help, Get = get, Set = set };
        }

        private static Entry BackEntry() { return new ActionEntry { Key = "m_back", Run = delegate { Back(); } }; }

        private static Entry Act(string name, string help, Action a) { return new ActionEntry { Key = "", Title = name, Help = help, Run = a }; }

        private static string Yes { get { return L.T("Ja", "Yes"); } }
        private static string No { get { return L.T("Nein", "No"); } }

        private static void SceneToggle()
        {
            if (Scene.Installing) { AskCancel(); return; }
            if (Settings.SceneEnabled)
            {
                Settings.SceneEnabled = false;
                Speech.Say(L.T("Szenenbeschreibung auf Abruf: aus", "On Demand Scene Description: off"), true);
                return;
            }
            FromHere(delegate
            {
                if (Scene.Ready)
                {
                    Settings.SceneEnabled = true;
                    Speech.Say(L.T("An. Die KI ist schon installiert und wird mitbenutzt. ", "On. The AI is already installed and will be shared. ") + Scene.KeyText(), true);
                }
                else ChooseModel();
            });
        }

        private static void AskCancel()
        {
            _flowDepth = _stack.Count;
            List<Entry> l = new List<Entry>();
            l.Add(Act(L.T("Weiter laden", "Keep downloading"), null, delegate { EndFlow(L.T("Der Download läuft weiter.", "The download continues.")); }));
            l.Add(Act(L.T("Download abbrechen", "Cancel the download"), L.T("Schon geladene Teile bleiben liegen, beim nächsten Mal geht es dort weiter.", "Parts already downloaded are kept; next time it continues from there."),
                delegate { Scene.Send("cancel"); EndFlow(string.Empty); }));
            Dialog(L.T("Download", "Download"), L.F("Der Download läuft, {0} Prozent. Abbrechen?", "The download is running, {0} percent. Cancel it?", Scene.Percent), true, l);
        }

        private static void ChooseModel()
        {
            List<Entry> l = new List<Entry>();
            foreach (Scene.Model model in Scene.Models)
            {
                Scene.Model m = model;
                string name = m.Desc.TrimEnd('.');
                if (m.Installed) name += Scene.Ready && m.Id == Scene.Selected ? L.T(", schon installiert, aktiv", ", already installed, active") : L.T(", schon installiert", ", already installed");
                l.Add(Act(name, L.F("Quelle: {0}. Braucht beim Beschreiben etwa {1} Arbeitsspeicher. Lizenz: {2}.", "Source: {0}. Needs about {1} of memory while describing. License: {2}.",
                    m.Source, Scene.Size(m.MemoryMb * 1000000L), m.License), delegate { Pick(m); }));
            }
            l.Add(Act(L.T("Abbrechen", "Cancel"), null, delegate { EndFlow(L.T("Abgebrochen.", "Cancelled.")); }));
            Dialog(L.T("KI-Modell wählen", "Choose the AI model"), L.T("Welches KI-Modell soll das Bild beschreiben?", "Which AI model should describe the picture?"), true, l);
        }

        private static void Pick(Scene.Model m)
        {
            if (m.Installed && m.Accepted) { UseInstalled(m); return; }
            if (m.Installed) { AskLicense(m); return; }
            long need = m.Missing + 400000000L;
            if (Scene.Empty && Scene.Free >= 0 && Scene.Free < Math.Max(need, 5000000000L))
            {
                Scene.RequestDrives(Math.Max(need, 5000000000L), delegate(string[] drives) { if (_open) ChooseDrive(m, need, drives); });
                return;
            }
            if (Scene.Free >= 0 && Scene.Free < need)
            {
                EndFlow(L.F("Nicht genug Platz. Gebraucht werden {0}, frei sind {1}.", "Not enough space. {0} are needed, {1} are free.", Scene.Size(need), Scene.Size(Scene.Free)));
                return;
            }
            Confirm(m);
        }

        private static void UseInstalled(Scene.Model m)
        {
            Scene.Send("select|" + m.Id);
            Scene.Refresh(delegate
            {
                if (!_open) return;
                if (!Scene.Ready || Scene.Selected != m.Id) { EndFlow(L.T("Das Modell ließ sich nicht wählen.", "The model could not be selected.")); return; }
                Settings.SceneEnabled = true;
                EndFlow(L.F("{0} ist aktiv. Die KI ist schon installiert und wird mitbenutzt.", "{0} is active. The AI is already installed and will be shared.", m.Name));
            });
        }

        private static void ChooseDrive(Scene.Model m, long need, string[] drives)
        {
            List<Entry> l = new List<Entry>();
            foreach (string entry in drives)
            {
                int semi = entry.LastIndexOf(';');
                if (semi <= 0) continue;
                string name = entry.Substring(0, semi);
                long mb;
                long.TryParse(entry.Substring(semi + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out mb);
                if (Scene.Root.StartsWith(name, StringComparison.OrdinalIgnoreCase)) continue;
                l.Add(Act(L.F("Laufwerk {0}, {1} frei", "Drive {0}, {1} free", name.TrimEnd('\\'), Scene.Size(mb * 1048576L)),
                    L.T("Legt die KI-Dateien für alle Mods auf diesem Laufwerk ab, im Ordner Grybyx, SceneAI.", "Stores the AI files for all mods on this drive, in the folder Grybyx, SceneAI."),
                    delegate
                    {
                        Scene.Send("drive|" + name);
                        Scene.Refresh(delegate { if (_open) Confirm(Scene.Find(m.Id) ?? m); });
                    }));
            }
            bool fits = Scene.Free >= need;
            if (l.Count == 0 && !fits)
            {
                EndFlow(L.F("Nicht genug Platz. Gebraucht werden {0}, frei sind {1}, und kein anderes Laufwerk hat genug.", "Not enough space. {0} are needed, {1} are free, and no other drive has enough.", Scene.Size(need), Scene.Size(Scene.Free)));
                return;
            }
            if (l.Count == 0) { Confirm(m); return; }
            if (fits) l.Add(Act(L.F("Trotzdem den üblichen Ort nehmen, {0} frei", "Use the usual place anyway, {0} free", Scene.Size(Scene.Free)), Scene.Root, delegate { Confirm(m); }));
            l.Add(Act(L.T("Abbrechen", "Cancel"), null, delegate { EndFlow(L.T("Abgebrochen.", "Cancelled.")); }));
            Dialog(L.T("Laufwerk wählen", "Choose a drive"), L.F("Am üblichen Ort sind nur {0} frei. Wohin sollen die KI-Dateien?", "Only {0} are free in the usual place. Where should the AI files go?", Scene.Size(Scene.Free)), true, l);
        }

        private static void Confirm(Scene.Model m)
        {
            List<Entry> l = new List<Entry>();
            l.Add(Act(Yes, null, delegate { if (m.Accepted) StartInstall(m); else AskLicense(m); }));
            l.Add(Act(No, null, delegate { EndFlow(L.T("Nichts geladen.", "Nothing downloaded.")); }));
            Dialog(L.T("Herunterladen", "Download"), L.F("{0} mit dem KI-Programm llama.cpp herunterladen? Noch zu laden: {1}, von huggingface.co und github.com, in den Ordner {2}. Dort sind {3} frei.",
                "Download {0} with the AI program llama.cpp? Still to download: {1}, from huggingface.co and github.com, into the folder {2}. {3} are free there.",
                m.Name, Scene.Size(m.Missing), Scene.Root, Scene.Size(Scene.Free)), true, l);
        }

        private static void AddLicenseReaders(List<Entry> l, Scene.Model m)
        {
            l.Add(Act(L.T("Lizenz vorlesen", "Read the license aloud"), L.T("Liest den vollständigen englischen Lizenztext vor. Strg stoppt.", "Reads the full license text. Control stops."), delegate
            {
                Speech.Say(L.T("Ich hole den Lizenztext.", "Getting the license text."), true);
                Scene.RequestLicense(m.Id, delegate(string text) { if (_open) Speech.ReadEnglish(text); });
            }));
            l.Add(Act(L.T("Lizenz im Browser öffnen", "Open the license in the browser"), null, delegate { OpenUrl(m.LicenseUrl, L.T("die Lizenz", "the license")); }));
        }

        private static void AskLicense(Scene.Model m)
        {
            List<Entry> l = new List<Entry>();
            AddLicenseReaders(l, m);
            l.Add(Act(L.T("Annehmen", "Accept"), L.T("Nimmt die Lizenz für alle Mods an und macht weiter.", "Accepts the license for all mods and continues."), delegate
            {
                Scene.Send("accept|" + m.Id);
                m.Accepted = true;
                if (m.Installed && Scene.UpdateId != m.Id) UseInstalled(m);
                else StartInstall(m);
            }));
            l.Add(Act(L.T("Ablehnen", "Decline"), null, delegate { EndFlow(L.T("Lizenz abgelehnt, nichts geladen.", "License declined, nothing downloaded.")); }));
            Dialog(L.T("Lizenz", "License"), L.F("Lizenz von {0}: {1}. {2}", "License of {0}: {1}. {2}", m.Name, m.License, m.LicenseSummary), true, l);
        }

        private static void StartInstall(Scene.Model m)
        {
            Scene.Install(m.Id);
            EndFlow(L.T("Der Download läuft. Du kannst das Menü schließen und spielen; der Mod meldet sich alle 25 Prozent und wenn alles bereit ist.",
                "The download is running. You can close the menu and play; the mod reports every 25 percent and when everything is ready."));
        }

        private static void ShowLicense()
        {
            Scene.Model m = Scene.Find(Scene.Selected);
            List<Entry> l = new List<Entry>();
            if (m != null) AddLicenseReaders(l, m);
            else
                foreach (Scene.Model x in Scene.Models)
                {
                    Scene.Model y = x;
                    l.Add(Act(L.F("Lizenz von {0} im Browser öffnen", "Open the license of {0} in the browser", y.Name), y.LicenseSummary, delegate { OpenUrl(y.LicenseUrl, L.T("die Lizenz", "the license")); }));
                }
            l.Add(BackEntry());
            Dialog(L.T("Lizenz", "License"), m == null ? L.T("Es ist noch kein Modell gewählt.", "No model has been selected yet.") : L.F("Lizenz von {0}: {1}. {2}", "License of {0}: {1}. {2}", m.Name, m.License, m.LicenseSummary), true, l);
        }

        private static void AskDeleteOld()
        {
            if (Scene.OldSize <= 0) { Speech.Say(L.T("Es gibt keine alten Fassungen.", "There are no old versions."), true); return; }
            List<Entry> l = new List<Entry>();
            l.Add(Act(No, null, delegate { EndFlow(L.T("Nichts gelöscht.", "Nothing deleted.")); }));
            l.Add(Act(Yes, null, delegate { Scene.Send("deleteold"); EndFlow(string.Empty); }));
            Dialog(L.T("Löschen", "Delete"), L.F("Alte Modellfassungen löschen, {0}? Das betrifft alle Mods und lässt sich nicht rückgängig machen.", "Delete old model versions, {0}? This affects all mods and cannot be undone.", Scene.Size(Scene.OldSize)), true, l);
        }

        private static void AskDeleteAll()
        {
            if (Scene.Installing) { Speech.Say(L.T("Es läuft gerade ein Download. Bitte erst abbrechen.", "A download is running. Please cancel it first."), true); return; }
            if (Scene.Used <= 0) { Speech.Say(L.T("Es sind keine KI-Dateien da.", "There are no AI files."), true); return; }
            List<Entry> l = new List<Entry>();
            l.Add(Act(No, null, delegate { EndFlow(L.T("Nichts gelöscht.", "Nothing deleted.")); }));
            l.Add(Act(Yes, null, delegate { Scene.Send("deleteall"); EndFlow(string.Empty); }));
            Dialog(L.T("Löschen", "Delete"), L.F("KI-Programm und alle Modelle löschen, {0}? Das betrifft alle Mods und lässt sich nicht rückgängig machen.", "Delete the AI program and all models, {0}? This affects all mods and cannot be undone.", Scene.Size(Scene.Used)), true, l);
        }

        /// <summary>Neue Modellfassung anbieten. "Nein" gilt fuer diese Fassung dauerhaft.</summary>
        public static void OfferSceneUpdate(bool interrupt)
        {
            Scene.Model m = Scene.UpdateId == null ? null : Scene.Find(Scene.UpdateId);
            if (!_open || m == null || Scene.Installing) return;
            _flowDepth = _stack.Count;
            List<Entry> l = new List<Entry>();
            l.Add(Act(Yes, null, delegate { if (m.Accepted) StartInstall(m); else AskLicense(m); }));
            l.Add(Act(No, L.T("Der Mod fragt nach dieser Fassung nicht wieder.", "The mod will not ask about this version again."), delegate
            {
                Scene.Send("decline|" + m.Id);
                Scene.UpdateId = null;
                EndFlow(L.T("Die bisherige Fassung bleibt.", "The current version stays."));
            }));
            Dialog(L.T("Neue Modellfassung", "New model version"), L.F("Für {0} gibt es eine neue, geprüfte Fassung, {1}. Herunterladen? Die bisherige bleibt, bis die neue getestet ist.",
                "There is a new, tested version of {0}, {1}. Download it? The current one stays until the new one has been tested.", m.Name, Scene.Size(Scene.UpdateBytes)), interrupt, l);
        }
    }
}
