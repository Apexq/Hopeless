using Hopeless.AI;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Player;
using Hopeless.UI;
using Hopeless.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static Hopeless.EditorTools.EditorUtil;

namespace Hopeless.EditorTools
{
    /// <summary>Builds the uGUI canvases: in-game HUD + menus, and the main menu.</summary>
    public static class UIFactory
    {
        static Font font;
        static GameAssets assets;

        static readonly Color Panel = new Color(0.03f, 0.03f, 0.06f, 0.86f);
        static readonly Color TextColor = new Color(0.93f, 0.9f, 0.85f);
        static readonly Color Accent = new Color(1f, 0.84f, 0.45f);
        static readonly Color Dim = new Color(0.65f, 0.63f, 0.7f);

        /// <summary>Scene objects the UI needs (in), and UI parts other builders need back (out).</summary>
        public class GameRefs
        {
            public HopeSystem Hope;
            public CollectionTracker Collection;
            public LevelClock Clock;
            public PlayerFlare Flare;
            public PlayerAttack Attack;
            public PlayerMotor Motor;
            public PlayerStatusEffects Status;
            public PlayerInteractor Interactor;
            public CheckpointTracker Checkpoints;
            public GameStateManager GameState;
            public DespairWave Wave;
            public DespairWhispers Whispers;
            public PlayerInputReader Input;
            public Camera Camera;

            // filled in by BuildGameUI
            public StoryCardUI StoryCard;
            public Image ScreenFlash;
            public GameObject[] DreamHiddenHud;
            public SpeechBubble AlihanBubble;
            public SpeechBubble EceBubble;
            public SpeechBubble NpcBubble;
            public SoundWords SoundWords;
        }

        static void Init(GameAssets a)
        {
            assets = a;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        // =====================================================================
        // In-game
        // =====================================================================

        public static HintPanel BuildGameUI(GameAssets a, GameRefs r, LevelDefinition def)
        {
            Init(a);
            Canvas canvas = NewCanvas("UI");
            NewEventSystem();

            // ---------- HUD ----------
            RectTransform hud = Stretch(NewRect("HUD", canvas.transform));

            // whispered words (first child, so every other HUD element is drawn over them)
            RectTransform whisperRoot = Stretch(NewRect("Whispers", hud));
            var whisperLabels = new Text[8];   // enough for the chorus at the end of the nightmare
            for (int i = 0; i < whisperLabels.Length; i++)
            {
                whisperLabels[i] = NewText(whisperRoot, "Whisper " + i, "", 30, TextAnchor.MiddleCenter, Color.clear, FontStyle.Italic);
                Place(whisperLabels[i].rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(640, 60));
            }
            var whisperText = whisperRoot.gameObject.AddComponent<WhisperTextUI>();
            Set(whisperText, "source", r.Whispers);
            Set(whisperText, "labels", whisperLabels);

            // Speech bubbles for the opening nightmare: Alihan's own words, and Ece's.
            r.AlihanBubble = BuildSpeechBubble(hud, r.Camera, "Alihan", new Color(0.96f, 0.94f, 0.88f, 0.96f), new Color(0.1f, 0.1f, 0.14f));
            r.EceBubble = BuildSpeechBubble(hud, r.Camera, "Ece", new Color(1f, 0.84f, 0.84f, 0.96f), new Color(0.32f, 0.08f, 0.12f));

            // One bubble shared by the people Alihan meets: only one of them talks at a time.
            r.NpcBubble = BuildSpeechBubble(hud, r.Camera, "People", new Color(0.97f, 0.93f, 0.82f, 0.97f), new Color(0.14f, 0.11f, 0.1f), 24);

            BuildAIDebugView(a, r, hud);

            RectTransform hopeGroup = NewRect("Hope", hud);
            Place(hopeGroup, new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -34), new Vector2(380, 90));
            Text hopeLabel = NewText(hopeGroup, "Label", "ALİHAN", 22, TextAnchor.UpperLeft, Accent);
            Place(hopeLabel.rectTransform, new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, new Vector2(380, 30));
            Image barBg = NewImage(hopeGroup, "Bar", new Color(0f, 0f, 0f, 0.65f), a.S("ui_white"));
            Place(barBg.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -32), new Vector2(360, 20));
            Image barFill = NewImage(barBg.rectTransform, "Fill", Accent, a.S("ui_white"));
            Stretch(barFill.rectTransform, 3);
            barFill.type = Image.Type.Filled;
            barFill.fillMethod = Image.FillMethod.Horizontal;
            Text memories = NewText(hopeGroup, "Memories", "", 22, TextAnchor.UpperLeft, TextColor);
            Place(memories.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -58), new Vector2(380, 30));
            Text heavy = NewText(hopeGroup, "Heavy", "AĞIRLAŞTIN - bir kara düşünce çarptı", 20, TextAnchor.UpperLeft, new Color(0.7f, 0.55f, 1f));
            Place(heavy.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -86), new Vector2(500, 30));

            Text clock = NewText(hud, "Clock", "03:00", 46, TextAnchor.UpperRight, TextColor);
            Place(clock.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -26), new Vector2(300, 60));
            Text clockHint = NewText(hud, "Clock Hint", "sabaha kalan", 18, TextAnchor.UpperRight, Dim);
            Place(clockHint.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -84), new Vector2(300, 30));

            Image flareBg = NewImage(hud, "Flare", new Color(0f, 0f, 0f, 0.6f), a.S("ui_circle"));
            Place(flareBg.rectTransform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(50, 40), new Vector2(64, 64), new Vector2(0, 0));
            Image flareFill = NewImage(flareBg.rectTransform, "Fill", Accent, a.S("ui_circle"));
            Stretch(flareFill.rectTransform, 6);
            flareFill.type = Image.Type.Filled;
            flareFill.fillMethod = Image.FillMethod.Radial360;
            Text flareLabel = NewText(hud, "Flare Label", "[F / Sağ tık] Selektör", 20, TextAnchor.MiddleLeft, TextColor);
            Place(flareLabel.rectTransform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(126, 56), new Vector2(320, 32), new Vector2(0, 0));

            // the dash: same kind of circle, above the Selektör
            Image dashBg = NewImage(hud, "Dash", new Color(0f, 0f, 0f, 0.6f), a.S("ui_circle"));
            Place(dashBg.rectTransform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(50, 116), new Vector2(64, 64), new Vector2(0, 0));
            Image dashFill = NewImage(dashBg.rectTransform, "Fill", new Color(0.55f, 0.8f, 1f), a.S("ui_circle"));
            Stretch(dashFill.rectTransform, 6);
            dashFill.type = Image.Type.Filled;
            dashFill.fillMethod = Image.FillMethod.Radial360;
            Text dashLabel = NewText(hud, "Dash Label", "[Space] Atıl", 20, TextAnchor.MiddleLeft, TextColor);
            Place(dashLabel.rectTransform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(126, 132), new Vector2(320, 32), new Vector2(0, 0));

            // the lamp swing, on top
            Image attackBg = NewImage(hud, "Attack", new Color(0f, 0f, 0f, 0.6f), a.S("ui_circle"));
            Place(attackBg.rectTransform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(50, 192), new Vector2(64, 64), new Vector2(0, 0));
            Image attackFill = NewImage(attackBg.rectTransform, "Fill", new Color(1f, 0.6f, 0.3f), a.S("ui_circle"));
            Stretch(attackFill.rectTransform, 6);
            attackFill.type = Image.Type.Filled;
            attackFill.fillMethod = Image.FillMethod.Radial360;
            Text attackLabel = NewText(hud, "Attack Label", "[Sol tık / J] Fener darbesi", 20, TextAnchor.MiddleLeft, TextColor);
            Place(attackLabel.rectTransform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(126, 208), new Vector2(320, 32), new Vector2(0, 0));

            Text toast = NewText(hud, "Toast", "", 24, TextAnchor.MiddleCenter, Accent);
            Place(toast.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 190), new Vector2(1200, 40));

            BuildHeldWarning(a, r, hud);
            BuildWaveWarning(a, r, hud);
            r.SoundWords = BuildSoundWords(r, hud);

            // story popup
            RectTransform storyRoot = NewRect("Story", hud);
            Place(storyRoot, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(1300, 110));
            Image storyBg = NewImage(storyRoot, "Background", new Color(0f, 0f, 0f, 0.55f), a.S("ui_white"));
            Stretch(storyBg.rectTransform);
            Text storyText = NewText(storyRoot, "Text", "", 28, TextAnchor.MiddleCenter, TextColor, FontStyle.Italic);
            Stretch(storyText.rectTransform, 16);
            var storyGroup = storyRoot.gameObject.AddComponent<CanvasGroup>();
            storyGroup.blocksRaycasts = false;
            var story = storyRoot.gameObject.AddComponent<StoryPopup>();
            Set(story, "source", r.Collection);
            Set(story, "group", storyGroup);
            Set(story, "label", storyText);

            // hint panel
            RectTransform hintHolder = NewRect("Hints", hud);
            Stretch(hintHolder);
            Image hintBg = NewImage(hintHolder, "Hint", new Color(0.02f, 0.02f, 0.05f, 0.8f), a.S("ui_white"));
            Place(hintBg.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 100), new Vector2(1250, 64));
            Text hintText = NewText(hintBg.rectTransform, "Text", "", 25, TextAnchor.MiddleCenter, TextColor);
            Stretch(hintText.rectTransform, 10);
            var hint = hintHolder.gameObject.AddComponent<HintPanel>();
            Set(hint, "root", hintBg.gameObject);
            Set(hint, "label", hintText);

            // interaction prompt
            RectTransform promptHolder = NewRect("Prompt", hud);
            Stretch(promptHolder);
            Image promptBg = NewImage(promptHolder, "Box", new Color(0f, 0f, 0f, 0.75f), a.S("ui_white"));
            promptBg.rectTransform.sizeDelta = new Vector2(460, 40);
            promptBg.rectTransform.pivot = new Vector2(0.5f, 0f);
            Text promptText = NewText(promptBg.rectTransform, "Text", "", 21, TextAnchor.MiddleCenter, Accent);
            Stretch(promptText.rectTransform, 4);
            var prompt = promptHolder.gameObject.AddComponent<InteractionPromptUI>();
            Set(prompt, "interactor", r.Interactor);
            Set(prompt, "root", promptBg.rectTransform);
            Set(prompt, "box", promptBg);
            Set(prompt, "label", promptText);

            var hudController = hud.gameObject.AddComponent<HUDController>();
            Set(hudController, "hope", r.Hope);
            Set(hudController, "collection", r.Collection);
            Set(hudController, "clock", r.Clock);
            Set(hudController, "flare", r.Flare);
            Set(hudController, "status", r.Status);
            Set(hudController, "checkpoints", r.Checkpoints);
            Set(hudController, "hopeFill", barFill);
            Set(hudController, "hopeLabel", hopeLabel);
            Set(hudController, "memoriesText", memories);
            Set(hudController, "clockText", clock);
            Set(hudController, "flareCooldownFill", flareFill);
            Set(hudController, "motor", r.Motor);
            Set(hudController, "dashCooldownFill", dashFill);
            Set(hudController, "attack", r.Attack);
            Set(hudController, "attackCooldownFill", attackFill);
            Set(hudController, "heavyIndicator", heavy.gameObject);
            Set(hudController, "toastText", toast);

            // ---------- menus ----------
            SettingsPanel settings = BuildSettings(canvas.transform);

            UIPanel pause = MenuPanel(canvas.transform, "Pause Menu", "Duraklatıldı", null, out RectTransform pauseList);
            Button resume = NewButton(pauseList, "Devam et");
            Button pauseSettings = NewButton(pauseList, "Ayarlar");
            Button pauseRestart = NewButton(pauseList, "Bölümü yeniden başlat");
            Button pauseMenu = NewButton(pauseList, "Ana menü");
            Set(pause, "firstSelected", resume);

            UIPanel rest = MenuPanel(canvas.transform, "Rest Screen", "Biraz dinlen.",
                "Işığın söndü, Alihan. Bu da geçecek.\nNefes al... ve son yaktığın lambadan devam et.", out RectTransform restList);
            Button cont = NewButton(restList, "Son lambadan devam et");
            Button restRestart = NewButton(restList, "Bölümü yeniden başlat");
            Button restMenu = NewButton(restList, "Ana menü");
            Set(rest, "firstSelected", cont);

            UIPanel victory = BuildVictory(a, canvas.transform, out RectTransform victoryList);
            Button victoryMenu = NewButton(victoryList, "Ana menü");
            Set(victory, "firstSelected", victoryMenu);

            var menus = canvas.gameObject.AddComponent<GameMenusUI>();
            Set(menus, "gameState", r.GameState);
            Set(menus, "pausePanel", pause);
            Set(menus, "resumeButton", resume);
            Set(menus, "pauseSettingsButton", pauseSettings);
            Set(menus, "pauseRestartButton", pauseRestart);
            Set(menus, "pauseMenuButton", pauseMenu);
            Set(menus, "restPanel", rest);
            Set(menus, "continueButton", cont);
            Set(menus, "restRestartButton", restRestart);
            Set(menus, "restMenuButton", restMenu);
            Set(menus, "victoryPanel", victory);
            Set(menus, "victoryMenuButton", victoryMenu);
            Set(menus, "settings", settings);
            Set(menus, "hudRoot", hud.gameObject);

            r.StoryCard = BuildStoryCard(canvas.transform, r.GameState, def);
            r.DreamHiddenHud = new[] { hopeGroup.gameObject, clock.gameObject, clockHint.gameObject, flareBg.gameObject, flareLabel.gameObject, dashBg.gameObject, dashLabel.gameObject,
                                    attackBg.gameObject, attackLabel.gameObject };

            // Full-screen colour for the nightmare's fade in and white flash. Last child: above everything.
            r.ScreenFlash = NewImage(canvas.transform, "Screen Flash", Color.clear, a.S("ui_white"));
            Stretch(r.ScreenFlash.rectTransform);
            r.ScreenFlash.raycastTarget = false;
            return hint;
        }

        /// <summary>F1 AI view: labels follow the enemies; a legend explains the colours.</summary>
        static void BuildAIDebugView(GameAssets a, GameRefs r, RectTransform hud)
        {
            RectTransform root = Stretch(NewRect("AI Debug View", hud));
            RectTransform labels = Stretch(NewRect("Labels", root));

            Image legendBg = NewImage(root, "Legend", new Color(0f, 0f, 0f, 0.7f), a.S("ui_white"));
            Place(legendBg.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -120), new Vector2(470, 252), new Vector2(1, 1));
            Text legendText = NewText(legendBg.rectTransform, "Text",
                "<b>AI GÖRÜNÜMÜ</b>  [F1]\n" +
                "<color=#59ff73>yeşil</color> devriye   <color=#ffd933>sarı</color> şüphelen\n" +
                "<color=#ff4040>kırmızı</color> av   <color=#66b3ff>mavi</color> kaç\n" +
                "koni: görüş   çizgi: A* yolu\n" +
                "gri ışın: duvar görüşü kesiyor\n" +
                "halka: ses   küçük kare: son görülen yer\n" +
                "bar: farkındalık (dolunca av başlar)\n" +
                "3/3: gölgenin canı\n" +
                "<color=#59f2e6>turkuaz</color> dostlar: gölgeyi fark etme alanı", 19, TextAnchor.UpperLeft, TextColor);
            Stretch(legendText.rectTransform, 12);

            var view = root.gameObject.AddComponent<AIDebugView>();
            Set(view, "input", r.Input);
            Set(view, "player", r.Hope.transform);
            Set(view, "targetCamera", r.Camera);
            Set(view, "lineMaterial", a.DebugLineMaterial);
            Set(view, "labelRoot", labels);
            Set(view, "legend", legendBg.gameObject);
            Set(view, "font", font);
            Set(view, "barSprite", a.S("ui_white"));
        }

        /// <summary>Full-screen chapter pages. Added last, so it covers everything else.</summary>
        static StoryCardUI BuildStoryCard(Transform canvas, GameStateManager gameState, LevelDefinition def)
        {
            UIPanel panel = MenuPanel(canvas, "Story Card", def.ChapterTitle, null, out RectTransform column, new Color(0.01f, 0.01f, 0.025f, 1f));
            panel.GetComponent<Image>().raycastTarget = true;
            Text page = NewText(column, "Page", "", 32, TextAnchor.MiddleCenter, TextColor);
            page.rectTransform.sizeDelta = new Vector2(1250, 330);
            page.lineSpacing = 1.25f;
            Button next = NewButton(column, "Devam  (Enter)");
            Set(panel, "firstSelected", next);

            var card = panel.gameObject.AddComponent<StoryCardUI>();
            Set(card, "gameState", gameState);
            Set(card, "titleText", column.Find("Title").GetComponent<Text>());
            Set(card, "pageText", page);
            Set(card, "nextButton", next);
            Set(card, "chapterTitle", def.ChapterTitle);
            Set(card, "introPages", def.IntroPages);
            Set(card, "outroPages", def.OutroPages);
            return card;
        }

        // =====================================================================
        // Main menu
        // =====================================================================

        /// <summary>The despair wave in words, top middle: title, what to do, and a bar that runs out.</summary>
        static void BuildWaveWarning(GameAssets a, GameRefs r, RectTransform hud)
        {
            Image box = NewImage(hud, "Wave Warning", new Color(0.06f, 0f, 0.03f, 0.88f), a.S("ui_white"));
            Place(box.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(860, 104));
            var group = box.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.alpha = 0f;
            Text title = NewText(box.rectTransform, "Title", "", 38, TextAnchor.MiddleCenter, TextColor, FontStyle.Bold);
            Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(840, 48));
            Text what = NewText(box.rectTransform, "What", "", 25, TextAnchor.MiddleCenter, TextColor);
            Place(what.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -54), new Vector2(840, 32));
            Image bar = NewImage(box.rectTransform, "Bar", Color.white, a.S("ui_white"));
            Place(bar.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(840, 8));
            bar.type = Image.Type.Filled;
            bar.fillMethod = Image.FillMethod.Horizontal;
            var warning = box.gameObject.AddComponent<WaveWarningUI>();
            Set(warning, "wave", r.Wave);
            Set(warning, "group", group);
            Set(warning, "title", title);
            Set(warning, "what", what);
            Set(warning, "bar", bar);
        }

        /// <summary>A few labels for sounds written into the world ("TAK!").</summary>
        static SoundWords BuildSoundWords(GameRefs r, RectTransform hud)
        {
            RectTransform root = Stretch(NewRect("Sound Words", hud));
            var labels = new Text[8];
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i] = NewText(root, "Word " + i, "", 38, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
                Place(labels[i].rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260, 60), new Vector2(0.5f, 0.5f));
                var outline = labels[i].gameObject.AddComponent<Outline>();   // readable on a bright wall
                outline.effectColor = new Color(0.2f, 0.08f, 0.02f, 0.95f);
                outline.effectDistance = new Vector2(2.5f, -2.5f);
            }
            var words = root.gameObject.AddComponent<SoundWords>();
            Set(words, "labels", labels);
            Set(words, "worldCamera", r.Camera);
            return words;
        }

        /// <summary>"A whisper is holding you": red screen edges and how to get free, just under Alihan.</summary>
        static void BuildHeldWarning(GameAssets a, GameRefs r, RectTransform hud)
        {
            RectTransform holder = Stretch(NewRect("Held Warning", hud));
            var group = holder.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.alpha = 0f;
            Image edges = NewImage(holder, "Edges", new Color(0.85f, 0.05f, 0.16f, 0.9f), a.S("ui_soft_edge"));
            Stretch(edges.rectTransform);
            Image box = NewImage(holder, "Box", new Color(0.12f, 0f, 0.03f, 0.88f), a.S("ui_white"));
            Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -170), new Vector2(640, 104));
            Text title = NewText(box.rectTransform, "Title", "FISILTI SANA SARILDI!", 36, TextAnchor.MiddleCenter, new Color(1f, 0.42f, 0.42f), FontStyle.Bold);
            Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(620, 46));
            Text how = NewText(box.rectTransform, "How", "[Space / A] Atıl   ya da   [Sol tık / X] Vur", 26, TextAnchor.MiddleCenter, TextColor);
            Place(how.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(620, 38));
            var warning = holder.gameObject.AddComponent<HeldWarningUI>();
            Set(warning, "status", r.Status);
            Set(warning, "group", group);
            Set(warning, "edges", edges);
        }

        public static void BuildMainMenu(GameAssets a, string firstLevel)
        {
            Init(a);
            Canvas canvas = NewCanvas("UI");
            NewEventSystem();

            SettingsPanel settings = BuildSettings(canvas.transform);

            UIPanel main = MenuPanel(canvas.transform, "Main Menu", "SABAH OLACAK", "Alihan'ın en uzun gecesi", out RectTransform list,
                new Color(0f, 0f, 0f, 0.35f));
            Button continueGame = NewButton(list, "Devam et");
            Button start = NewButton(list, "Yeni oyun");
            Button settingsButton = NewButton(list, "Ayarlar");
            Button controls = NewButton(list, "Kontroller");
            Button quit = NewButton(list, "Çıkış");
            Set(main, "firstSelected", start);

            UIPanel controlsPanel = MenuPanel(canvas.transform, "Controls", "Kontroller",
                "Yürü:  WASD / Yön tuşları / Sol çubuk\n" +
                "Atıl (dash):  Space / A tuşu\n" +
                "Fener darbesi (gölgelere hasar verir):  Sol tık / J / X tuşu\n" +
                "Selektör (ışık patlaması):  F / Sağ tık / RB\n" +
                "Işığını kıs (gizlen):  Sol Shift basılı / LT\n" +
                "Etkileşim (lamba, kapı, konuşma):  E / Y tuşu\n" +
                "Duraklat:  Esc / P / Start\n" +
                "AI görünümü (düşmanların ne düşündüğü):  F1 / Select\n\n" +
                "Alihan'ın umudu hem canı hem ışığı ve durmadan azalır.\n" +
                "Azaldıkça gördüğün çember daralır ve fısıltılar yükselir.\n" +
                "Kırmızı halka: gölge saldırmak üzere. Yana kaç ya da önce sen vur.\n" +
                "Umutsuzluk dalgası gelince yanan bir lambaya sığın.", out RectTransform controlsList);
            Button controlsBack = NewButton(controlsList, "Geri");
            Set(controlsPanel, "firstSelected", controlsBack);

            var menu = canvas.gameObject.AddComponent<MainMenuUI>();
            Set(menu, "firstLevelScene", firstLevel);
            Set(menu, "mainPanel", main);
            Set(menu, "continueButton", continueGame);
            Set(menu, "startButton", start);
            Set(menu, "settingsButton", settingsButton);
            Set(menu, "controlsButton", controls);
            Set(menu, "quitButton", quit);
            Set(menu, "settings", settings);
            Set(menu, "controlsPanel", controlsPanel);
            Set(menu, "controlsBackButton", controlsBack);
        }

        // =====================================================================
        // Building blocks
        // =====================================================================

        static SettingsPanel BuildSettings(Transform canvas)
        {
            UIPanel panel = MenuPanel(canvas, "Settings", "Ayarlar", null, out RectTransform list);
            Slider music = LabeledSlider(list, "Müzik");
            Slider sfx = LabeledSlider(list, "Efektler");
            Button back = NewButton(list, "Geri");
            Set(panel, "firstSelected", music);

            var settings = panel.gameObject.AddComponent<SettingsPanel>();
            Set(settings, "musicSlider", music);
            Set(settings, "sfxSlider", sfx);
            Set(settings, "backButton", back);
            return settings;
        }

        /// <summary>
        /// The last screen: the morning photo of Alihan, Ece and Kuzgun fills the screen, and the words
        /// are written over the sky. The photo keeps its 16:9 shape on any screen (it is cut, never squashed).
        /// </summary>
        static UIPanel BuildVictory(GameAssets a, Transform canvas, out RectTransform buttons)
        {
            Image root = NewImage(canvas, "Victory Screen", Color.black, null);
            Stretch(root.rectTransform);
            root.gameObject.AddComponent<CanvasGroup>();
            var panel = root.gameObject.AddComponent<UIPanel>();

            Image photo = NewImage(root.rectTransform, "Morning Photo", Color.white, a.S("morning_photo"));
            Place(photo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 1080), new Vector2(0.5f, 0.5f));
            var fit = photo.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 240f / 135f;

            Text title = NewText(root.rectTransform, "Title", "Sabah oldu.", 84, TextAnchor.MiddleCenter, new Color(1f, 0.95f, 0.84f), FontStyle.Bold);
            Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(1600, 110), new Vector2(0.5f, 1f));
            title.GetComponent<Shadow>().effectDistance = new Vector2(3, -3);

            Image shade = NewImage(root.rectTransform, "Text Shade", new Color(0.1f, 0.05f, 0.16f, 0.42f), null);
            Place(shade.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -170), new Vector2(1320, 230), new Vector2(0.5f, 1f));
            Text body = NewText(shade.rectTransform, "Body", LevelDefinitions.VictoryText, 30, TextAnchor.MiddleCenter, new Color(1f, 0.97f, 0.92f));
            Stretch(body.rectTransform, 18f);

            // like the date stamp of an old film camera
            Text stamp = NewText(root.rectTransform, "Time Stamp", "06:12", 40, TextAnchor.LowerRight, new Color(1f, 0.55f, 0.2f), FontStyle.Bold);
            Place(stamp.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-50, 36), new Vector2(300, 60), new Vector2(1f, 0f));

            buttons = NewRect("Buttons", root.rectTransform);
            Place(buttons, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 40), new Vector2(520, 62), new Vector2(0.5f, 0f));
            return panel;
        }

        static UIPanel MenuPanel(Transform canvas, string name, string title, string body, out RectTransform list, Color? overlay = null)
        {
            Image bg = NewImage(canvas, name, overlay ?? Panel, null);
            Stretch(bg.rectTransform);
            bg.gameObject.AddComponent<CanvasGroup>();
            var panel = bg.gameObject.AddComponent<UIPanel>();

            RectTransform column = NewRect("Column", bg.rectTransform);
            Place(column, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 900));
            var layout = column.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 14;
            layout.childControlHeight = false;
            layout.childControlWidth = false;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;

            Text titleText = NewText(column, "Title", title, 64, TextAnchor.MiddleCenter, Accent, FontStyle.Bold);
            titleText.rectTransform.sizeDelta = new Vector2(900, 90);
            if (!string.IsNullOrEmpty(body))
            {
                Text bodyText = NewText(column, "Body", body, 26, TextAnchor.MiddleCenter, TextColor);
                int lines = body.Split('\n').Length;
                bodyText.rectTransform.sizeDelta = new Vector2(900, 36 * lines + 30);
            }
            list = column;
            return panel;
        }

        static Canvas NewCanvas(string name)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        static void NewEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            var module = go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        /// <summary>A rounded box with dark text, kept above someone's head by SpeechBubble.</summary>
        static SpeechBubble BuildSpeechBubble(Transform hud, Camera worldCamera, string who, Color background, Color textColor, int fontSize = 28)
        {
            RectTransform root = Stretch(NewRect("Speech Bubble - " + who, hud));
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;

            Image box = NewImage(root, "Box", background, AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"));
            box.type = Image.Type.Sliced;
            Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200, 50), new Vector2(0.5f, 0f));

            Text label = NewText(box.transform, "Text", "", fontSize, TextAnchor.MiddleCenter, textColor, FontStyle.Bold);
            Object.DestroyImmediate(label.GetComponent<Shadow>());   // dark text on a light box needs no shadow
            Stretch(label.rectTransform, 0f);
            label.rectTransform.offsetMin = new Vector2(14, 8);
            label.rectTransform.offsetMax = new Vector2(-14, -8);

            var bubble = root.gameObject.AddComponent<SpeechBubble>();
            Set(bubble, "box", box.rectTransform);
            Set(bubble, "label", label);
            Set(bubble, "group", group);
            Set(bubble, "worldCamera", worldCamera);
            return bubble;
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.layer = LayerMask.NameToLayer("UI");
            return (RectTransform)go.transform;
        }

        static RectTransform Stretch(RectTransform rt, float inset = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
            return rt;
        }

        static void Place(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, Vector2? pivot = null)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot ?? anchorMin;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
        }

        static Text NewText(Transform parent, string name, string text, int size, TextAnchor align, Color color, FontStyle style = FontStyle.Normal)
        {
            RectTransform rt = NewRect(name, parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var shadow = rt.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.8f);
            shadow.effectDistance = new Vector2(2, -2);
            return t;
        }

        static Image NewImage(Transform parent, string name, Color color, Sprite sprite)
        {
            RectTransform rt = NewRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.sprite = sprite;
            img.raycastTarget = false;
            return img;
        }

        static Button NewButton(Transform parent, string label)
        {
            Image bg = NewImage(parent, "Button - " + label, Color.white, AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"));
            bg.type = Image.Type.Sliced;
            bg.raycastTarget = true;
            bg.rectTransform.sizeDelta = new Vector2(520, 62);

            var button = bg.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.14f, 0.13f, 0.2f, 0.95f);
            colors.highlightedColor = new Color(0.45f, 0.36f, 0.2f, 1f);
            colors.selectedColor = new Color(0.55f, 0.43f, 0.22f, 1f);
            colors.pressedColor = new Color(0.8f, 0.62f, 0.3f, 1f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            Text text = NewText(bg.rectTransform, "Text", label, 28, TextAnchor.MiddleCenter, TextColor);
            Stretch(text.rectTransform);

            var click = bg.gameObject.AddComponent<UIClickSound>();
            Set(click, "selectClip", assets.A("ui_select"));
            Set(click, "pressClip", assets.A("ui_press"));
            return button;
        }

        static Slider LabeledSlider(Transform parent, string label)
        {
            RectTransform row = NewRect("Row - " + label, parent);
            row.sizeDelta = new Vector2(620, 56);
            Text text = NewText(row, "Label", label, 26, TextAnchor.MiddleLeft, TextColor);
            Place(text.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(180, 50), new Vector2(0, 0.5f));

            var resources = new DefaultControls.Resources
            {
                standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
                background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
                knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
            };
            GameObject sliderGo = DefaultControls.CreateSlider(resources);
            sliderGo.name = "Slider";
            sliderGo.transform.SetParent(row, false);
            var srt = (RectTransform)sliderGo.transform;
            Place(srt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(200, 0), new Vector2(400, 30), new Vector2(0, 0.5f));
            foreach (Transform t in sliderGo.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = LayerMask.NameToLayer("UI");

            var slider = sliderGo.GetComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.7f;
            ColorBlock colors = slider.colors;
            colors.selectedColor = Accent;
            colors.highlightedColor = Accent;
            slider.colors = colors;
            Image fill = slider.fillRect != null ? slider.fillRect.GetComponent<Image>() : null;
            if (fill != null) fill.color = Accent;

            var click = sliderGo.AddComponent<UIClickSound>();
            Set(click, "selectClip", assets.A("ui_select"));
            Set(click, "pressClip", assets.A("ui_press"));
            return slider;
        }
    }
}
