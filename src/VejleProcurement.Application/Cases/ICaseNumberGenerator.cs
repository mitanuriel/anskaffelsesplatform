namespace VejleProcurement.Application.Cases;

public interface ICaseNumberGenerator
{
    string Create(DateTimeOffset createdAtUtc);
}

public sealed class GuidCaseNumberGenerator : ICaseNumberGenerator
{
    public string Create(DateTimeOffset createdAtUtc)
        => $"VK-{createdAtUtc:yyyy}-{Guid.NewGuid():N}".ToUpperInvariant();
}
