# 质量审查：服务端核心规则与工程骨架

- 日期：2026-11-16
- 阶段：实现（服务端核心已落地）/ 客户端规则骨架
- 检查范围：`src/shared/Contracts`、`src/server` 全分层、`src/client/Assets/Scripts/Core`、`tests/Server.UnitTests`、CI 与工程文档
- 依据：`memory/需求文档.md`、`memory/项目质量管控.md`、`docs/decision-log.md`

## 结论

服务端跨端契约、领域规则、应用用例、内存仓储、API 控制器与异常处理已落地，并在本机 .NET SDK 8.0.406（Windows）下完成构建、单元测试与接口端到端验证：解决方案 0 警告 0 错误，31 个单元测试全部通过，标准联网有效成绩进入全局榜、断网成绩记为本地且不进全局榜，历史记录完整保留。

客户端仅落地不依赖场景与引擎类型的规则类；训练场景、输入、UI、网络通信与本地持久化尚未实现。PostgreSQL 持久化、认证鉴权、集成测试与 Unity 编译验证属于待办，本报告不将其计为已交付。

## 已验证

| 检查项 | 命令 / 证据 | 结果 |
| --- | --- | --- |
| 解决方案构建 | `dotnet build src/server/EsportsTrainingAnalysis.sln` | 已成功生成，0 警告，0 错误 |
| 服务端单元测试 | `dotnet test tests/Server.UnitTests/EsportsTrainingAnalysis.Server.UnitTests.csproj` | 通过 31，失败 0，跳过 0 |
| 标准配置下发 | `GET /api/standards` | 返回固定靶/移动靶/反应靶三份 `std-1.0.0` 标准配置 |
| 有效成绩提交 | `POST /api/sessions`（联网、标准、未暂停） | 状态 `Valid`；指标服务端重算：总 3、有效 2、无效 1，有效点击率 0.6667 |
| 全局榜写入 | `GET /api/leaderboards?mode=0&metric=3` | 仅有效成绩入榜，排名 1 |
| 断网成绩 | `POST /api/sessions`（`wasOnline=false`） | 状态 `Local`，不写入全局榜 |
| 历史记录 | `GET /api/sessions` | 保留全部 2 条 session，含本地成绩 |
| 发布配置 | `node --check release.config.cjs` | 语法检查通过 |

### 需求规则覆盖映射

- 指标计算（需求 6.2）：`MetricsCalculator` 覆盖总/有效/无效点击、两类频率、点击率及零时间、零点击边界。
- 反应靶指标（需求 5.3、6.3）：`ReactionCalculator` 覆盖平均/最快反应耗时与空记录。
- 准心覆盖率（需求 5.2.7）：`CoverageCalculator` 按采样点占比计算。
- session 状态（需求 3.3、4.5、7.2、8.3）：`SessionRules` 覆盖有效/本地/无效/已上传判定、暂停即无效、上传与排行资格。
- 九宫格刷新（需求 5.1）：`FixedTargetSelector` 排除上一枪位置与当前占用位置。
- 排行榜排序与并列（需求 8.4、决策 7）：`LeaderboardRules` 支持升降序与竞赛并列名次。
- 有效训练时间（需求 3.2）：`EffectiveTimeCalculator` 扣除准备、倒计时、暂停、结果展示阶段，下限为 0。
- 护眼规则（需求 9.1）：`EyeCareTracker` 覆盖阈值、休息重置、长短关闭时长恢复与阈值越界校验。
- 参数范围（需求 4.2、4.3、决策 1）：`TrainingConfigValidator` 校验倒计时、目标数量、目标尺寸、区域与项目专属参数。

## 发现

- **[高] 认证为占位实现。** `AuthController.Login` 不校验凭证，用户标识取自 `X-User-Id` 请求头；无密码哈希、令牌签发与鉴权中间件。
  - 证据：`src/server/Api/Controllers/AuthController.cs`、`SessionsController.CurrentUser`。
  - 建议：接入密码哈希（如 BCrypt）、令牌签发与校验，控制器从凭证声明解析用户；补充未认证/越权访问测试。

- **[高] 持久化仍为内存仓储，PostgreSQL 未接入。** 重启后数据不保留，无 EF Core 映射、迁移与数据库集成测试。
  - 证据：`src/server/Infrastructure/Persistence/InMemoryRepositories.cs`。
  - 建议：定义 EF Core 实体映射，补充迁移与容器化本地数据库；用真实仓储替换内存实现后补集成测试。

- **[高] Unity 客户端训练场景、输入与 UI 未实现。** 当前仅有 `Core` 规则类，未在 Unity 2022.3.62f3 中编译验证。
  - 证据：`src/client/Assets/Scripts/` 除 `Core` 规则类外无场景与脚本。
  - 建议：在 Unity 编辑器中打开工程，先编译规则类并补客户端测试，再逐步实现三种训练场景、准心输入、结果展示与本地持久化。

- **[中] 集成测试缺失。** `Integration.Tests` 仍为空；接口与持久化的跨模块路径尚未自动化覆盖。
  - 建议：认证、提交-上传-排行链路、历史日期查询等关键路径补充集成测试。

- **[中] Git 仓库未初始化，提交规范尚未落地。** 当前目录无 `.git`；Conventional Commits、`dev`/`main` 分支与 PR 检查需在仓库推送到 GitHub 后启用。
  - 建议：初始化仓库，按 `docs/release-process.md` 建立 `dev`/`main` 分支并启用分支保护与必需检查。

- **[低] 排行榜用户名暂以用户 ID 占位。** 内存仓储记录条目时未关联用户资料取用户名。
  - 证据：`InMemoryLeaderboardRepository.GetGlobalEntriesAsync`。
  - 建议：接入用户资料仓储后补全展示名。

## 待验证 / 不适用

- **待验证：** 客户端规则类在 Unity 2022.3.62f3 下的编译与运行；PostgreSQL 持久化与迁移；认证安全（密码策略、令牌有效期、越权访问）；Linux 平台构建与运行；排行榜并列在真实并发写入下的一致性。
- **不适用：** 综合评分相关检查——需求 6.4 明确当前不计算手速、反应力、稳定性等综合评分，系统仅展示原始数据。
- **范围外：** 场景美术资源、音效与打包发布；第三方依赖许可证清单待引入实际 NuGet/Unity 包后核对。
