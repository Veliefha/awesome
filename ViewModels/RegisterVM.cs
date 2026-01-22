using System.ComponentModel.DataAnnotations;

namespace Awesome.ViewModels
{
    public class RegisterVM
    {
        [MaxLength(20,ErrorMessage ="Name cannot be longer than 20 symbols")]
        public string Name { get; set; }
        public string UserName { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password)]
        public string ConfirmPassword { get; set; }
        
    }
}
