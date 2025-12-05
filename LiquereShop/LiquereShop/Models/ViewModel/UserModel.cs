using System.ComponentModel.DataAnnotations;

namespace LiquereShop.Models.ViewModel
{
    public class UserModel
    {
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Enter valid Email")]
        [Required(ErrorMessage = "Enter Valid data")]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int PhoneNumber { get; set; }

    }
}
