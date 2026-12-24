using System.ComponentModel.DataAnnotations;

namespace MVC_project.Models.Session
{
    public class EditSessionViewModel
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Description must be between 2 and 200 characters")]
        public string Description { get; set; } = default!;

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a trainer.")]
        public int TrainerId { get; set; }

        [DataType(DataType.DateTime)]
        [Required(ErrorMessage = "Start Date must be specified")]
        public DateTime StartDate { get; set; }
        [DataType(DataType.DateTime)]
        [Required(ErrorMessage = "End Date must be specified")]
        public DateTime EndDate { get; set; }
    }
}
