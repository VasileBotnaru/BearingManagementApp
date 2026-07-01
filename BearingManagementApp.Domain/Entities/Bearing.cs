using BearingManagementApp.Domain.Enums;

namespace BearingManagementApp.Domain.Entities;

/// <summary>
/// Bearing Aggregate Root
/// Represents a bearing in the domain model.
/// </summary>
public class Bearing : IAggregatedRoot
{
    // Property-only constructor for EF Core
    private Bearing() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public BearingType Type { get; private set; }
    public string Manufacturer { get; private set; } = string.Empty;
    public double? Size { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static Bearing Create(Guid id, string name, BearingType type, string manufacturer, double? size, DateTime createdAt, DateTime updatedAt)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Bearing name cannot be empty.", nameof(name));

        if (size is not null && size <= 0)
            throw new ArgumentException("Bearing size must be greater than zero.", nameof(size));

        if (string.IsNullOrWhiteSpace(manufacturer))
            throw new ArgumentException("Manufacturer cannot be empty.", nameof(manufacturer));

        return new Bearing
        {
            Id = id,
            Name = name,
            Type = type,
            Manufacturer = manufacturer,
            Size = size,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };
    }

    public void Update(string name, BearingType type, string manufacturer, double? size)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Bearing name cannot be empty.", nameof(name));

        if (size is not null && size <= 0)
            throw new ArgumentException("Bearing size must be greater than zero.", nameof(size));

        if (string.IsNullOrWhiteSpace(manufacturer))
            throw new ArgumentException("Manufacturer cannot be empty.", nameof(manufacturer));

        Name = name;
        Type = type;
        Manufacturer = manufacturer;
        Size = size;
        UpdatedAt = DateTime.UtcNow;
    }
}
