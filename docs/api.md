# HTTP 接口契约

基础地址：`http://localhost:5080`。请求与响应均为 JSON，时间字段为 UTC epoch 毫秒。认证落地后，除登录外的接口均需在 `Authorization: Bearer <token>` 中携带凭证；当前骨架通过 `X-User-Id` 请求头标识用户，仅用于开发调试。

## 枚举取值

### TrainingMode（训练项目）

| 值 | 含义 |
| --- | --- |
| 0 | 九宫格固定靶 FixedTarget |
| 1 | 移动靶 MovingTarget |
| 2 | 反应靶 ReactionTarget |

### EndMode（结束方式）

| 值 | 含义 |
| --- | --- |
| 0 | 倒计时 Countdown（30–300 秒） |
| 1 | 目标数量 TargetCount（20–1000） |

### SessionStatus（session 状态）

| 值 | 含义 | 是否上传 | 是否全局排行 |
| --- | --- | --- | --- |
| 0 | InProgress 进行中 | — | — |
| 1 | Valid 有效成绩 | 是 | 是 |
| 2 | Local 本地成绩 | 联网后可上传 | 否（仅本地榜） |
| 3 | Invalid 无效成绩 | 否 | 否 |
| 4 | Uploaded 已上传 | 已完成 | 是 |

### LeaderboardMetric（排行榜指标）

| 值 | 指标 | 排序方向 |
| --- | --- | --- |
| 0 | TargetCount 目标数量 | 越高越前 |
| 1 | TrainingTime 训练用时 | 越低越前 |
| 2 | TotalClickFrequency 全部点击频率 | 越高越前 |
| 3 | ValidClickFrequency 有效点击频率 | 越高越前 |
| 4 | ValidClickRate 有效点击率 | 越高越前 |
| 5 | AverageReactionMs 平均反应耗时 | 越低越前 |
| 6 | CrosshairCoverage 准心覆盖率 | 越高越前 |

## 接口列表

### POST /api/auth/login

登录占位。请求体：

```json
{ "username": "alice", "password": "placeholder" }
```

响应 `200`：

```json
{ "userId": "835f67aee50a47e5a22ba0d653b5201a", "username": "alice", "token": "placeholder-token" }
```

> 待办：密码哈希校验与令牌签发；当前不校验凭证。

### GET /api/standards

获取三种训练项目的标准模式参数与版本（需求 8.1）。响应为 `StandardConfigDto[]`。

### POST /api/sessions

提交一次训练 session。服务端依据原始点击/反应/采样记录重算指标，并解析 session 状态（需求 6.2、10.1）。请求体 `SessionSubmissionDto`：

```json
{
  "config": {
    "mode": 0, "endMode": 0, "countdownSeconds": 60,
    "targetSizeRatio": 0.08, "areaX": 0.1, "areaY": 0.15,
    "areaWidth": 0.8, "areaHeight": 0.7,
    "isStandardMode": true, "standardConfigVersion": "std-1.0.0"
  },
  "startedMs": 0, "endedMs": 60000, "effectiveTrainingSeconds": 60,
  "wasPaused": false, "wasOnline": true,
  "clicks": [
    { "timestampMs": 1, "isValid": true, "x": 0.5, "y": 0.5 },
    { "timestampMs": 2, "isValid": true, "x": 0.4, "y": 0.4 },
    { "timestampMs": 3, "isValid": false, "x": 0.1, "y": 0.1 }
  ]
}
```

响应 `200` 返回 `SessionSummaryDto`；参数越界返回 `400` 与 `ApiError`。

### GET /api/sessions

按日期范围查询个人历史记录（需求 7.1）。查询参数：`from`、`to`（RFC3339 时间，可选）。响应为 `SessionSummaryDto[]`，按开始时间倒序。

### POST /api/sessions/{sessionId}/upload

手动上传本地成绩（需求 7.3）。无效 session 返回 `409`；上传成功后状态置为 `Uploaded`。

### GET /api/leaderboards

查询分项排行榜。查询参数：`mode`（TrainingMode）、`metric`（LeaderboardMetric）。响应为 `LeaderboardEntryDto[]`，并列成绩同名次、其后名次顺延（决策 7）。

## 错误响应

```json
{ "code": 1, "message": "请求参数校验失败。", "details": { "countdownSeconds": ["倒计时模式时长须在 30–300 秒之间。"] } }
```

| HTTP 状态码 | ErrorCode | 场景 |
| --- | --- | --- |
| 400 | ValidationFailed | 参数校验失败 |
| 401 | Unauthorized | 未认证（待认证落地） |
| 404 | NotFound | 记录不存在 |
| 409 | InvalidSessionState | 当前状态不允许该操作（如上传无效 session） |
| 500 | Unknown | 未分类服务端错误 |
