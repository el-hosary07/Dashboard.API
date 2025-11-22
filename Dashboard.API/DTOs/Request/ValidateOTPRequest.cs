using System.ComponentModel.DataAnnotations;
namespace Dashboard.API.DOTs.Request
{
    public class ValidateOTPRequest
    {
        public int Id { get; set; }

        [Required]
        public string OTP { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
    }
}
