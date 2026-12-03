using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RotationTracker.Domain;

namespace RotationTracker.Infrastructure;

public sealed class NameConverter() : ValueConverter<Name, string>(name => name.Value, value => Load(value))
{
    // Stored names passed Name.Create when they were saved.
    private static Name Load(string value)
    {
        return (Name)Name.Create(value).Value!;
    }
}
