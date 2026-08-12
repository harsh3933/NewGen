using System.ComponentModel.DataAnnotations;

namespace CRUD_Using_Repository.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public int Pincode { get; set; }
        public bool IsActive { get; set; }

    }
}
