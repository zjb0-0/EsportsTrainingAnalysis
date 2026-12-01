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

        private Text _metricsText;
        private Text _statusText;
        private Button _finishButton;
        private GameObject _backgroundGo;

        private int _totalClicks;
        private int _validClicks;
        private double _effectiveSeconds;
        private bool _running = true;
        private bool _finished;

        private readonly EyeCareTracker _eyeCare = new EyeCareTracker();

        private void Start()
        {
            BuildUi();
            RefreshMetrics();
            _statusText.text = "状态：进行中（标准模式 · 本地演示）";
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

            // 顶部指标面板。
            var topPanel = CreatePanel(canvasGo.transform, "TopPanel",
                new Vector2(0.5f, 0.95f), new Vector2(0.92f, 0.16f));
            _metricsText = CreateText(topPanel.transform, "MetricsText",
                new Vector2(0.5f, 0.5f), new Vector2(0.96f, 0.9f), TextAnchor.MiddleCenter);

            // 中部 3×3 靶网格。
            var grid = CreatePanel(canvasGo.transform, "TargetGrid",
                new Vector2(0.5f, 0.47f), new Vector2(0.7f, 0.62f));
            var targets = new List<GameObject>();
            for (int i = 0; i < TargetCount; i++)
            {
                int col = i % GridColumns;
                int row = i / GridColumns;
                float anchorX = (col + 0.5f) / GridColumns;
                float anchorY = 1f - (row + 0.5f) / GridRows;
                var target = CreateTarget(grid.transform, $"Target_{i + 1}", new Vector2(anchorX, anchorY));
                var button = target.GetComponent<Button>();
                button.onClick.AddListener(OnTargetHit);
                targets.Add(target);
            }

            // 底部状态与结束按钮。
            var bottomPanel = CreatePanel(canvasGo.transform, "BottomPanel",
                new Vector2(0.5f, 0.06f), new Vector2(0.92f, 0.12f));
            _statusText = CreateText(bottomPanel.transform, "StatusText",
                new Vector2(0.32f, 0.5f), new Vector2(0.6f, 0.9f), TextAnchor.MiddleLeft);
            _finishButton = CreateButton(bottomPanel.transform, "FinishButton",
                new Vector2(0.82f, 0.5f), new Vector2(0.16f, 0.065f), "结束训练");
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
            image.color = new Color(0.12f, 0.13f, 0.16f, 1f);
            return go;
        }

        private static GameObject CreateTarget(Transform parent, string name, Vector2 anchor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(160f, 160f);
            var image = go.GetComponent<Image>();
            image.color = new Color(0.20f, 0.55f, 0.95f, 1f);
            return go;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchor, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size * new Vector2(1920f, 1080f);
            var image = go.GetComponent<Image>();
            image.color = new Color(0.18f, 0.20f, 0.24f, 0.92f);
            image.raycastTarget = false;
            return go;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchor, Vector2 size, TextAnchor anchorPos)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size * new Vector2(1920f, 1080f);
            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 28;
            text.alignment = anchorPos;
            text.color = Color.white;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, Vector2 anchor, Vector2 size, string label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size * new Vector2(1920f, 1080f);
            var image = go.GetComponent<Image>();
            image.color = new Color(0.25f, 0.55f, 0.35f, 1f);

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            var textRect = textGo.GetComponent<RectTransform>();
            textRect.SetParent(go.transform, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            var text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 28;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            text.text = label;

            return go.GetComponent<Button>();
        }

        // ---------- 交互与规则 ----------

        private void OnTargetHit()
        {
            if (!_running)
            {
                return;
            }

            _totalClicks++;
            _validClicks++;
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

        private void RefreshMetrics()
        {
            var metrics = TrainingMetrics.Calculate(_totalClicks, _validClicks, _effectiveSeconds);
            _metricsText.text =
                $"总点击 {metrics.TotalClicks}　有效 {metrics.ValidClicks}　无效 {metrics.InvalidClicks}\n" +
                $"有效点击率 {metrics.ValidClickRate:P1}　有效频率 {metrics.ValidClickFrequency:F2} 次/秒　" +
                $"用时 {_effectiveSeconds:F1}s　护眼累计 {_eyeCare.AccumulatedSeconds:F0}s";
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
            _finishButton.interactable = false;

            // 预留：组装提交载荷，待网络层接入后 POST 到 /api/sessions。
            _ = BuildSubmissionPayload(hasValidResult);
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
