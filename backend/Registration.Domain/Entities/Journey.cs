using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Registration.Domain.Entities
{
    public class Journey
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int JourneyId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Journey name must be between 3 and 100 characters.")]
        public required string JourneyName { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters.")]
        public required string JourneyDescription { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Destination must be between 2 and 50 characters.")]
        public required string Destination { get; set; }

        [Required]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationInDays { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Budget must be a positive number.")]
        public decimal Budget { get; set; }
    }
} 