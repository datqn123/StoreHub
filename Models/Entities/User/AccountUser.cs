using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Managament.Models.Entities
{
    [Table("user_account")]
    public class AccountUser
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("password")]
        [Required]
        public string Password { get; set; } = string.Empty;

        [Column("role")]
        public string Role { get; set; } = "User"; 

        [Column("email")]
        public string? Email { get; set; }

        public UserProfile? UserProfile { get; set; }
    }
}
