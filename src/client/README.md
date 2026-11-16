# 客户端

Unity + C# 桌面训练客户端，目标平台为 Windows 和 Linux。

**Unity 版本：** `2022.3.62f3`

Unity 工程已在该版本中初始化。`ProjectSettings/ProjectVersion.txt` 是版本记录的权威来源；提交 Unity 项目文件时保留该文件、`Packages/manifest.json`、`Packages/packages-lock.json`、`ProjectSettings/` 和 `Assets/` 中的资源及 `.meta` 文件。

## 规划结构

```text
Assets/
  Scenes/
  Scripts/
    Core/                 不依赖场景与引擎类型、可独立测试的规则类
    Training/FixedTarget/
    Training/MovingTarget/
    Training/ReactionTarget/
    Session/
    Input/
    UI/
    Networking/
    Persistence/
    EyeCare/
  Prefabs/
  Materials/
  Tests/
```

## 已落地的规则类（`Scripts/Core`）

- `TrainingMetrics.cs`：通用点击指标计算（频率、点击率、无效点击）。
- `SessionStatusResolver.cs`：本地 session 状态判定（有效/本地/无效）与失效原因。
- `EyeCareTracker.cs`：连续训练时长累计与休息提醒规则。

上述规则与服务端 Domain 规则保持一致。训练场景、鼠标输入、准心、UI、网络通信与本地持久化尚未创建；规则类需在 Unity 2022.3.62f3 编辑器中编译并补充客户端测试。
