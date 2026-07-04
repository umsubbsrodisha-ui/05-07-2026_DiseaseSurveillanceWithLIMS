namespace Surveillance.Application.DTOs;

public class ChatUserDto
{
    public string UserId { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int? FacilityId { get; set; }
}
