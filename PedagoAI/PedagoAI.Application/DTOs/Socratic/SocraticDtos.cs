namespace PedagoAI.Application.DTOs.Socratic;

public class StartSocraticSessionRequestDto
{
    public Guid ClassroomId { get; set; }
    public string TopicContext { get; set; } = string.Empty;
    public string InitialQuestion { get; set; } = string.Empty;
}

public class SendSocraticMessageRequestDto
{
    public string MessageText { get; set; } = string.Empty;
}

public class SocraticMessageDto
{
    public Guid Id { get; set; }
    public string SenderRole { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
    public string? GuidingQuestion { get; set; }
    public int? HintLevel { get; set; }
    public bool OffTopicDetected { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SocraticSessionDto
{
    public Guid Id { get; set; }
    public Guid ClassroomId { get; set; }
    public string ClassroomName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string TopicContext { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime LastMessageAt { get; set; }
    public bool IsClosed { get; set; }
    public int MessageCount { get; set; }
    public bool IsFallback { get; set; }
    public string? ModelName { get; set; }
    public List<SocraticMessageDto> Messages { get; set; } = new();
}
