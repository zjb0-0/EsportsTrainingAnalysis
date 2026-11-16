# 电竞训练分析系统

面向电竞选手、半职业选手与爱好者的桌面训练软件，提供九宫格固定靶、移动靶、反应靶三种训练，记录可查询的原始训练数据、个人历史记录和分项排行榜。系统以训练过程的可量化记录为核心，不使用综合评分替代原始数据。

项目需求见 [`memory/需求文档.md`](memory/需求文档.md)，质量审查规则见 [`memory/项目质量管控.md`](memory/项目质量管控.md)。

## 技术方案

- 客户端：Unity 2022.3.62f3 + C#。
- 服务端 API：ASP.NET Core（.NET 8 LTS）。
- 关系型数据存储：PostgreSQL（当前为内存仓储实现，EF Core 持久化为预留扩展点）。
- 共享目录：仅保存跨端通信契约。
- 服务端测试：xUnit。

## 快速开始

前置环境：.NET 8 SDK；Node.js ≥ 22.14（仅发布配置检查）。复现步骤与本机 SDK 位置见 [`docs/development.md`](docs/development.md)。

```powershell
# 构建服务端解决方案
dotnet build src/server/EsportsTrainingAnalysis.sln

# 运行服务端单元测试（当前 31 个用例全部通过）
dotnet test tests/Server.UnitTests/EsportsTrainingAnalysis.Server.UnitTests.csproj

# 启动服务端 API
dotnet run --project src/server/Api/EsportsTrainingAnalysis.Api.csproj --urls http://localhost:5080

# 发布配置语法检查
npm ci
npm run check:release-config
```

## 目录

```text
src/
  client/       Unity 客户端工程（Core 规则类已落地，场景/UI 待 Unity 环境验证）
  server/       ASP.NET Core 服务端（Api / Application / Domain / Infrastructure）
  shared/       跨端契约（枚举、错误码、DTO）
tests/          服务端单元测试；客户端与集成测试待对应工程落地
docs/           架构、接口、决策记录、开发复现、质量审查
deploy/         本地开发与部署配置示例
tools/          开发辅助工具
.github/        GitHub Actions 工作流
memory/         需求与项目质量规范
```

## 文档

- [架构与依赖边界](docs/architecture.md)
- [HTTP 接口契约](docs/api.md)
- [设计决策记录（待确认事项落地）](docs/decision-log.md)
- [本地开发与复现](docs/development.md)
- [质量审查报告](docs/quality-review.md)
- [分支、检查与发布流程](docs/release-process.md)

## 当前实现状态

**已实现并在本机验证：** 跨端契约；服务端领域规则（指标计算、session 状态机、排行资格与排序、九宫格刷新、护眼与有效时间）；应用用例（提交、历史、上传、标准配置、排行榜）；内存仓储；API 控制器与异常处理；服务端单元测试 31 个全部通过；接口端到端请求验证通过。

**待落地 / 待验证：** Unity 训练场景、输入与 UI；PostgreSQL 持久化与迁移；认证（密码哈希、令牌签发、鉴权）；客户端与集成测试；客户端规则类在 Unity 编辑器中的编译验证。

## 许可

本仓库采用 [MIT License](LICENSE)。第三方组件及依赖仍受各自许可证约束。
