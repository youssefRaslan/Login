using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace UsersApp.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }

    }
}
