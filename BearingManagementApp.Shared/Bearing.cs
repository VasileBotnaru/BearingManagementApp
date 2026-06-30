using System.ComponentModel.DataAnnotations;

namespace BearingManagementApp.Shared
{
    public class Bearing : IBearing
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Please enter a name.")]
        [MinLength(2)]
        [MaxLength(256)]
        public string Name { get; set; } = string.Empty;
        [EnumDataType(typeof(BearingType), ErrorMessage = "Please select a bearing type.")]
        public BearingType Type { get; set; }
        [Required(ErrorMessage = "Please enter a manufacturer.")]
        [MinLength(2)]
        [MaxLength(256)]
        public string Manufacturer { get; set; } = string.Empty;
        [Range(0, double.MaxValue, ErrorMessage = "Size must be a positive number.")]
        public double? Size { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
