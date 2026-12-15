namespace DoomProtocol.Application.Common.Time;

public interface IUtcClock
{
    DateTime UtcNow { get; }
}
