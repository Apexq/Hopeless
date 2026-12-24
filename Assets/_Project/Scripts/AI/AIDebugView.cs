using System.Collections.Generic;
using Hopeless.AI.Npc;
using Hopeless.Core;
using Hopeless.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.AI
{
    /// <summary>
    /// In-game AI view, toggled with F1 (gamepad: Select). Shows what each enemy "thinks":
    ///  - view cone (its real length: it grows with the player's light) and close-sense circle,
    ///  - the sight raycast to the player: solid when clear, grey when a wall blocks it,
    ///  - the remaining A* path and where it is going, the patrol route,
    ///  - last known player position, every noise as an expanding ring,
    ///  - a label with the state name and an awareness bar.
    ///  - its health,
    ///  - for the friendly NPCs (turquoise): name, state, how far they notice shadows, their A* path, and a line
    ///    to the shadow they have seen.
    /// Colour = state: green patrol, yellow investigate, red hunting, blue fleeing, white staggered.
    /// It only reads the AI; it never changes it. Drawn above the darkness so it always shows.
    /// </summary>
    public class AIDebugView : MonoBehaviour
    {
        static readonly Color Patrol = new Color(0.35f, 1f, 0.45f);
        static readonly Color Investigate = new Color(1f, 0.85f, 0.2f);
        static readonly Color Hunting = new Color(1f, 0.25f, 0.25f);
        static readonly Color Fleeing = new Color(0.4f, 0.7f, 1f);
        static readonly Color Friend = new Color(0.35f, 0.95f, 0.9f);
        static readonly Color Blocked = new Color(0.6f, 0.6f, 0.6f, 0.6f);

        [SerializeField] PlayerInputReader input;
        [SerializeField] Transform player;
        [SerializeField] Camera targetCamera;
        [SerializeField] Material lineMaterial;
        [Tooltip("Lines are drawn on the top sorting layer with this order (the darkness uses 1000).")]
        [SerializeField] int sortingOrder = 1100;

        [Header("UI (built by the level builder)")]
        [SerializeField] RectTransform labelRoot;
        [SerializeField] GameObject legend;
        [SerializeField] Font font;
        [SerializeField] Sprite barSprite;

        /// <summary>Kept between scenes, so the view stays on after a level change.</summary>
        static bool visible;

        class EnemyView
        {
            public EnemyBrain Brain;
            public LineRenderer Cone, Close, Sight, Path, Route, LastSeen;
            public Text Label;
            public Image Bar;
        }

        class NpcView
        {
            public NpcBrain Brain;
            public LineRenderer Danger, Threat, Path;
            public Text Label;
        }

        class Ring
        {
            public LineRenderer Line;
            public Vector2 Position;
            public float Radius, Age;
        }

        const float RingLifetime = 0.7f;
        readonly List<EnemyView> views = new List<EnemyView>();
        readonly List<NpcView> npcViews = new List<NpcView>();
        readonly List<Ring> rings = new List<Ring>();
        readonly List<Vector3> points = new List<Vector3>();
        int sortingLayer;

        void Start()
        {
            sortingLayer = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            foreach (EnemyBrain brain in FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None))
                views.Add(CreateView(brain));
            foreach (NpcBrain npc in FindObjectsByType<NpcBrain>(FindObjectsSortMode.None))
                npcViews.Add(CreateNpcView(npc));
            for (int i = 0; i < 10; i++)
                rings.Add(new Ring { Line = NewLine("Noise Ring", 0.04f, true), Age = RingLifetime });
            SetVisible(visible);
        }

        void OnEnable()
        {
            input.DebugViewPressed += Toggle;
            NoiseSystem.OnNoise += AddRing;
        }

        void OnDisable()
        {
            input.DebugViewPressed -= Toggle;
            NoiseSystem.OnNoise -= AddRing;
            ShowObjects(false); // the HUD (our parent) is hidden on menus, so hide the lines too
        }

        void Toggle() => SetVisible(!visible);

        void SetVisible(bool show)
        {
            visible = show;
            ShowObjects(show);
        }

        void ShowObjects(bool show)
        {
            if (legend != null) legend.SetActive(show);
            foreach (EnemyView v in views)
            {
                foreach (LineRenderer line in new[] { v.Cone, v.Close, v.Sight, v.Path, v.Route, v.LastSeen }) line.enabled = show;
                v.Label.gameObject.SetActive(show);
            }
            foreach (NpcView v in npcViews)
            {
                v.Danger.enabled = v.Threat.enabled = v.Path.enabled = show;
                v.Label.gameObject.SetActive(show);
            }
            foreach (Ring r in rings) r.Line.enabled = show && r.Age < RingLifetime;
        }

        void AddRing(NoiseEvent noise)
        {
            // Reuse the oldest ring.
            Ring oldest = rings[0];
            foreach (Ring r in rings) if (r.Age > oldest.Age) oldest = r;
            oldest.Position = noise.Position;
            oldest.Radius = noise.Radius;
            oldest.Age = 0f;
            oldest.Line.startColor = oldest.Line.endColor = noise.Type == NoiseType.Alert ? Hunting : noise.Type == NoiseType.Flare ? Fleeing : Color.white;
        }

        void LateUpdate()
        {
            if (!visible) return;
            foreach (EnemyView v in views)
            {
                bool alive = v.Brain != null && v.Brain.isActiveAndEnabled;
                v.Label.gameObject.SetActive(alive);
                foreach (LineRenderer line in new[] { v.Cone, v.Close, v.Sight, v.Path, v.Route, v.LastSeen }) line.enabled = alive;
                if (alive) Draw(v);
            }
            foreach (NpcView v in npcViews) Draw(v);
            DrawRings();
        }

        // ------------------------------------------------------------------ drawing

        void Draw(EnemyView v)
        {
            EnemyBrain brain = v.Brain;
            Perception2D senses = brain.Perception;
            EnemyConfig cfg = brain.BaseConfig;
            Color c = StateColor(brain);

            // View cone: two edges and the arc at the current view distance.
            Vector2 eye = senses.EyePosition;
            float distance = senses.CurrentViewDistance;
            points.Clear();
            points.Add(eye);
            for (int i = 0; i <= 16; i++)
            {
                float angle = Mathf.Lerp(cfg.viewAngle * 0.5f, -cfg.viewAngle * 0.5f, i / 16f);
                points.Add(eye + (Vector2)(Quaternion.Euler(0, 0, angle) * senses.Facing) * distance);
            }
            points.Add(eye);
            SetPoints(v.Cone, c * new Color(1, 1, 1, senses.CanSeePlayer ? 1f : 0.55f));
            Circle(v.Close, eye, cfg.closeSenseRadius, 20, c * new Color(1, 1, 1, 0.35f));

            // Sight ray, only when the player is close enough and inside the cone (exactly when Perception2D would cast it).
            Vector2 toPlayer = (Vector2)player.position - eye;
            bool inRange = toPlayer.magnitude <= distance &&
                           (toPlayer.magnitude <= cfg.closeSenseRadius || Vector2.Angle(senses.Facing, toPlayer) <= cfg.viewAngle * 0.5f);
            v.Sight.enabled = inRange;
            if (inRange)
            {
                RaycastHit2D hit = Physics2D.Raycast(eye, toPlayer.normalized, toPlayer.magnitude, senses.SightBlockers);
                points.Clear();
                points.Add(eye);
                points.Add(hit.collider != null ? (Vector3)hit.point : player.position);
                SetPoints(v.Sight, hit.collider != null ? Blocked : c);
            }

            // Remaining A* path.
            points.Clear();
            points.Add(brain.Position);
            IReadOnlyList<Vector2Int> path = brain.Mover.Path;
            for (int i = brain.Mover.PathIndex; i < path.Count; i++) points.Add(brain.Mover.CellToWorld(path[i]));
            SetPoints(v.Path, c * new Color(1, 1, 1, 0.8f));

            // Patrol route (faint), last known player position (a small diamond) while it matters.
            points.Clear();
            if (brain.PatrolPoints != null) foreach (Vector2 p in brain.PatrolPoints) points.Add(p);
            v.Route.loop = points.Count > 2;
            SetPoints(v.Route, new Color(0.5f, 0.8f, 1f, brain.IsPatrolling ? 0.35f : 0.12f));

            v.LastSeen.enabled = !brain.IsPatrolling;
            Circle(v.LastSeen, senses.LastKnownPlayerPosition, 0.3f, 4, Investigate);

            // Label above the enemy.
            PlaceLabel(v.Label, brain.Position + new Vector2(0f, 1.05f));
            v.Label.text = $"{brain.CurrentStateName}  {brain.Health.Current}/{brain.Health.Max}" + (senses.CanSeePlayer ? "  (görüyor)" : "");
            v.Label.color = c;
            v.Bar.fillAmount = senses.Awareness;
            v.Bar.color = Color.Lerp(Investigate, Hunting, senses.Awareness);
        }

        void Draw(NpcView v)
        {
            NpcBrain npc = v.Brain;
            Circle(v.Danger, npc.Position, npc.Config.dangerRadius, 28, Friend * new Color(1, 1, 1, 0.35f));

            v.Threat.enabled = npc.Senses.Threat != null;
            if (v.Threat.enabled)
            {
                points.Clear();
                points.Add(npc.Position);
                points.Add(npc.Senses.Threat.Position);
                SetPoints(v.Threat, npc.IsProtecting ? Hunting : Fleeing);
            }

            points.Clear();
            points.Add(npc.Position);
            IReadOnlyList<Vector2Int> path = npc.Mover.Path;
            for (int i = npc.Mover.PathIndex; i < path.Count; i++) points.Add(npc.Mover.CellToWorld(path[i]));
            SetPoints(v.Path, Friend);

            PlaceLabel(v.Label, npc.Position + new Vector2(0f, 1.05f));
            v.Label.text = $"{npc.DisplayName}: {npc.CurrentStateName}";
        }

        /// <summary>Puts a UI label over a point in the world.</summary>
        void PlaceLabel(Text label, Vector2 world)
        {
            Vector2 screen = targetCamera.WorldToScreenPoint(world);
            Canvas canvas = labelRoot.GetComponentInParent<Canvas>().rootCanvas;
            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(labelRoot, screen, uiCamera, out Vector2 local);
            ((RectTransform)label.transform).anchoredPosition = local;
        }

        void DrawRings()
        {
            foreach (Ring r in rings)
            {
                if (r.Age >= RingLifetime) { r.Line.enabled = false; continue; }
                r.Age += Time.deltaTime;
                float t = r.Age / RingLifetime;
                r.Line.enabled = true;
                Color c = r.Line.startColor;
                c.a = 1f - t;
                Circle(r.Line, r.Position, r.Radius * Mathf.Lerp(0.6f, 1f, t), 40, c);
            }
        }

        static Color StateColor(EnemyBrain brain)
        {
            if (brain.IsStaggered || brain.IsDefeated) return Color.white;
            if (brain.IsFleeing) return Fleeing;
            if (brain.IsHunting) return Hunting;
            if (brain.IsInvestigating) return Investigate;
            return Patrol;
        }

        void Circle(LineRenderer line, Vector2 center, float radius, int segments, Color color)
        {
            points.Clear();
            for (int i = 0; i < segments; i++)
            {
                float a = i / (float)segments * Mathf.PI * 2f;
                points.Add(center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius);
            }
            line.loop = true;
            SetPoints(line, color);
        }

        void SetPoints(LineRenderer line, Color color)
        {
            line.startColor = line.endColor = color;
            line.positionCount = points.Count;
            for (int i = 0; i < points.Count; i++) line.SetPosition(i, points[i]);
        }

        // ------------------------------------------------------------------ creation

        EnemyView CreateView(EnemyBrain brain)
        {
            var v = new EnemyView
            {
                Brain = brain,
                Cone = NewLine("Cone", 0.05f, false),
                Close = NewLine("Close Sense", 0.03f, true),
                Sight = NewLine("Sight Ray", 0.06f, false),
                Path = NewLine("A* Path", 0.07f, false),
                Route = NewLine("Patrol Route", 0.03f, true),
                LastSeen = NewLine("Last Seen", 0.06f, true),
            };

            v.Label = NewLabel(brain.name + " Label");
            GameObject label = v.Label.gameObject;

            var barBack = new GameObject("Awareness", typeof(RectTransform));
            barBack.transform.SetParent(label.transform, false);
            var backRect = (RectTransform)barBack.transform;
            backRect.anchorMin = backRect.anchorMax = new Vector2(0.5f, 0f);
            backRect.sizeDelta = new Vector2(90, 8);
            backRect.anchoredPosition = new Vector2(0f, -6f);
            var back = barBack.AddComponent<Image>();
            back.sprite = barSprite;
            back.color = new Color(0f, 0f, 0f, 0.7f);
            back.raycastTarget = false;

            var fill = new GameObject("Fill", typeof(RectTransform));
            fill.transform.SetParent(barBack.transform, false);
            var fillRect = (RectTransform)fill.transform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
            v.Bar = fill.AddComponent<Image>();
            v.Bar.sprite = barSprite;
            v.Bar.type = Image.Type.Filled;
            v.Bar.fillMethod = Image.FillMethod.Horizontal;
            v.Bar.raycastTarget = false;
            return v;
        }

        NpcView CreateNpcView(NpcBrain npc)
        {
            var v = new NpcView
            {
                Brain = npc,
                Danger = NewLine("NPC Danger Radius", 0.03f, true),
                Threat = NewLine("NPC Threat", 0.05f, false),
                Path = NewLine("NPC A* Path", 0.07f, false),
                Label = NewLabel(npc.name + " Label"),
            };
            v.Label.color = Friend;
            return v;
        }

        Text NewLabel(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(labelRoot, false);
            ((RectTransform)go.transform).sizeDelta = new Vector2(300, 34);
            var text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = 20;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.LowerCenter;
            text.raycastTarget = false;
            go.AddComponent<Shadow>().effectColor = Color.black;
            return text;
        }

        LineRenderer NewLine(string name, float width, bool loop)
        {
            var go = new GameObject("AI Debug " + name);
            go.transform.SetParent(transform, false);
            var line = go.AddComponent<LineRenderer>();
            line.sharedMaterial = lineMaterial;
            line.useWorldSpace = true;
            line.widthMultiplier = width;
            line.loop = loop;
            line.numCapVertices = 2;
            line.sortingLayerID = sortingLayer;
            line.sortingOrder = sortingOrder;
            line.positionCount = 0;
            return line;
        }
    }
}
