namespace Amsberg_digital_universe.Domain.Common.Storage;

public static class StorageKeyGenerator
{
    public static string Create(string subFolder, Guid profileId, string? postfix = "")
        => $"{subFolder}/{profileId}/{Guid.CreateVersion7()}";
}