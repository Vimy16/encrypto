using Encrypto.Business.Hashing.Bcrypt;
using Encrypto.DTOs.Hashing.Bcrypt;
using Microsoft.AspNetCore.Mvc;

namespace Encrypto.Controllers.Hashing.Bcrypt;

[ApiController]
[Route("api/bcrypt")]
public sealed class BcryptController : ControllerBase
{
    private readonly IBcryptHasher _hasher;

    public BcryptController(IBcryptHasher hasher)
    {
        _hasher = hasher;
    }

    [HttpPost("hash")]
    [ProducesResponseType<BcryptHashResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<BcryptHashResponse> Hash([FromBody] BcryptHashRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Value))
        {
            return BadRequest(new { error = "Value is required." });
        }

        return Ok(new BcryptHashResponse(_hasher.Hash(request.Value)));
    }

    [HttpPost("verify")]
    [ProducesResponseType<BcryptVerifyResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<BcryptVerifyResponse> Verify([FromBody] BcryptVerifyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Value))
        {
            return BadRequest(new { error = "Value is required." });
        }

        if (string.IsNullOrWhiteSpace(request.Hash))
        {
            return BadRequest(new { error = "Hash is required." });
        }

        return Ok(new BcryptVerifyResponse(_hasher.Verify(request.Value, request.Hash)));
    }
}
