using System.ComponentModel.DataAnnotations;

namespace server.Models.Users;

public class UpdateUserRequest
{
    [Required]
    [StringLength(100)]
    public string UserName { get; set; } = string.Empty;

    [Phone]
    [StringLength(15)]
    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; } = true;
}
