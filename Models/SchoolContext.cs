using Microsoft.EntityFrameworkCore;

namespace JWT_With_RoleBasedAutho_Demo.Models
{
    public class SchoolContext:DbContext
    {
        public SchoolContext(DbContextOptions<SchoolContext> options):base(options) 
        {
                
        }
        public DbSet<User> Users { get; set; }

    }
}
