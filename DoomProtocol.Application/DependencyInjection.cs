using DoomProtocol.Application.Common.Events;
using DoomProtocol.Application.Common.Time;
using DoomProtocol.Application.Players.Commands.RegisterPlayer;
using DoomProtocol.Application.Players.Commands.ChangePlayerNickname;
using DoomProtocol.Application.Players.EventHandlers;
using DoomProtocol.Application.Challenges.Commands.CreateChallenge;
using DoomProtocol.Application.Challenges.Commands.RegisterParticipant;
using DoomProtocol.Application.Challenges.Commands.OpenRegistration;
using DoomProtocol.Application.Challenges.EventHandlers;
using DoomProtocol.Application.Challenges.Validation;
using DoomProtocol.Application.Challenges.Queries;
using DoomProtocol.Domain.Players.Events;
using DoomProtocol.Domain.Challenges.Events;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace DoomProtocol.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<RegisterPlayerHandler>();
        services.AddScoped<ChangePlayerNicknameHandler>();
        services.AddScoped<CreateChallengeHandler>();
        services.AddScoped<RegisterParticipantHandler>();
        services.AddScoped<OpenRegistrationHandler>();
        services.AddScoped<GetChallengeByIdQueryHandler>();

        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<IDomainEventHandlerInvoker, DomainEventHandlerInvoker>();

        services.AddSingleton<IUtcClock, SystemUtcClock>();

        services.AddScoped<
            IDomainEventHandler<PlayerRegisteredEvent>,
            PlayerRegisteredEventHandler>();

        services.AddScoped<
            IDomainEventHandler<PlayerJoinedChallengeEvent>,
            PlayerJoinedChallengeEventHandler>();

        services.AddValidatorsFromAssemblyContaining<CreateChallengeCommandValidator>();

        return services;
    }
}
