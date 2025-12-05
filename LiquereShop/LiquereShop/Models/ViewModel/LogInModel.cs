using System.ComponentModel.DataAnnotations;

namespace LiquereShop.Models.ViewModel
{
    public class LogInModel
    {
        [StringLength(30,MinimumLength =5,ErrorMessage ="Enter valid Email")]
        [Required(ErrorMessage ="Enter Valid data")]
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
