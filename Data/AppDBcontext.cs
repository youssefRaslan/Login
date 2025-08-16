using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UsersApp.Models;

public class AppDBcontext : IdentityDbContext<Users>
{
    public AppDBcontext(DbContextOptions<AppDBcontext> options) : base(options)
    {
    }
}
