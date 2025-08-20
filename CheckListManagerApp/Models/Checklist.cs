using System.ComponentModel.DataAnnotations;

namespace CheckListManagerApp.Models
{
    public class Checklist
    {
        [Key]
        public int Id { get; set; }
        public string CreatedByUserId { get; set; }
        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        [Required]
        public string Name { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        public bool IsCompleted { get; set; } = false;

    }
}
