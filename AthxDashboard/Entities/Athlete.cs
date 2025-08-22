using System.ComponentModel.DataAnnotations;

namespace AthxDashboard.Entities
{
    public class Athlete
    {
        // Datos basicos
        public int Id { get; set; }
        [Required]
        public required string Name { get; set; }
        [Required]
        public required string Mail { get; set; }
        [Required]
        public required string User { get; set; }
        [Required]
        public required List<string> Sports { get; set; } = new List<string>();

        // Datos fisicos

        public int? Age { get; set; }
        public string? Gender { get; set; }
        public int? Height { get; set; }
        public decimal? Weight { get; set; }

        // Datos Logros

        public PersonalRecords? PersonalRecords { get; set; }
    }
}
