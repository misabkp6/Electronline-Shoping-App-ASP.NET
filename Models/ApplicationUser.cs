using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ElectronyatShop.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }

    public string FullName => $"{ FirstName } { LastName }";

    [Required]
    public required string Address { get; set; }

    public ICollection<Order>? Orders { get; set; }
}