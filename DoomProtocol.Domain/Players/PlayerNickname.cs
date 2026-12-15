namespace DoomProtocol.Domain.Players;

public sealed record PlayerNickname
{
    public string Value { get; }

    private PlayerNickname(string value)
    {
        Value = value;
    }

    public static PlayerNickname Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Nickname cannot be empty.");

        value = value.Trim();

        if (value.Length < 3 || value.Length > 30)
            throw new ArgumentException(
                "Nickname must contain between 3 and 30 characters.");

        return new PlayerNickname(value);
    }

    public override string ToString() => Value;
}