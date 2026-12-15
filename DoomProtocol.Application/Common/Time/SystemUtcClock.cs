namespace DoomProtocol.Application.Common.Time;

public class SystemUtcClock : IUtcClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
