using DoomProtocol.Domain.Common.Events;
using Microsoft.Extensions.DependencyInjection;

namespace DoomProtocol.Application.Common.Events;

public class DomainEventHandlerInvoker : IDomainEventHandlerInvoker
{
    private readonly IServiceProvider _serviceProvider;

    public DomainEventHandlerInvoker(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task InvokeAsync(IDomainEvent domainEvent)
    {
        var handlerType = typeof(IDomainEventHandler<>)
            .MakeGenericType(domainEvent.GetType());

        var handlers = _serviceProvider.GetServices(handlerType);
        var handleMethod = handlerType.GetMethod("Handle")!;

        foreach (var handler in handlers)
        {
            var task = (Task)handleMethod.Invoke(
                handler,
                new object[] { domainEvent })!;

            await task;
        }
    }
}
