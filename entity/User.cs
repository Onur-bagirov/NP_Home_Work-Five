using System.ComponentModel.DataAnnotations;
using UserOne.entity;
namespace _User_One_.entity
{
    public class User : BaseEntities
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [MaxLength(100)]
        public string Surname { get; set; }
        [Required]
        [MaxLength(200)]
        public string Username { get; set; }
        [Required]
        [MaxLength(500)]
        public string Email { get; set; }
        [Required]
        [MaxLength(500)]
        public string Password { get; set; }
    }
}
