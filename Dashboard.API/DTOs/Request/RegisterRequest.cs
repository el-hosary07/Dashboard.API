using System.ComponentModel.DataAnnotations;

namespace Dashboard.API.DOTs.Request
{
    public class RegisterRequest
    {
        
        [Required]
        public string Name { get; set; } = String.Empty;
        [Required]
        public string UserName { get; set; } = String.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = String.Empty;
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = String.Empty;
        [Required, DataType(DataType.Password), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = String.Empty;
    }
}
