namespace Dashboard.API.DataAccess.DTOs.Request
{
    public class CinemaUpdateRequest
    {
        public string Name { get; set; } = string.Empty;
        public IFormFile? File { get; set; } 
    }
}
