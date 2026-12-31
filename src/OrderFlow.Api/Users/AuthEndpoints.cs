using Microsoft.AspNetCore.Http.HttpResults;  
using Microsoft.AspNetCore.Identity;           
using Microsoft.EntityFrameworkCore;           
using OrderFlow.Api.Data;                      

namespace OrderFlow.Api.Users;

public static class AuthEndpoints
{
    public static void Map(WebApplication app)
    {
        var auth = app.MapGroup("/auth").WithTags("Auth");              
        auth.MapPost("/register", Register).ProducesValidationProblem(); 
    }

    private static async Task<Results<Created, Conflict>> Register(     
        RegisterRequest request,            
        OrderFlowDbContext db,              
        IPasswordHasher<User> hasher)       
    {
        
        var emailTaken = await db.Users.AnyAsync(u => u.Email == request.Email);
        if (emailTaken)
            return TypedResults.Conflict();                                  

        
        var user = new User { Email = request.Email };

        
        user.PasswordHash = hasher.HashPassword(user, request.Password);     

        
        db.Users.Add(user);                                             
        await db.SaveChangesAsync();                                    

       
        return TypedResults.Created();
    }
}