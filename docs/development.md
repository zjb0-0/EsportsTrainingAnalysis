# 本地开发与复现

## 工具链版本

| 工具 | 版本 | 说明 |
| --- | --- | --- |
| .NET SDK | 8.0.406（LTS） | 服务端与服务端单元测试 |
| Unity | 2022.3.62f3 | 客户端，需在安装该版本的 Unity 编辑器中打开 `src/client/` |
| Node.js | ≥ 22.14 | 仅用于 semantic-release 配置检查 |

### 本机 SDK 位置

当前开发机将 .NET SDK 解压到 `D:\开源软件\.dotnet`（未写入系统全局 PATH）。使用前在当前终端设置：

```powershell
$env:DOTNET_ROOT="D:\开源软件\.dotnet"
$env:PATH="D:\开源软件\.dotnet;$env:PATH"
```

其他机器按常规方式安装 .NET 8 SDK 后，无需上述额外设置。

## 常用命令

在仓库根目录执行：

```powershell
# 构建整个服务端解决方案
dotnet build src/server/EsportsTrainingAnalysis.sln

# 运行服务端单元测试
dotnet test tests/Server.UnitTests/EsportsTrainingAnalysis.Server.UnitTests.csproj

# 启动服务端 API（默认监听 http://localhost:5080）
dotnet run --project src/server/Api/EsportsTrainingAnalysis.Api.csproj --urls http://localhost:5080

# 检查 semantic-release 配置语法
npm ci
npm run check:release-config
```

## 本次实测记录（2026-11-16，Windows）

- `dotnet build`：已成功生成，0 警告，0 错误。
- `dotnet test`：通过 31，失败 0，跳过 0。
- API 启动后对 `/api/standards`、`/api/auth/login`、`/api/sessions`、`/api/sessions`(历史)、`/api/leaderboards` 的请求返回符合预期：标准联网有效成绩为 `Valid` 并进全局榜；断网成绩为 `Local`，不进全局榜；历史记录保留全部 session。

## 目录结构

```text
src/
  client/                 Unity 客户端工程（2022.3.62f3）
    Assets/Scripts/Core/  可独立测试的客户端规则（指标、状态判定、护眼）
  server/
    Api/                  HTTP 控制器、异常中间件、启动配置
    Application/          用例处理器、DTO 映射、参数校验
    Domain/               领域模型、仓储接口、纯业务规则
    Infrastructure/       内存仓储实现（PostgreSQL + EF Core 为预留扩展点）
  shared/Contracts/       跨端枚举、错误码与请求/响应契约
tests/
  Server.UnitTests/       服务端规则与应用层单元测试
  Client.Tests/           客户端测试（待 Unity 测试工程落地）
  Integration.Tests/      跨模块集成测试（待持久化落地后补充）
```

## 尚未在本机验证的部分

- Unity 客户端场景、输入与 UI：本机未安装 Unity 编辑器，`Assets/Scripts/Core` 下的规则类需在 Unity 2022.3.62f3 中编译与运行验证。
- PostgreSQL 持久化：当前仓储为内存实现；EF Core 映射、迁移与集成测试待数据库环境落地后补充。
- 认证：当前登录为占位实现，密码哈希、令牌签发与鉴权中间件待落地。
