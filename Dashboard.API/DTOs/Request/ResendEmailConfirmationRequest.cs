using System.ComponentModel.DataAnnotations;
namespace Dashboard.API.DOTs.Request
{
    public class ResendEmailConfirmationRequest
    {
        public int Id { get; set; }

        [Required]
        public string UserNameOREmail { get; set; } = string.Empty;
    }
}
