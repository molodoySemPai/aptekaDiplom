using System.ComponentModel.DataAnnotations;

namespace aptekaDiplom.Models;

public class Medicine
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название препарата")]
    [Display(Name = "Название препарата")]
    public string Name { get; set; }

    [Display(Name = "Действующее вещество")]
    public string ActiveSubstance { get; set; }

    [Display(Name = "Описание")]
    public string Description { get; set; }

    [Display(Name = "Инструкция по применению")]
    public string Instructions { get; set; }

    [Required(ErrorMessage = "Введите цену")]
    [Range(0, 100000, ErrorMessage = "Цена должна быть от 0 до 100000")]
    [Display(Name = "Цена")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Введите количество на складе")]
    [Range(0, 10000, ErrorMessage = "Количество должно быть от 0 до 10000")]
    [Display(Name = "Количество на складе")]
    public int StockQuantity { get; set; }

    [Display(Name = "Категория")]
    public int? CategoryId { get; set; }

    [Display(Name = "Изображение")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Требуется рецепт")]
    public bool IsPrescriptionRequired { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Навигационные свойства
    public virtual Category Category { get; set; }
    public virtual ICollection<CartItem> CartItems { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; }
}