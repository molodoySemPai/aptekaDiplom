using Microsoft.AspNetCore.Identity;

namespace aptekaDiplom.Models;

public class ApplicationUser : IdentityUser
{
    public DateTime DateOfBirth { get; set; }
    public DateTime RegistrationDate { get; set; } = DateTime.Now;

    // Навигационные свойства
    public virtual Cart Cart { get; set; }
    public virtual ICollection<Order> Orders { get; set; }
}