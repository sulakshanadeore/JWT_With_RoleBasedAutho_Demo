using System.ComponentModel.DataAnnotations;

namespace JWT_With_RoleBasedAutho_Demo.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required,MaxLength(50)]
        public string UserName { get; set; }
        [Required]
        public  string Password { get; set; }
        [Required]
        public string Role { get; set; }
    }
    
}
