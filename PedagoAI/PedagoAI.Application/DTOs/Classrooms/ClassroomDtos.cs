namespace PedagoAI.Application.DTOs.Classrooms;

public class CreateClassroomRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSocraticAssistantEnabled { get; set; }
}

public class UpdateClassroomRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSocraticAssistantEnabled { get; set; }
}

public class JoinClassroomRequestDto
{
    public string JoinCode { get; set; } = string.Empty;
}

public class ClassroomSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? JoinCode { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public int StudentCount { get; set; }
    public bool IsSocraticAssistantEnabled { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ClassroomDetailDto : ClassroomSummaryDto
{
    public DateTime? UpdatedAt { get; set; }
}

public class ClassroomStudentDto
{
    public Guid StudentId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime EnrolledAt { get; set; }
}

public class RegenerateJoinCodeResponseDto
{
    public Guid ClassroomId { get; set; }
    public string JoinCode { get; set; } = string.Empty;
}
