# 部署配置

存放本地开发环境、数据库初始化和部署配置。敏感值通过本地环境变量、用户机密或未纳入版本控制的配置文件提供；提交可复制的示例配置时使用占位值。

## 文件

- `.env.example`：环境变量示例，复制为 `.env` 后填入真实值；`.env` 已在 `.gitignore` 中排除。
- `src/server/Api/appsettings.json`：服务端基础配置；本地连接串覆盖项 `appsettings.Local.json` 不纳入版本控制。

## 本地开发（内存仓储模式）

当前服务端使用内存仓储，不依赖 PostgreSQL 即可启动与跑通接口：

```powershell
dotnet run --project src/server/Api/EsportsTrainingAnalysis.Api.csproj --urls http://localhost:5080
```

## PostgreSQL（预留）

持久化切换到 PostgreSQL 时，需补充：

- EF Core 实体映射与数据库迁移；
- 连接串从 `ConnectionStrings:Postgres` 读取；
- 集成测试使用独立测试数据库或容器；
- 容器编排与初始化脚本放入本目录。
