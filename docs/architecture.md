# 项目架构

## 技术选型

| 区域 | 技术 | 版本 |
|---|---|---|
| 客户端 | Unity + C# | 2022.3.62f3 |
| 服务端 | ASP.NET Core / .NET SDK | .NET 8（LTS，8.0.406） |
| 数据库 | PostgreSQL | 本地开发版本在持久化落地时锁定并记录 |
| 测试 | xUnit + Microsoft.NET.Test.Sdk | 服务端单元测试 |
| 发布 | semantic-release + GitHub Actions | Conventional Commits 驱动版本与 Release |

## 分层与目录职责

- `src/client/`：训练场景、鼠标输入、训练状态、指标采集、界面、网络通信和本地持久化。`Assets/Scripts/Core` 存放不依赖场景与引擎类型、可独立测试的规则类。
- `src/server/Api/`：HTTP 控制器、异常中间件、启动与依赖注入配置。
- `src/server/Application/`：用户、session、成绩、排行榜和标准配置用例；DTO 映射与参数校验。
- `src/server/Domain/`：核心领域实体、仓储接口、纯业务规则（指标计算、状态机、排行资格、刷新选择、护眼与有效时间）。
- `src/server/Infrastructure/`：持久化、认证、网络及配置适配；当前提供内存仓储实现，PostgreSQL + EF Core 为预留扩展点。
- `src/shared/Contracts/`：客户端与服务端通信所需的稳定契约（枚举、错误码、请求/响应 DTO），不放置任一端业务实现。
- `tests/`：客户端、服务端单元测试和集成测试。
- `docs/`：架构、接口、决策记录、开发复现与质量审查文档。
- `deploy/`：本地开发与部署配置示例。

## 依赖方向

```text
Api ──▶ Application ──▶ Domain ◀── Contracts
          │              ▲
          └──▶ Infrastructure ──┘
```

- 客户端通过服务端 API 访问云端数据，不直接连接 PostgreSQL。
- 服务端不依赖 Unity 类型、场景对象或客户端程序集。
- `shared/Contracts` 不依赖 Domain 或 Application；Domain 仅复用 Contracts 中的枚举与契约定义。
- 仓储接口定义在 Domain，实现在 Infrastructure；Application 面向接口编程，便于替换持久化实现与编写测试。
- 服务端初期为模块化单体；新增服务或基础设施以明确需求和可验证收益为依据。

## 规则与实现归属

| 规则 | 服务端位置 | 客户端位置 |
| --- | --- | --- |
| 点击指标（频率、点击率） | `Domain/Rules/MetricsCalculator.cs` | `Assets/Scripts/Core/TrainingMetrics.cs` |
| session 状态与排行资格 | `Domain/Rules/SessionRules.cs` | `Assets/Scripts/Core/SessionStatusResolver.cs` |
| 护眼累计与休息 | `Domain/Rules/EyeCareRules.cs` | `Assets/Scripts/Core/EyeCareTracker.cs` |
| 排行榜排序与并列名次 | `Domain/Rules/LeaderboardRules.cs` | 待客户端本地榜落地 |
| 九宫格刷新位置 | `Domain/Rules/SessionRules.FixedTargetSelector` | 待客户端训练场景落地 |

两端规则保持一致；服务端规则为权威实现并由单元测试覆盖，客户端规则类在 Unity 环境落地后补充对应测试。

## 初始化与版本约束

- Unity 工程使用 `2022.3.62f3`；打开和修改客户端时使用该版本，升级版本应同步更新 `ProjectSettings/ProjectVersion.txt` 并验证项目。
- 服务端解决方案位于 `src/server/EsportsTrainingAnalysis.sln`，目标框架 net8.0。
- 数据库迁移、容器编排在持久化实现与运行方式确定后加入。

## 技术参考

- Microsoft Learn：[ASP.NET Core 文档](https://learn.microsoft.com/aspnet/core/)
- PostgreSQL：[官方文档](https://www.postgresql.org/docs/) 与[项目介绍](https://www.postgresql.org/about/)
- xUnit：[官方文档](https://xunit.net/)
