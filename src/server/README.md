# 服务端

ASP.NET Core（.NET 8）模块化单体方案，解决方案位于 `src/server/EsportsTrainingAnalysis.sln`。

```text
Api/             HTTP 控制器、异常中间件、启动与 DI 配置
Application/     用例处理器、DTO 映射、参数校验
Domain/          领域实体、仓储接口、纯业务规则
Infrastructure/  内存仓储实现；PostgreSQL + EF Core 为预留扩展点
```

## 运行

```powershell
dotnet run --project Api/EsportsTrainingAnalysis.Api.csproj --urls http://localhost:5080
```

## 测试

```powershell
dotnet test ../../tests/Server.UnitTests/EsportsTrainingAnalysis.Server.UnitTests.csproj
```

接口清单见 [`docs/api.md`](../../docs/api.md)，分层与依赖方向见 [`docs/architecture.md`](../../docs/architecture.md)。
