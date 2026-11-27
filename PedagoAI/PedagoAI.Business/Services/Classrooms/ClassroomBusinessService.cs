using System.Security.Cryptography;
using PedagoAI.Business.Common;
using PedagoAI.DataAccess.Repositories;
using PedagoAI.DataAccess.UnitOfWork;
using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;

namespace PedagoAI.Business.Services.Classrooms;

public class ClassroomBusinessService : IClassroomBusinessService
{
    private const string JoinCodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int JoinCodeLength = 8;

    private readonly IClassroomRepository _classroomRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ClassroomBusinessService(IClassroomRepository classroomRepository, IUnitOfWork unitOfWork)
    {
        _classroomRepository = classroomRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BusinessResult<Classroom>> CreateAsync(
        Guid teacherId,
        string name,
        string subject,
        string gradeLevel,
        string? description,
        bool isSocraticAssistantEnabled,
        CancellationToken cancellationToken = default)
    {
        var joinCode = await GenerateUniqueJoinCodeAsync(cancellationToken);

        var classroom = new Classroom
        {
            Id = Guid.NewGuid(),
            TeacherId = teacherId,
            Name = name.Trim(),
            Subject = subject.Trim(),
            GradeLevel = gradeLevel.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            JoinCode = joinCode,
            IsSocraticAssistantEnabled = isSocraticAssistantEnabled,
            IsArchived = false
        };

        await _classroomRepository.AddAsync(classroom, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _classroomRepository.GetDetailByIdAsync(classroom.Id, cancellationToken) ?? classroom;
        return BusinessResult<Classroom>.Success(created, 201, "Sınıf başarıyla oluşturuldu.");
    }

    public async Task<BusinessResult<IReadOnlyList<Classroom>>> GetMyClassroomsAsync(
        Guid userId,
        string role,
        bool includeArchived,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            var teacherClassrooms = await _classroomRepository.GetByTeacherIdAsync(userId, includeArchived, cancellationToken);
            return BusinessResult<IReadOnlyList<Classroom>>.Success(teacherClassrooms);
        }

        if (string.Equals(role, AppRoles.Student, StringComparison.OrdinalIgnoreCase))
        {
            var studentClassrooms = await _classroomRepository.GetByStudentIdAsync(userId, cancellationToken);
            return BusinessResult<IReadOnlyList<Classroom>>.Success(studentClassrooms);
        }

        return BusinessResult<IReadOnlyList<Classroom>>.Failure(
            403,
            "FORBIDDEN_ACCESS",
            "Bu işlem için yetkiniz bulunmuyor.");
    }

    public async Task<BusinessResult<Classroom>> GetDetailAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetDetailByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
        {
            return BusinessResult<Classroom>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");
        }

        if (string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            if (classroom.TeacherId != userId)
            {
                return BusinessResult<Classroom>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa erişim yetkiniz yok.");
            }

            return BusinessResult<Classroom>.Success(classroom);
        }

        if (string.Equals(role, AppRoles.Student, StringComparison.OrdinalIgnoreCase))
        {
            var isMember = !classroom.IsArchived && classroom.Members.Any(m => m.StudentId == userId && m.IsActive);
            if (!isMember)
            {
                return BusinessResult<Classroom>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa kayıtlı değilsiniz.");
            }

            return BusinessResult<Classroom>.Success(classroom);
        }

        return BusinessResult<Classroom>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa erişim yetkiniz yok.");
    }

    public async Task<BusinessResult<Classroom>> UpdateAsync(
        Guid classroomId,
        Guid teacherId,
        string name,
        string subject,
        string gradeLevel,
        string? description,
        bool isSocraticAssistantEnabled,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetDetailByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
        {
            return BusinessResult<Classroom>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");
        }

        if (classroom.TeacherId != teacherId)
        {
            return BusinessResult<Classroom>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi sınıflarınızı düzenleyebilirsiniz.");
        }

        if (classroom.IsArchived)
        {
            return BusinessResult<Classroom>.Failure(400, "CLASSROOM_ARCHIVED", "Arşivlenmiş bir sınıf düzenlenemez.");
        }

        classroom.Name = name.Trim();
        classroom.Subject = subject.Trim();
        classroom.GradeLevel = gradeLevel.Trim();
        classroom.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        classroom.IsSocraticAssistantEnabled = isSocraticAssistantEnabled;

        _classroomRepository.Update(classroom);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<Classroom>.Success(classroom, 200, "Sınıf bilgileri güncellendi.");
    }

    public async Task<BusinessResult<bool>> ArchiveAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
        {
            return BusinessResult<bool>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");
        }

        if (classroom.TeacherId != teacherId)
        {
            return BusinessResult<bool>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi sınıflarınızı arşivleyebilirsiniz.");
        }

        if (classroom.IsArchived)
        {
            return BusinessResult<bool>.Success(true, 200, "Sınıf zaten arşivlenmiş.");
        }

        classroom.IsArchived = true;
        _classroomRepository.Update(classroom);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<bool>.Success(true, 200, "Sınıf başarıyla arşivlendi.");
    }

    public async Task<BusinessResult<string>> RegenerateJoinCodeAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
        {
            return BusinessResult<string>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");
        }

        if (classroom.TeacherId != teacherId)
        {
            return BusinessResult<string>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi sınıflarınızın katılım kodunu yenileyebilirsiniz.");
        }

        if (classroom.IsArchived)
        {
            return BusinessResult<string>.Failure(400, "CLASSROOM_ARCHIVED", "Arşivlenmiş bir sınıfın katılım kodu yenilenemez.");
        }

        classroom.JoinCode = await GenerateUniqueJoinCodeAsync(cancellationToken);
        _classroomRepository.Update(classroom);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<string>.Success(classroom.JoinCode, 200, "Katılım kodu yenilendi.");
    }

    public async Task<BusinessResult<Classroom>> JoinByCodeAsync(
        Guid studentId,
        string joinCode,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = joinCode.Trim().ToUpperInvariant();
        var classroom = await _classroomRepository.GetByJoinCodeAsync(normalizedCode, cancellationToken);
        if (classroom is null)
        {
            return BusinessResult<Classroom>.Failure(404, "CLASSROOM_NOT_FOUND", "Bu katılım koduna ait aktif bir sınıf bulunamadı.");
        }

        if (classroom.IsArchived)
        {
            return BusinessResult<Classroom>.Failure(400, "CLASSROOM_ARCHIVED", "Bu sınıf arşivlendiği için yeni kayıt kabul edilmiyor.");
        }

        var existingMembership = await _classroomRepository.GetMemberAsync(classroom.Id, studentId, cancellationToken);
        if (existingMembership is not null)
        {
            if (existingMembership.IsActive)
            {
                return BusinessResult<Classroom>.Failure(409, "ALREADY_ENROLLED", "Bu sınıfa zaten kayıtlısınız.");
            }

            existingMembership.IsActive = true;
            existingMembership.EnrolledAt = DateTime.UtcNow;
            _classroomRepository.UpdateMember(existingMembership);
        }
        else
        {
            var member = new ClassroomMember
            {
                Id = Guid.NewGuid(),
                ClassroomId = classroom.Id,
                StudentId = studentId,
                EnrolledAt = DateTime.UtcNow,
                IsActive = true
            };
            await _classroomRepository.AddMemberAsync(member, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _classroomRepository.GetDetailByIdAsync(classroom.Id, cancellationToken) ?? classroom;
        return BusinessResult<Classroom>.Success(updated, 200, "Sınıfa başarıyla katıldınız.");
    }

    public async Task<BusinessResult<IReadOnlyList<ClassroomMember>>> GetStudentsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
        {
            return BusinessResult<IReadOnlyList<ClassroomMember>>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");
        }

        if (classroom.TeacherId != teacherId)
        {
            return BusinessResult<IReadOnlyList<ClassroomMember>>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi sınıflarınızın öğrenci listesini görebilirsiniz.");
        }

        var members = await _classroomRepository.GetActiveMembersAsync(classroomId, cancellationToken);
        return BusinessResult<IReadOnlyList<ClassroomMember>>.Success(members);
    }

    public async Task<BusinessResult<bool>> RemoveStudentAsync(
        Guid classroomId,
        Guid studentId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
        {
            return BusinessResult<bool>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");
        }

        if (classroom.TeacherId != teacherId)
        {
            return BusinessResult<bool>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi sınıflarınızdan öğrenci çıkarabilirsiniz.");
        }

        var membership = await _classroomRepository.GetMemberAsync(classroomId, studentId, cancellationToken);
        if (membership is null || !membership.IsActive)
        {
            return BusinessResult<bool>.Failure(404, "MEMBER_NOT_FOUND", "Öğrenci bu sınıfta aktif olarak kayıtlı değil.");
        }

        membership.IsActive = false;
        _classroomRepository.UpdateMember(membership);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<bool>.Success(true, 200, "Öğrenci sınıftan çıkarıldı.");
    }

    private async Task<string> GenerateUniqueJoinCodeAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var code = CreateRandomCode();
            if (!await _classroomRepository.JoinCodeExistsAsync(code, cancellationToken))
            {
                return code;
            }
        }

        throw new InvalidOperationException("Benzersiz katılım kodu üretilemedi.");
    }

    private static string CreateRandomCode()
    {
        Span<char> chars = stackalloc char[JoinCodeLength];
        for (var i = 0; i < JoinCodeLength; i++)
        {
            chars[i] = JoinCodeAlphabet[RandomNumberGenerator.GetInt32(JoinCodeAlphabet.Length)];
        }

        return new string(chars);
    }
}
