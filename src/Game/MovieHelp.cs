using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace RCGAccess
{
    /// <summary>Audio description: short sentences about what the comic scenes and boss intros show, timed by the video.
    /// The sound of these videos does not run through FMOD, so it is lowered here while the mod speaks.</summary>
    public static class MovieHelp
    {
        // file name part | then lines "second|German|English"
        private static readonly string[][] Movies =
        {
            new[] { "rcg_intro",
                "0.3|Misako: braune Haare, Schuluniform, geballte Faust.|Misako: brown hair, school uniform, clenched fist.",
                "3|Kyoko, blond. Beide machen sich im Bad zurecht.|Kyoko, blonde. Both get ready in the bathroom.",
                "7.5|Sie prügeln sich durch die Schüler.|They fight through a crowd of pupils.",
                "10.5|Im Lokal mit ihren Freunden Kunio und Riki. Streit um die letzte Teigtasche.|In a diner with their boyfriends Kunio and Riki. A quarrel over the last dumpling.",
                "17|Männer zerren die Jungs in einen Lieferwagen und fesseln sie.|Men drag the boys into a van and tie them up.",
                "21.5|Die Mädchen rennen los. Die Bosse: Misuzu, Yamada, Hibari, Abobo, Noize, Hasebe und Mami.|The girls start running. The bosses: Misuzu, Yamada, Hibari, Abobo, Noize, Hasebe and Mami.",
                "28.5|Kampf auf einem Dach bei Sonnenuntergang.|A fight on a rooftop at sunset." },
            new[] { "manga_01",
                "0.3|Schwarz-weißer Comic. Nachsitzen in der Schule.|Black and white comic. Detention at school.",
                "4|Misako hängt gequält über dem Stuhl, Kyoko tippt am Handy.|Misako hangs over her chair in agony, Kyoko is on her phone.",
                "10|Misakos Seele entweicht aus ihrem Mund.|Misako's soul drifts out of her mouth.",
                "22|Kyoko starrt entsetzt aufs Handy.|Kyoko stares at her phone in horror.",
                "26|Das Foto zeigt: Kunio und Riki werden in einen Lieferwagen gestoßen.|The picture shows Kunio and Riki being pushed into a van.",
                "33|Die Mädchen springen auf, Tische fliegen, der Lehrer duckt sich.|The girls jump up, desks fly, the teacher ducks.",
                "39|Misako ballt die Faust, Kyoko steht neben ihr.|Misako clenches her fist, Kyoko stands beside her." },
            new[] { "manga_02",
                "0.5|Rückblick: Der kleine Yamada steht traurig vor einem Umzugswagen.|Flashback: little Yamada stands sadly before a moving van.",
                "9|Er schlägt weinend um sich.|He punches the air, crying.",
                "14|Auf der anderen Straßenseite winkt ein Junge mit Ball: Kunio.|Across the street a boy with a ball waves: Kunio.",
                "22|Yamada lächelt schüchtern.|Yamada smiles shyly.",
                "25|Die beiden spielen jeden Tag zusammen.|The two play together every day.",
                "38|Der Lehrer stellt eine neue Schülerin vor: Hasebe.|The teacher introduces a new pupil: Hasebe.",
                "47|Yamada hat Herzen in den Augen.|Yamada has hearts in his eyes.",
                "52|Er rennt winkend in den Park.|He runs into the park, waving.",
                "61|Dort küsst Hasebe Kunio. Yamadas Herz zerbricht.|There Hasebe kisses Kunio. Yamada's heart breaks.",
                "72|Er sitzt in einem magischen Kreis aus Kerzen.|He sits in a magic circle of candles.",
                "81|Seine Hand brennt violett.|His hand burns purple.",
                "87|Düster grinsend sitzt er in der Klasse, hinter ihm Flammen.|He sits in class with a dark grin, flames behind him." },
            new[] { "manga_03",
                "1|Rückblick: Zwei Mädchen verspotten die kleine Kyoko.|Flashback: two girls mock little Kyoko.",
                "8|Kyoko kauert weinend unter ihrem Ranzen.|Kyoko cowers under her satchel, crying.",
                "17.5|Ein Mädchen mit großer Schleife ballt die Faust: Misako.|A girl with a big bow clenches her fist: Misako.",
                "22|Sie stürmt los und springt zu, Tritt!|She charges and leaps, a flying kick!",
                "28|Die beiden anderen taumeln davon.|The two others stagger off.",
                "35.5|Misako hilft Kyoko auf die Beine.|Misako helps Kyoko to her feet." },
            new[] { "manga_04",
                "1|Rückblick: Der Lehrer stellt die schüchterne Nozomi vor, weißes Haar über einem Auge.|Flashback: the teacher introduces shy Nozomi, white hair over one eye.",
                "11.5|Sie sitzt allein in der Kantine.|She sits alone in the canteen.",
                "17.5|Weinend isst sie ihr Brot.|She eats her sandwich in tears.",
                "20.5|Die kleine Kyoko setzt sich mit ihrem Tablett dazu.|Little Kyoko sits down with her tray.",
                "30|Kyoko beugt sich weit zu ihr vor.|Kyoko leans over to her.",
                "36|Nozomi hat eine Träne im Auge.|Nozomi has a tear in her eye.",
                "41|Kyoko schlägt sich mit der Faust in die Hand und umarmt sie.|Kyoko thumps her fist into her palm and hugs her.",
                "47.5|Wange an Wange strahlen beide. Aus Nozomi wurde Noize.|Cheek to cheek, both beam. Nozomi became Noize." },
            new[] { "manga_05_alt",
                "0.3|Ein doppelter Tritt schleudert Hasebe und Mami durchs Fenster.|A double kick sends Hasebe and Mami through the window.",
                "4|Alle stürzen zwischen Hochhäusern in die Tiefe.|They all fall between skyscrapers.",
                "13.5|Die Mädchen krachen durch ein Dach und liegen in den Trümmern.|The girls crash through a roof and lie in the rubble.",
                "24|Kyoko hält sich die Augen zu.|Kyoko covers her eyes.",
                "27|Vor ihnen: Kunio und Riki in Handtüchern, in einem Badehaus.|In front of them: Kunio and Riki in towels, in a bathhouse.",
                "36|Ein Schild: Nur für Männer.|A sign: men only.",
                "42|Misako schreit den grinsenden Kunio an, Kyoko steht neben dem genervten Riki.|Misako yells at a grinning Kunio, Kyoko stands next to an annoyed Riki.",
                "50|Die Jungs ziehen sich an.|The boys get dressed.",
                "56|Die Mädchen strahlen.|The girls beam.",
                "63.5|Arm in Arm gehen alle vier in die nächtliche Stadt.|Arm in arm, all four walk into the city at night." },
            new[] { "manga_05",
                "0.3|Ein doppelter Tritt schleudert Sabuko durchs Fenster.|A double kick sends Sabuko through the window.",
                "4|Alle stürzen zwischen Hochhäusern in die Tiefe.|They all fall between skyscrapers.",
                "13.5|Die Mädchen krachen durch ein Dach und liegen in den Trümmern.|The girls crash through a roof and lie in the rubble.",
                "24|Kyoko hält sich die Augen zu.|Kyoko covers her eyes.",
                "27|Vor ihnen: Kunio und Riki in Handtüchern, in einem Badehaus.|In front of them: Kunio and Riki in towels, in a bathhouse.",
                "36|Ein Schild: Nur für Männer.|A sign: men only.",
                "42|Misako schreit den grinsenden Kunio an, Kyoko steht neben dem genervten Riki.|Misako yells at a grinning Kunio, Kyoko stands next to an annoyed Riki.",
                "50|Die Jungs ziehen sich an und reden über die Mädchen hinweg.|The boys get dressed and talk over the girls' heads.",
                "57|Die Mädchen kochen vor Wut.|The girls are boiling with rage.",
                "63.5|Beide schlagen nach oben. Im Dach klafft ein Loch, die Jungs fliegen davon.|Both punch upwards. A hole in the roof, the boys fly off." },
            new[] { "sex_ed",
                "1|Alter Schwarz-Weiß-Lehrfilm: Eine Familie beim Abendessen, der Junge rutscht unruhig hin und her und kratzt sich.|Old black and white educational film: a family at dinner, the boy squirms and scratches himself." },
            new[] { "bossintros_misuzu", "0.3|Die Wand birst, Misuzu bricht durch: ein riesiges, rothaariges Mädchen. Sie grinst.|The wall bursts, Misuzu breaks through: a giant red-haired girl. She grins." },
            new[] { "bossintros_yamada", "0.3|Auf dem Dach: Yamada, umgeben von violetter Energie. Er kreuzt die Hände.|On the roof: Yamada, surrounded by purple energy. He crosses his hands." },
            new[] { "bossintros_hibari", "0.3|Gefesselte Puppen in einer Nähstube. Hibari schwebt im dunklen Kimono herab, Nadeln an Fäden um sich.|Tied-up dolls in a sewing room. Hibari floats down in a dark kimono, needles on threads around her." },
            new[] { "bossintros_abobo", "0.3|Ein kahler Riese mit Ketten fällt von oben herab: Abobo.|A bald giant with chains drops down from above: Abobo." },
            new[] { "bossintros_noize", "0.3|Eine Konzertbühne. Noize: grüne Mähne, eine Gitarre in Form einer Axt. Hoher Tritt, dann schlägt sie die Gitarre auf den Boden.|A concert stage. Noize: green mane, a guitar shaped like an axe. A high kick, then she smashes the guitar." },
            new[] { "bossintros_sabuko", "0.3|Ein Chefsessel dreht sich: Sabuko. Sie zieht ihr Schwert und spaltet den Schreibtisch.|An executive chair turns: Sabuko. She draws her sword and slices the desk." },
            new[] { "bossintros_hasebe", "0.3|Herzen. Hasebe und Mami posieren Hand in Hand und gehen in Tanzpose.|Hearts. Hasebe and Mami pose hand in hand, then strike a dance pose." },
        };

        private static VideoPlayer _vp;
        private static string _url = "";
        private static string[] _script;
        private static int _next;
        private static float _scanAt;
        private static double _lastTime;
        private static AudioSource _src;
        private static float _base = -1f, _applied = -1f;

        public static void Update()
        {
            float now = Time.realtimeSinceStartup;
            if (_vp == null && now >= _scanAt)
            {
                _scanAt = now + 0.2f;
                if (!Settings.MovieDescriptions && !Settings.DuckSpeech) return;
                foreach (VideoPlayer v in UnityEngine.Object.FindObjectsOfType<VideoPlayer>())
                    if (v.isPlaying && !string.IsNullOrEmpty(v.url)) { _vp = v; _url = ""; break; }
            }
            if (_vp == null) return;
            try
            {
                if (!_vp.isPlaying)
                {
                    RestoreVolume();
                    _vp = null;
                    return;
                }
                if (_vp.url != _url) Begin();
                Duck();
                if (_script == null || !Settings.MovieDescriptions) return;
                double t = _vp.time;
                if (t + 1.0 < _lastTime) _next = 1; // started again
                _lastTime = t;
                while (_next < _script.Length)
                {
                    string[] p = _script[_next].Split('|');
                    float at = float.Parse(p[0], System.Globalization.CultureInfo.InvariantCulture);
                    if (t < at) break;
                    _next++;
                    if (t - at > 4.0) continue; // too late, the picture is over
                    Speech.Say(p[Loc.IsGerman ? 1 : 2], false);
                }
            }
            catch (Exception e) { Log.Error("MovieHelp", e); _vp = null; }
        }

        private static void Begin()
        {
            _url = _vp.url;
            _script = null; _next = 1; _lastTime = 0;
            string n = _url.ToLowerInvariant();
            foreach (string[] m in Movies) if (n.Contains(m[0])) { _script = m; break; }
            _src = null; _base = -1f; _applied = -1f;
            try { if (_vp.audioTrackCount > 0) _src = _vp.GetTargetAudioSource(0); } catch { }
            Log.Write("Video: " + _url.Substring(Mathf.Max(_url.LastIndexOf('/'), _url.LastIndexOf('\\')) + 1) + (_script != null ? ", " + (_script.Length - 1) + " Beschreibungen" : ", keine Beschreibung"));
        }

        /// <summary>Same lowering as for the game sound; the game's own volume stays the base.</summary>
        private static void Duck()
        {
            if (_src == null) return;
            if (_applied < 0f || Mathf.Abs(_src.volume - _applied) > 0.002f) _base = _src.volume;
            float v = _base * Speech.Duck;
            if (Mathf.Abs(_src.volume - v) > 0.002f) _src.volume = v;
            _applied = _src.volume;
        }

        private static void RestoreVolume()
        {
            try { if (_src != null && _base >= 0f) _src.volume = _base; } catch { }
            _src = null; _applied = _base = -1f;
        }
    }
}
