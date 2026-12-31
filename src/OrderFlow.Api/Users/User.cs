using System.ComponentModel.DataAnnotations;   
using Microsoft.EntityFrameworkCore;          

namespace OrderFlow.Api.Users;                 

[Index(nameof(Email), IsUnique = true)]         
public class User
{
    public int Id { get; init; }               

    [MaxLength(200)]                           
    public string Email { get; init; } = null!;  

    [MaxLength(200)]
    public string PasswordHash { get; set; } = null!;   
}