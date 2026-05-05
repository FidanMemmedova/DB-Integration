using System.ComponentModel.DataAnnotations;

namespace _4may2026_MVC_Task2.Models
{
    public class Trainer:BaseModel
    {
        [Required]
        public string ImageURL { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        [MaxLength(30)]
        public string Name { get; set; }
        [Required]
        public string Position { get; set; }
    }
}
