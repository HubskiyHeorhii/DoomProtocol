using DoomProtocol.Application.Challenges.Commands.CreateChallenge;
using DoomProtocol.Application.Challenges.Commands.RegisterParticipant;
using DoomProtocol.Application.Challenges.Commands.OpenRegistration;
using DoomProtocol.Application.Challenges.Queries;
using Microsoft.AspNetCore.Mvc;

namespace DoomProtocol.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChallengesController : ControllerBase
{
    private readonly CreateChallengeHandler _createChallengeHandler;
    private readonly RegisterParticipantHandler _registerParticipantHandler;
    private readonly OpenRegistrationHandler _openRegistrationHandler;
    private readonly GetChallengeByIdQueryHandler _getChallengeByIdHandler;

    public ChallengesController(
        CreateChallengeHandler createChallengeHandler,
        RegisterParticipantHandler registerParticipantHandler,
        OpenRegistrationHandler openRegistrationHandler,
        GetChallengeByIdQueryHandler getChallengeByIdHandler)
    {
        _createChallengeHandler = createChallengeHandler;
        _registerParticipantHandler = registerParticipantHandler;
        _openRegistrationHandler = openRegistrationHandler;
        _getChallengeByIdHandler = getChallengeByIdHandler;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var challenge = await _getChallengeByIdHandler.Handle(id);

        if (challenge is null)
            return NotFound();

        return Ok(challenge);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateChallengeCommand command)
    {
        var challenge = await _createChallengeHandler.Handle(command);
        return Ok(challenge);
    }

    [HttpPost("{id:guid}/open-registration")]
    public async Task<IActionResult> OpenRegistration(Guid id)
    {
        await _openRegistrationHandler.Handle(
            new OpenRegistrationCommand(id));

        return NoContent();
    }

    [HttpPost("{id:guid}/participants")]
    public async Task<IActionResult> RegisterParticipant(
        Guid id,
        [FromBody] RegisterParticipantRequest request)
    {
        var command = new RegisterParticipantCommand(
            id,
            request.PlayerId);

        await _registerParticipantHandler.Handle(command);
        return NoContent();
    }
}

public record RegisterParticipantRequest(Guid PlayerId);
