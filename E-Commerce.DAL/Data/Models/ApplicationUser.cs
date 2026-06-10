using Microsoft.AspNetCore.Identity;

namespace E_Commerce.DAL
{
    public class ApplicationUser : IdentityUser
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        public Cart? Cart { get; set; }
    }
}
