using System.ComponentModel.DataAnnotations;

namespace server.Models.Users;

public class ChangePasswordRequest
{
    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}
