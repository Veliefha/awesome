using Microsoft.AspNetCore.Identity;

namespace Awesome.Models
{
    public class AppUser : IdentityUser
    {
        public string Name {  get; set; }
    }
}
