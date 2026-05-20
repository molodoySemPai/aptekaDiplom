using System.ComponentModel.DataAnnotations;

namespace aptekaDiplom.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название категории")]
    [Display(Name = "Название категории")]
    public string Name { get; set; }

    [Display(Name = "Описание")]
    public string Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Навигационное свойство
    public virtual ICollection<Medicine> Medicines { get; set; }
}