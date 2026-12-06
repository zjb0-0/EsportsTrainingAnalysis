using System;
using System.Collections.Generic;
using EsportsTraining.Client.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EsportsTraining.Client.Training.FixedTarget
{
    /// <summary>
    /// 九宫格固定靶训练演示控制器（需求 4.1、6.1、6.2、9.1 的最小可运行界面）。
    /// 纯演示界面：在运行时代码内构建 uGUI 面板与 3×3 靶位，点击命中记有效点击，点靶外记无效点击；
    /// 指标计算、session 状态判定、护眼时长累计均委托给 <see cref="Core"/> 下与服务端一致的规则类。
    /// 网络上报为预留扩展点：见 <see cref="BuildSubmissionPayload"/>，对应服务端 POST /api/sessions。
    /// </summary>
    public sealed class FixedTargetDemoController : MonoBehaviour
    {
        private const int GridColumns = 3;
        private const int GridRows = 3;
        private const int TargetCount = GridColumns * GridRows;
        private const float PulseDuration = 0.18f;

        // ---- 电竞深色霓虹配色 ----
        private static readonly Color BgColor = Hex("0B0E17");
        private static readonly Color PanelColor = Hex("161B2E");
        private static readonly Color BorderColor = Hex("243049");
        private static readonly Color AccentCyan = Hex("22D3EE");
        private static readonly Color AccentBlue = Hex("38BDF8");
        private static readonly Color AccentPurple = Hex("A78BFA");
        private static readonly Color ValidColor = Hex("34D399");
        private static readonly Color DangerColor = Hex("F87171");
        private static readonly Color LocalColor = Hex("FBBF24");
        private static readonly Color TextMain = Hex("F1F5F9");
        private static readonly Color TextSub = Hex("94A3B8");
        private static readonly Color TargetBorder = Hex("1E6076");
        private static readonly Color TargetBody = Hex("0F2738");
        private static readonly Color TargetCoreOuter = Hex("22D3EE");
        private static readonly Color TargetCoreInner = Hex("E6FAFF");
        private static readonly Color CardBody = Hex("1C2438");
        private static readonly Color ButtonBody = Hex("0E7490");

        private Text _statusText;
        private Button _finishButton;
        private GameObject _backgroundGo;

        private readonly List<Text> _metricValues = new List<Text>();
        private readonly List<RectTransform> _targetRects = new List<RectTransform>();
        private readonly List<float> _pulse = new List<float>();

        private int _totalClicks;
        private int _validClicks;
        private double _effectiveSeconds;
        private bool _running = true;
        private bool _finished;

        private readonly EyeCareTracker _eyeCare = new EyeCareTracker();

        // 程序化生成、跨靶位复用的圆角/圆形精灵。
        private static Sprite _roundedSprite;
        private static Sprite _circleSprite;

        private void Start()
        {
            BuildUi();
            RefreshMetrics();
            _statusText.text = "状态：进行中（标准模式 · 本地演示）";
            _statusText.color = AccentCyan;
        }

        private void Update()
        {
            if (!_running)
            {
                return;
            }

            _effectiveSeconds += Time.deltaTime;
            _eyeCare.AddTraining(Time.deltaTime);

            if (Input.GetMouseButtonDown(0) && EventSystem.current != null)
            {
                var results = new List<RaycastResult>();
                var pointer = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
                EventSystem.current.RaycastAll(pointer, results);
                if (results.Count > 0 && results[0].gameObject == _backgroundGo)
                {
                    OnMiss();
                }
            }

            UpdatePulse(Time.deltaTime);
            RefreshMetrics();
        }

        // ---------- UI 构建 ----------

        private void BuildUi()
        {
            // uGUI 点击事件必须有 EventSystem 驱动 StandaloneInputModule。
            if (EventSystem.current == null)
            {
                new GameObject("DemoEventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }

            var canvasGo = new GameObject("DemoCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // 全屏背景：射线兜底，靶外点击记为无效点击（在 Update 中经 EventSystem 射线判定）。
            _backgroundGo = CreateFullScreenBackground(canvasGo.transform, "Background");

            // 顶部标题区。
            var titlePanel = CreateFramedPanel(canvasGo.transform, "TitlePanel",
                new Vector2(0.5f, 0.955f), new Vector2(0.92f, 0.12f), PanelColor, BorderColor);
            CreateText(titlePanel.transform, "Title",
                new Vector2(0.03f, 0.66f), new Vector2(0.62f, 0.52f), TextAnchor.MiddleLeft, TextMain, 34, true);
            CreateText(titlePanel.transform, "Subtitle",
                new Vector2(0.03f, 0.24f), new Vector2(0.62f, 0.30f), TextAnchor.MiddleLeft, AccentBlue, 16, false);
            var titleText = titlePanel.transform.Find("Title").GetComponent<Text>();
            titleText.text = "固定靶训练";
            var subtitleText = titlePanel.transform.Find("Subtitle").GetComponent<Text>();
            subtitleText.text = "FIXED TARGET TRAINING · 标准模式";

            // 右侧模式徽章。
            var badge = CreateFramedPanel(titlePanel.transform, "ModeBadge",
                new Vector2(0.90f, 0.5f), new Vector2(0.20f, 0.52f), Hex("12283A"), AccentPurple);
            CreateText(badge.transform, "BadgeText",
                new Vector2(0.5f, 0.5f), new Vector2(0.92f, 0.7f), TextAnchor.MiddleCenter, AccentPurple, 15, true).text = "STANDARD";

            // 指标卡片区。
            var metricsPanel = CreateFramedPanel(canvasGo.transform, "MetricsPanel",
                new Vector2(0.5f, 0.80f), new Vector2(0.92f, 0.13f), PanelColor, BorderColor);
            string[] labels = { "总点击", "有效", "无效", "点击率", "有效频率", "用时", "护眼" };
            for (int col = 0; col < labels.Length; col++)
            {
                float anchorX = (col + 0.5f) / labels.Length;
                var card = CreateCard(metricsPanel.transform, labels[col],
                    new Vector2(anchorX, 0.5f), new Vector2(1f / labels.Length, 0.86f));
                _metricValues.Add(card.Value);
            }

            // 中部 3×3 靶网格。
            var grid = CreateFramedPanel(canvasGo.transform, "TargetGrid",
                new Vector2(0.5f, 0.44f), new Vector2(0.66f, 0.62f), PanelColor, BorderColor);
            for (int i = 0; i < TargetCount; i++)
            {
                int col = i % GridColumns;
                int row = i / GridColumns;
                float anchorX = (col + 0.5f) / GridColumns;
                float anchorY = 1f - (row + 0.5f) / GridRows;
                var target = CreateTarget(grid.transform, i, new Vector2(anchorX, anchorY));
                var button = target.GetComponent<Button>();
                int captured = i;
                button.onClick.AddListener(() => OnTargetHit(captured));
            }

            // 底部状态与结束按钮。
            var bottomPanel = CreateFramedPanel(canvasGo.transform, "BottomPanel",
                new Vector2(0.5f, 0.055f), new Vector2(0.92f, 0.11f), PanelColor, BorderColor);
            _statusText = CreateText(bottomPanel.transform, "StatusText",
                new Vector2(0.03f, 0.5f), new Vector2(0.62f, 0.9f), TextAnchor.MiddleLeft, TextMain, 22, false);
            _finishButton = CreateButton(bottomPanel.transform, "FinishButton",
                new Vector2(0.85f, 0.5f), new Vector2(0.15f, 0.62f), "结束训练");
            _finishButton.onClick.AddListener(FinishSession);
        }

        private static GameObject CreateFullScreenBackground(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = go.GetComponent<Image>();
            image.color = BgColor;
            return go;
        }

        private static GameObject CreateFramedPanel(Transform parent, string name, Vector2 anchor, Vector2 sizeRatio, Color body, Color border)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            Vector2 parentSize = parent.GetComponent<RectTransform>().sizeDelta;
            rect.sizeDelta = sizeRatio * parentSize;

            var borderImage = go.GetComponent<Image>();
            borderImage.sprite = RoundedSprite;
            borderImage.color = border;
            borderImage.raycastTarget = false;

            // 内嵌一层身体色，形成细描边观感。
            var bodyGo = new GameObject("Body", typeof(RectTransform), typeof(Image));
            var bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.SetParent(go.transform, false);
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(3f, 3f);
            bodyRect.offsetMax = new Vector2(-3f, -3f);
            var bodyImage = bodyGo.GetComponent<Image>();
            bodyImage.sprite = RoundedSprite;
            bodyImage.color = body;
            bodyImage.raycastTarget = false;
            return go;
        }

        private sealed class Card
        {
            public GameObject Root;
            public Text Value;
        }

        private static Card CreateCard(Transform parent, string label, Vector2 anchor, Vector2 sizeRatio)
        {
            var go = new GameObject("Card_" + label, typeof(RectTransform), typeof(Image));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            Vector2 parentSize = parent.GetComponent<RectTransform>().sizeDelta;
            rect.sizeDelta = sizeRatio * parentSize;

            var borderImage = go.GetComponent<Image>();
            borderImage.sprite = RoundedSprite;
            borderImage.color = BorderColor;
            borderImage.raycastTarget = false;

            // 卡片身体底色（略深于外层面板）。
            var bodyGo = new GameObject("Body", typeof(RectTransform), typeof(Image));
            var bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.SetParent(go.transform, false);
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(3f, 3f);
            bodyRect.offsetMax = new Vector2(-3f, -3f);
            var bodyImage = bodyGo.GetComponent<Image>();
            bodyImage.sprite = RoundedSprite;
            bodyImage.color = CardBody;
            bodyImage.raycastTarget = false;

            // 底部霓虹细条。
            var barGo = new GameObject("AccentBar", typeof(RectTransform), typeof(Image));
            var barRect = barGo.GetComponent<RectTransform>();
            barRect.SetParent(go.transform, false);
            barRect.anchorMin = new Vector2(0.18f, 0f);
            barRect.anchorMax = new Vector2(0.82f, 0f);
            barRect.pivot = new Vector2(0.5f, 0f);
            barRect.sizeDelta = new Vector2(0f, 3f);
            var bar = barGo.GetComponent<Image>();
            bar.color = AccentCyan;
            bar.raycastTarget = false;

            CreateText(go.transform, "Label",
                new Vector2(0.5f, 0.72f), new Vector2(0.9f, 0.3f), TextAnchor.MiddleCenter, TextSub, 14, false).text = label;
            var value = CreateText(go.transform, "Value",
                new Vector2(0.5f, 0.36f), new Vector2(0.92f, 0.42f), TextAnchor.MiddleCenter, TextMain, 32, true);
            return new Card { Root = go, Value = value };
        }

        private GameObject CreateTarget(Transform parent, int index, Vector2 anchor)
        {
            var holder = new GameObject("Target_" + (index + 1), typeof(RectTransform), typeof(Button));
            var rect = holder.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(104f, 104f);

            // 中深青外框（克制轮廓，不抢靶心焦点）。
            var borderGo = new GameObject("Border", typeof(RectTransform), typeof(Image));
            var borderRect = borderGo.GetComponent<RectTransform>();
            borderRect.SetParent(holder.transform, false);
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            var borderImage = borderGo.GetComponent<Image>();
            borderImage.sprite = RoundedSprite;
            borderImage.color = TargetBorder;
            borderImage.raycastTarget = true;

            // 靶体（深色内凹）。
            var bodyGo = new GameObject("Body", typeof(RectTransform), typeof(Image));
            var bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.SetParent(holder.transform, false);
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(6f, 6f);
            bodyRect.offsetMax = new Vector2(-6f, -6f);
            var bodyImage = bodyGo.GetComponent<Image>();
            bodyImage.sprite = RoundedSprite;
            bodyImage.color = TargetBody;
            bodyImage.raycastTarget = false;

            // 靶心外环。
            var coreOuterGo = new GameObject("CoreOuter", typeof(RectTransform), typeof(Image));
            var coreOuterRect = coreOuterGo.GetComponent<RectTransform>();
            coreOuterRect.SetParent(holder.transform, false);
            coreOuterRect.anchorMin = new Vector2(0.5f, 0.5f);
            coreOuterRect.anchorMax = new Vector2(0.5f, 0.5f);
            coreOuterRect.pivot = new Vector2(0.5f, 0.5f);
            coreOuterRect.sizeDelta = new Vector2(48f, 48f);
            var coreOuterImage = coreOuterGo.GetComponent<Image>();
            coreOuterImage.sprite = CircleSprite;
            coreOuterImage.color = TargetCoreOuter;
            coreOuterImage.raycastTarget = false;

            // 靶心内环。
            var coreInnerGo = new GameObject("CoreInner", typeof(RectTransform), typeof(Image));
            var coreInnerRect = coreInnerGo.GetComponent<RectTransform>();
            coreInnerRect.SetParent(holder.transform, false);
            coreInnerRect.anchorMin = new Vector2(0.5f, 0.5f);
            coreInnerRect.anchorMax = new Vector2(0.5f, 0.5f);
            coreInnerRect.pivot = new Vector2(0.5f, 0.5f);
            coreInnerRect.sizeDelta = new Vector2(24f, 24f);
            var coreInnerImage = coreInnerGo.GetComponent<Image>();
            coreInnerImage.sprite = CircleSprite;
            coreInnerImage.color = TargetCoreInner;
            coreInnerImage.raycastTarget = false;

            var button = holder.GetComponent<Button>();
            button.transition = Selectable.Transition.ColorTint;
            button.colors = new ColorBlock
            {
                normalColor = Color.white,
                highlightedColor = Hex("D6F6FF"),
                pressedColor = Hex("9BE8F7"),
                disabledColor = Hex("334155"),
                fadeDuration = 0.1f
            };

            _targetRects.Add(rect);
            _pulse.Add(0f);
            return holder;
        }

        private static Button CreateButton(Transform parent, string name, Vector2 anchor, Vector2 sizeRatio, string label)
        {
            var holder = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = holder.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            Vector2 parentSize = parent.GetComponent<RectTransform>().sizeDelta;
            rect.sizeDelta = sizeRatio * parentSize;

            var borderImage = holder.GetComponent<Image>();
            borderImage.sprite = RoundedSprite;
            borderImage.color = AccentCyan;

            var bodyGo = new GameObject("Body", typeof(RectTransform), typeof(Image));
            var bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.SetParent(holder.transform, false);
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(3f, 3f);
            bodyRect.offsetMax = new Vector2(-3f, -3f);
            var bodyImage = bodyGo.GetComponent<Image>();
            bodyImage.sprite = RoundedSprite;
            bodyImage.color = ButtonBody;

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            var textRect = textGo.GetComponent<RectTransform>();
            textRect.SetParent(holder.transform, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            var text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 24;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            text.text = label;

            var button = holder.GetComponent<Button>();
            button.transition = Selectable.Transition.ColorTint;
            button.colors = new ColorBlock
            {
                normalColor = Color.white,
                highlightedColor = Hex("BAE6FD"),
                pressedColor = Hex("7DD3FC"),
                disabledColor = Hex("334155"),
                fadeDuration = 0.1f
            };
            return button;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchor, Vector2 sizeRatio,
            TextAnchor anchorPos, Color color, int fontSize, bool bold)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            Vector2 parentSize = parent.GetComponent<RectTransform>().sizeDelta;
            rect.sizeDelta = sizeRatio * parentSize;
            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.alignment = anchorPos;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        // ---------- 程序化精灵 ----------

        private static Sprite RoundedSprite
        {
            get
            {
                if (_roundedSprite == null)
                {
                    _roundedSprite = BuildRoundedSprite(256, 36);
                }
                return _roundedSprite;
            }
        }

        private static Sprite CircleSprite
        {
            get
            {
                if (_circleSprite == null)
                {
                    _circleSprite = BuildCircleSprite(128);
                }
                return _circleSprite;
            }
        }

        private static Sprite BuildRoundedSprite(int size, int radius)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool inside = InRoundedRect(x, y, size, size, radius);
                    pixels[y * size + x] = inside ? Color.white : Color.clear;
                }
            }
            tex.SetPixels(pixels);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildCircleSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            float center = size * 0.5f;
            float radius = size * 0.5f - 1f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    bool inside = dx * dx + dy * dy <= radius * radius;
                    pixels[y * size + x] = inside ? Color.white : Color.clear;
                }
            }
            tex.SetPixels(pixels);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static bool InRoundedRect(int x, int y, int w, int h, int radius)
        {
            int cx = x;
            int cy = y;
            bool left = cx < radius;
            bool right = cx > w - 1 - radius;
            bool top = cy < radius;
            bool bottom = cy > h - 1 - radius;
            if (!left && !right && !top && !bottom)
            {
                return true;
            }

            int centerX = left ? radius : right ? w - 1 - radius : cx;
            int centerY = top ? radius : bottom ? h - 1 - radius : cy;
            float dx = cx - centerX;
            float dy = cy - centerY;
            return dx * dx + dy * dy <= radius * radius;
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var color);
            return color;
        }

        // ---------- 交互与规则 ----------

        private void OnTargetHit(int index)
        {
            if (!_running)
            {
                return;
            }

            _totalClicks++;
            _validClicks++;
            _pulse[index] = PulseDuration;
            RefreshMetrics();
        }

        private void OnMiss()
        {
            if (!_running)
            {
                return;
            }

            _totalClicks++;
            RefreshMetrics();
        }

        private void UpdatePulse(float deltaTime)
        {
            for (int i = 0; i < _targetRects.Count; i++)
            {
                if (_pulse[i] > 0f)
                {
                    _pulse[i] -= deltaTime;
                    float k = Mathf.Max(0f, _pulse[i] / PulseDuration);
                    _targetRects[i].localScale = Vector3.one * (1f + 0.12f * k);
                }
                else
                {
                    _targetRects[i].localScale = Vector3.one;
                }
            }
        }

        private void RefreshMetrics()
        {
            var metrics = TrainingMetrics.Calculate(_totalClicks, _validClicks, _effectiveSeconds);
            string[] values =
            {
                metrics.TotalClicks.ToString(),
                metrics.ValidClicks.ToString(),
                metrics.InvalidClicks.ToString(),
                metrics.ValidClickRate.ToString("P1"),
                metrics.ValidClickFrequency.ToString("F2"),
                _effectiveSeconds.ToString("F1"),
                _eyeCare.AccumulatedSeconds.ToString("F0")
            };
            for (int i = 0; i < _metricValues.Count && i < values.Length; i++)
            {
                _metricValues[i].text = values[i];
            }
        }

        private void FinishSession()
        {
            if (_finished)
            {
                return;
            }

            _finished = true;
            _running = false;

            // 演示场景假定：标准参数、联网完成、未暂停；若一次未点则视为放弃（无效）。
            bool hasValidResult = _totalClicks > 0;
            var state = SessionStatusResolver.Resolve(
                wasPaused: false,
                wasOnline: true,
                isStandardMode: true,
                hasValidResult: hasValidResult,
                out var reason);

            _statusText.text = $"状态：{Describe(state)}（{Describe(reason)}）　成绩可提交至本地/服务器排行";
            _statusText.color = ColorForState(state);
            _finishButton.interactable = false;

            // 预留：组装提交载荷，待网络层接入后 POST 到 /api/sessions。
            _ = BuildSubmissionPayload(hasValidResult);
        }

        private static Color ColorForState(SessionState state)
        {
            switch (state)
            {
                case SessionState.InProgress: return AccentCyan;
                case SessionState.Valid: return ValidColor;
                case SessionState.Local: return LocalColor;
                case SessionState.Invalid: return DangerColor;
                case SessionState.Uploaded: return AccentBlue;
                default: return TextMain;
            }
        }

        private static string Describe(SessionState state)
        {
            switch (state)
            {
                case SessionState.InProgress: return "进行中";
                case SessionState.Valid: return "有效成绩";
                case SessionState.Local: return "本地成绩";
                case SessionState.Invalid: return "无效成绩";
                case SessionState.Uploaded: return "已上传";
                default: return state.ToString();
            }
        }

        private static string Describe(InvalidReason reason)
        {
            switch (reason)
            {
                case InvalidReason.None: return "无";
                case InvalidReason.Paused: return "训练暂停";
                case InvalidReason.Aborted: return "中途放弃";
                case InvalidReason.InvalidConfig: return "参数越界";
                case InvalidReason.DataCorrupted: return "数据损坏";
                default: return reason.ToString();
            }
        }

        /// <summary>
        /// 组装与服务端 SessionSubmissionDto 对应的载荷（本地镜像，不直接引用 Contracts 程序集）。
        /// 网络层接入后，以 JSON 序列化并通过 UnityWebRequest POST 到 http://localhost:5080/api/sessions，
        /// 请求头带 X-User-Id；字段对应关系见 shared/Contracts/Dtos.cs。
        /// </summary>
        private Dictionary<string, object> BuildSubmissionPayload(bool hasValidResult)
        {
            var metrics = TrainingMetrics.Calculate(_totalClicks, _validClicks, _effectiveSeconds);
            return new Dictionary<string, object>
            {
                ["startedMs"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - (long)(_effectiveSeconds * 1000),
                ["endedMs"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                ["effectiveTrainingSeconds"] = _effectiveSeconds,
                ["wasPaused"] = false,
                ["wasOnline"] = true,
                ["hitCount"] = _validClicks,
                ["clickMetrics"] = new Dictionary<string, object>
                {
                    ["totalClicks"] = metrics.TotalClicks,
                    ["validClicks"] = metrics.ValidClicks,
                    ["invalidClicks"] = metrics.InvalidClicks,
                    ["totalClickFrequency"] = metrics.TotalClickFrequency,
                    ["validClickFrequency"] = metrics.ValidClickFrequency,
                    ["validClickRate"] = metrics.ValidClickRate
                },
                ["hasValidResult"] = hasValidResult
            };
        }
    }
}
