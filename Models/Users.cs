using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminDashboard_UI.Models
{

    [Table("Users")]
    public class Users
    {
        
        [Key]
        public int UserId { get; set; }
        [MaxLength(40)]
        public string? Name { get; set; } //Nullable 
        [MaxLength(40)]
        public string? Email { get; set; }//Nullable
        [MaxLength(20)]
        public string? Role { get; set; }   //Nullable
        public string? Password { get; set; }

    }
}
