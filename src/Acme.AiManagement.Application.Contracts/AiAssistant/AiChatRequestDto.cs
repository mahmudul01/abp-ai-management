using System.ComponentModel.DataAnnotations;

namespace Acme.AiManagement.AiAssistant;

public class AiChatRequestDto
{
    [Required]
    [StringLength(8000)]
    public string Message { get; set; } = string.Empty;
}
