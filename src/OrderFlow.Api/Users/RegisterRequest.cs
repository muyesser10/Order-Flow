using System.ComponentModel.DataAnnotations;

namespace OrderFlow.Api.Users;

public record RegisterRequest(
    [property: Required(ErrorMessage = "Email is required."),               
               EmailAddress(ErrorMessage = "Email is not valid."),          
               MaxLength(200, ErrorMessage = "Email must be at most 200 characters.")]  
    string Email,

    [property: Required(ErrorMessage = "Password is required."),            
               MinLength(8, ErrorMessage = "Password must be at least 8 characters."), 
               MaxLength(100, ErrorMessage = "Password must be at most 100 characters.")]
    string Password);