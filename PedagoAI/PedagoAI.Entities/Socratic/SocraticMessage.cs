using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Entities.Socratic;

public class SocraticMessage : BaseEntity
{
    public Guid SocraticSessionId { get; set; }
    public SocraticSenderRole SenderRole { get; set; }
    public string MessageText { get; set; } = string.Empty;
    public string? GuidingQuestion { get; set; }
    public int? HintLevel { get; set; }
    public bool OffTopicDetected { get; set; }

    public SocraticSession? SocraticSession { get; set; }
}
