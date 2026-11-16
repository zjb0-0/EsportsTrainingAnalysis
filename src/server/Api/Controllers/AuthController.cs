using EsportsTrainingAnalysis.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EsportsTrainingAnalysis.Api.Controllers;

/// <summary>认证接口（骨架）。完整密码哈希、凭证校验与令牌签发在认证基础设施落地时补充。</summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    /// <summary>登录占位：当前返回固定响应，不校验凭证。</summary>
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        // TODO(authentication): 接入密码哈希校验与令牌签发；禁止在日志与响应中返回明文密码。
        if (string.IsNullOrWhiteSpace(request.Username))
        {
            return BadRequest(new ApiError
            {
                Code = ErrorCode.ValidationFailed,
                Message = "用户名不能为空。"
            });
        }

        return Ok(new LoginResponse
        {
            UserId = Guid.NewGuid().ToString("N"),
            Username = request.Username,
            Token = "placeholder-token"
        });
    }
}
