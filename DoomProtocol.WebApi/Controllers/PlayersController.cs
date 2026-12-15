
using DoomProtocol.Application.Players.Commands.RegisterPlayer;
using DoomProtocol.Application.Players.Commands.ChangePlayerNickname;
using Microsoft.AspNetCore.Mvc;

namespace DoomProtocol.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly RegisterPlayerHandler _registerPlayerHandler;
    private readonly ChangePlayerNicknameHandler _changeNicknameHandler;

    public PlayersController(
        RegisterPlayerHandler registerPlayerHandler,
        ChangePlayerNicknameHandler changeNicknameHandler)
    {
        _registerPlayerHandler = registerPlayerHandler;
        _changeNicknameHandler = changeNicknameHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Register(
        [FromBody] RegisterPlayerCommand command)
    {
        var player = await _registerPlayerHandler.Handle(command);

        return CreatedAtAction(
            nameof(Register),
            new { id = player.Id },
            player);
    }

    [HttpPut("{id:guid}/nickname")]
    public async Task<IActionResult> ChangeNickname(
        Guid id,
        [FromBody] ChangeNicknameRequest request)
    {
        var command = new ChangePlayerNicknameCommand(
            id,
            request.NewNickname);

        var player = await _changeNicknameHandler.Handle(command);

        return Ok(player);
    }
}

public record ChangeNicknameRequest(string NewNickname);
