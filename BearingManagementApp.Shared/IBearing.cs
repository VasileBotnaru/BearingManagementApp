namespace BearingManagementApp.Shared
{
    public interface IBearing
    {
        Guid Id { get; set; }
        string Name { get; set; }
        BearingType Type { get; set; }
        string Manufacturer { get; set; }
        double? Size { get; set; }
        DateTime CreatedAt { get; set; }
        DateTime UpdatedAt { get; set; }
    }
}
