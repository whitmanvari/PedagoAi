using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PedagoAI.DataAccess.Context;
using PedagoAI.Entities.Analytics;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Gamification;
using PedagoAI.Entities.Identity;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.DataAccess.Seed;

public static class DatabaseSeeder
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var roleName in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
            }
        }
    }

    public static async Task SeedSyntheticDemoDataAsync(
        PedagoDbContext dbContext,
        UserManager<ApplicationUser> userManager)
    {
        await EnsureUserAsync(userManager, "Sistem", "Yöneticisi", "admin@pedagoai.local", "Admin123!", AppRoles.Admin);
        var teacher = await EnsureUserAsync(userManager, "Sentetik", "Öğretmen", "ogretmen@pedagoai.local", "Ogretmen123!", AppRoles.Teacher);
        var student1 = await EnsureUserAsync(userManager, "Sentetik", "Öğrenci 1", "ogrenci1@pedagoai.local", "Ogrenci123!", AppRoles.Student);
        var student2 = await EnsureUserAsync(userManager, "Sentetik", "Öğrenci 2", "ogrenci2@pedagoai.local", "Ogrenci123!", AppRoles.Student);
        var student3 = await EnsureUserAsync(userManager, "Sentetik", "Öğrenci 3", "ogrenci3@pedagoai.local", "Ogrenci123!", AppRoles.Student);

        if (teacher is null || student1 is null || student2 is null || student3 is null)
            return;

        var classroomExists = await dbContext.Classrooms
            .AsNoTracking()
            .AnyAsync(c => c.JoinCode == "DEMO2026");

        if (classroomExists)
        {
            await EnsureDemoGamificationProfilesAsync(dbContext, student1.Id, student2.Id, student3.Id);
            return;
        }

        var now = DateTime.UtcNow;

        var classroom = new Classroom
        {
            TeacherId = teacher.Id,
            Name = "8. Sınıf Fen Bilimleri — Demo",
            Subject = "Fen Bilimleri",
            GradeLevel = "8. Sınıf",
            Description = "Sentetik öğrenci verileriyle hazırlanmış örnek sınıf çalışma alanı.",
            JoinCode = "DEMO2026",
            IsSocraticAssistantEnabled = true,
            IsArchived = false
        };

        await dbContext.Classrooms.AddAsync(classroom);
        await dbContext.ClassroomMembers.AddRangeAsync(
            new ClassroomMember { ClassroomId = classroom.Id, StudentId = student1.Id, EnrolledAt = now.AddDays(-10), IsActive = true },
            new ClassroomMember { ClassroomId = classroom.Id, StudentId = student2.Id, EnrolledAt = now.AddDays(-9), IsActive = true },
            new ClassroomMember { ClassroomId = classroom.Id, StudentId = student3.Id, EnrolledAt = now.AddDays(-8), IsActive = true });

        var lessonPlan = new LessonPlan
        {
            TeacherId = teacher.Id,
            ClassroomId = classroom.Id,
            Title = "Fotosentez ve Enerji Dönüşümü (5E)",
            Subject = "Fen Bilimleri",
            GradeLevel = "8. Sınıf",
            Topic = "Fotosentez",
            InstructionalModel = InstructionalModel.FiveE,
            DurationMinutes = 40,
            ContentJson = JsonSerializer.Serialize(new
            {
                summary = "Işık enerjisinin kimyasal enerjiye dönüşümünü deney ve sorgulama ile keşfeden 5E planı.",
                assessmentStrategy = "Çoktan seçmeli + açık uçlu quiz ve ders sonu Exit Ticket.",
                differentiationNotes = "Görsel şema ve kademeli ipucu kartlarıyla desteklenir.",
                phases = new[]
                {
                    new { phaseName = "Engage (Giriş)", durationMinutes = 5, teacherActions = new[] { "Bitkilerin ışık olmadan neden solduğunu sorar." }, studentActions = new[] { "Ön bilgilerini paylaşır." }, materialsNeeded = new[] { "Bitki görseli" } },
                    new { phaseName = "Explore (Keşfetme)", durationMinutes = 10, teacherActions = new[] { "Işık şiddeti ve kabarcık sayımı tablosunu paylaştırır." }, studentActions = new[] { "Verileri karşılaştırır." }, materialsNeeded = new[] { "Deney çalışma kağıdı" } },
                    new { phaseName = "Explain (Açıklama)", durationMinutes = 10, teacherActions = new[] { "Fotosentez denklemini ve kloroplast rolünü özetler." }, studentActions = new[] { "Girdi ve çıktıları açıklar." }, materialsNeeded = new[] { "Akıllı tahta" } },
                    new { phaseName = "Elaborate (Derinleştirme)", durationMinutes = 10, teacherActions = new[] { "Sera senaryosu üzerinden tartışma başlatır." }, studentActions = new[] { "Yeni koşullar için tahmin yürütür." }, materialsNeeded = new[] { "Senaryo kartı" } },
                    new { phaseName = "Evaluate (Değerlendirme)", durationMinutes = 5, teacherActions = new[] { "Exit Ticket yoklamasını uygular." }, studentActions = new[] { "Kısa yanıt ve güven puanı girer." }, materialsNeeded = new[] { "Exit Ticket" } }
                }
            }, JsonOptions),
            Status = ContentStatus.Published,
            IsAiGenerated = false,
            ApprovedAt = now.AddDays(-7),
            PublishedAt = now.AddDays(-7)
        };
        await dbContext.LessonPlans.AddAsync(lessonPlan);

        var quiz = new Quiz
        {
            TeacherId = teacher.Id,
            ClassroomId = classroom.Id,
            LessonPlanId = lessonPlan.Id,
            Title = "Fotosentez Değerlendirme Quizi",
            Subject = "Fen Bilimleri",
            GradeLevel = "8. Sınıf",
            Topic = "Fotosentez",
            Instructions = "Tüm soruları dikkatle okuyunuz.",
            TotalPoints = 60,
            Status = ContentStatus.Published,
            IsAiGenerated = false,
            BloomSummaryJson = JsonSerializer.Serialize(new
            {
                totalQuestions = 6,
                higherOrderRatio = 50.0,
                balanceFeedback = "6 Bloom düzeyinin tamamını dengeli biçimde kapsar."
            }, JsonOptions),
            ApprovedAt = now.AddDays(-5),
            PublishedAt = now.AddDays(-5)
        };

        var q1 = new Question
        {
            QuizId = quiz.Id,
            OrderIndex = 1,
            QuestionText = "Fotosentez bitki hücresinin hangi organelinde gerçekleşir?",
            QuestionType = QuestionType.MultipleChoice,
            Difficulty = DifficultyLevel.Easy,
            BloomLevel = BloomLevel.Remember,
            OptionsJson = JsonSerializer.Serialize(new[] { "Kloroplast", "Mitokondri", "Ribozom", "Golgi" }, JsonOptions),
            CorrectAnswer = "Kloroplast",
            Points = 10,
            Explanation = "Klorofil pigmentini barındıran kloroplast fotosentez merkezidir."
        };
        var q2 = new Question
        {
            QuizId = quiz.Id,
            OrderIndex = 2,
            QuestionText = "Fotosentez sırasında ışık enerjisi kimyasal enerjiye dönüştürülür.",
            QuestionType = QuestionType.TrueFalse,
            Difficulty = DifficultyLevel.Easy,
            BloomLevel = BloomLevel.Understand,
            OptionsJson = JsonSerializer.Serialize(new[] { "Doğru", "Yanlış" }, JsonOptions),
            CorrectAnswer = "Doğru",
            Points = 10,
            Explanation = "Güneş ışığı besin bağlarında depolanan kimyasal enerjiye dönüşür."
        };
        var q3 = new Question
        {
            QuizId = quiz.Id,
            OrderIndex = 3,
            QuestionText = "Bir serada karbondioksit miktarı uygun düzeyde artırılırsa fotosentez hızı nasıl etkilenir?",
            QuestionType = QuestionType.MultipleChoice,
            Difficulty = DifficultyLevel.Medium,
            BloomLevel = BloomLevel.Apply,
            OptionsJson = JsonSerializer.Serialize(new[] { "Belirli bir noktaya kadar artar", "Anında durur", "Her zaman azalır", "Hiç değişmez" }, JsonOptions),
            CorrectAnswer = "Belirli bir noktaya kadar artar",
            Points = 10,
            Explanation = "Karbondioksit fotosentez girdilerinden biri olduğundan belirli bir doygunluğa kadar hızı artırır."
        };
        var q4 = new Question
        {
            QuizId = quiz.Id,
            OrderIndex = 4,
            QuestionText = "Yeşil ışık altında fotosentez hızının mor ışığa göre daha düşük olmasının temel nedeni nedir?",
            QuestionType = QuestionType.MultipleChoice,
            Difficulty = DifficultyLevel.Medium,
            BloomLevel = BloomLevel.Analyze,
            OptionsJson = JsonSerializer.Serialize(new[] { "Klorofilin yeşil ışığı büyük ölçüde yansıtması", "Yeşil ışığın su tüketimini durdurması", "Kloroplastların yeşil ışıkta kapanması", "Karbondioksitin sadece mor ışıkta çözünmesi" }, JsonOptions),
            CorrectAnswer = "Klorofilin yeşil ışığı büyük ölçüde yansıtması",
            Points = 10,
            Explanation = "Klorofil yeşil dalga boyunu az soğurup yansıttığı için fotosentez verimi düşer."
        };
        var q5 = new Question
        {
            QuizId = quiz.Id,
            OrderIndex = 5,
            QuestionText = "Bir bitki yalnızca gece solunum yapar, gündüz ise yalnızca fotosentez yapar.",
            QuestionType = QuestionType.TrueFalse,
            Difficulty = DifficultyLevel.Hard,
            BloomLevel = BloomLevel.Evaluate,
            OptionsJson = JsonSerializer.Serialize(new[] { "Doğru", "Yanlış" }, JsonOptions),
            CorrectAnswer = "Yanlış",
            Points = 10,
            Explanation = "Canlı bitki hücreleri gece ve gündüz kesintisiz olarak hücresel solunum yapar."
        };
        var q6 = new Question
        {
            QuizId = quiz.Id,
            OrderIndex = 6,
            QuestionText = "Işık şiddetinin fotosentez hızına etkisini test eden kısa bir kontrollü deney tasarlayınız.",
            QuestionType = QuestionType.ShortAnswer,
            Difficulty = DifficultyLevel.Hard,
            BloomLevel = BloomLevel.Create,
            OptionsJson = "[]",
            CorrectAnswer = "Bağımsız değişken ışık mesafesi, bağımlı değişken oksijen kabarcığı sayısı, sabit değişken sıcaklık ve bitki türü olmalıdır.",
            Points = 10,
            Explanation = "Kontrollü deneyde tek değişken değiştirilip diğer koşullar sabit tutulur."
        };

        await dbContext.Quizzes.AddAsync(quiz);
        await dbContext.Questions.AddRangeAsync(q1, q2, q3, q4, q5, q6);

        var sub1 = CreateSyntheticSubmission(quiz.Id, classroom.Id, student1.Id, now.AddDays(-4),
            [(q1, "Kloroplast", true, 10, 10), (q2, "Doğru", true, 10, 10), (q3, "Belirli bir noktaya kadar artar", true, 10, 10),
             (q4, "Klorofilin yeşil ışığı büyük ölçüde yansıtması", true, 10, 10), (q5, "Yanlış", true, 10, 10), (q6, "Aynı bitkiyle ışık kaynağını yaklaştırıp kabarcık sayarım.", null, 0, 9)],
            50, 59, 60, "Kavramsal hakimiyet ve deney kurgusu çok güçlü.");

        var sub2 = CreateSyntheticSubmission(quiz.Id, classroom.Id, student2.Id, now.AddDays(-3),
            [(q1, "Kloroplast", true, 10, 10), (q2, "Doğru", true, 10, 10), (q3, "Belirli bir noktaya kadar artar", true, 10, 10),
             (q4, "Yeşil ışığın su tüketimini durdurması", false, 0, 0), (q5, "Doğru", false, 0, 0), (q6, "İki farklı saksıyı güneşe koyarım.", null, 0, 6)],
            30, 36, 60, "Işık dalga boyu ve bitki solunumu konularını tekrar etmen faydalı olacak.");

        var sub3 = CreateSyntheticSubmission(quiz.Id, classroom.Id, student3.Id, now.AddDays(-2),
            [(q1, "Kloroplast", true, 10, 10), (q2, "Doğru", true, 10, 10), (q3, "Her zaman azalır", false, 0, 0),
             (q4, "Klorofilin yeşil ışığı büyük ölçüde yansıtması", true, 10, 10), (q5, "Doğru", false, 0, 0), (q6, "Lambayı farklı mesafelerden tutup aynı sıcaklıkta ölçüm alırım.", null, 0, 8)],
            30, 38, 60, "Deney tasarımın iyi; bitkilerin gündüz de solunum yaptığını unutma.");

        await dbContext.QuizSubmissions.AddRangeAsync(sub1, sub2, sub3);

        var misconception = new MisconceptionAnalysis
        {
            QuizSubmissionId = sub2.Id,
            QuizId = quiz.Id,
            ClassroomId = classroom.Id,
            IsTeacherApproved = true,
            IsFallback = true,
            ModelName = "synthetic-seed",
            AnalyzedAt = now.AddDays(-2),
            AnalysisJson = JsonSerializer.Serialize(new
            {
                overallSummary = "Öğrencilerin bir kısmı bitkilerin yalnızca gece solunum yaptığını düşünmektedir.",
                studentConstructiveFeedback = "Temel fotosentez bilgin güçlü; ancak bitkilerin yaşamlarını sürdürebilmek için gündüz de solunum yaptığını hatırlamalısın.",
                teacherActionSteps = new[] { "Fotosentez ve solunum süreçlerini zaman ekseninde karşılaştırın." },
                misconceptions = new[]
                {
                    new
                    {
                        concept = "Bitkilerde Solunum",
                        misconceptionTitle = "Bitkiler Yalnızca Gece Solunum Yapar",
                        likelyCause = "Gündüz fotosentez hızının baskın olması nedeniyle solunumun durduğu varsayımı.",
                        severity = "High",
                        teacherRecommendation = "Gündüz-gece gaz alışverişi diyagramı ile süreci somutlaştırın.",
                        studentFeedback = "Canlı hücreler 24 saat enerjiye ihtiyaç duyduğu için solunum kesintisiz sürer."
                    }
                }
            }, JsonOptions)
        };
        await dbContext.MisconceptionAnalyses.AddAsync(misconception);

        var exitTicket = new ExitTicket
        {
            TeacherId = teacher.Id,
            ClassroomId = classroom.Id,
            LessonPlanId = lessonPlan.Id,
            Title = "Fotosentez Ders Sonu Kontrolü",
            PromptsJson = JsonSerializer.Serialize(new[]
            {
                "Bugünkü derste en net öğrendiğin kavram nedir?",
                "Hangi noktada ek örneğe ihtiyaç duyuyorsun?"
            }, JsonOptions),
            Status = ExitTicketStatus.Published,
            PublishedAt = now.AddDays(-2)
        };
        await dbContext.ExitTickets.AddAsync(exitTicket);

        await dbContext.ExitTicketResponses.AddRangeAsync(
            new ExitTicketResponse
            {
                ExitTicketId = exitTicket.Id,
                StudentId = student1.Id,
                ConfidenceRating = 5,
                SubmittedAt = now.AddDays(-1),
                ResponsesJson = JsonSerializer.Serialize(new[]
                {
                    new { promptIndex = 0, answerText = "Kloroplastın ışık enerjisini kimyasal enerjiye dönüştürdüğünü net kavradım." },
                    new { promptIndex = 1, answerText = "Grafik yorumlama sorularından bir örnek daha çözebiliriz." }
                }, JsonOptions)
            },
            new ExitTicketResponse
            {
                ExitTicketId = exitTicket.Id,
                StudentId = student2.Id,
                ConfidenceRating = 3,
                SubmittedAt = now.AddDays(-1),
                ResponsesJson = JsonSerializer.Serialize(new[]
                {
                    new { promptIndex = 0, answerText = "Fotosentez için su, ışık ve karbondioksit gerektiğini öğrendim." },
                    new { promptIndex = 1, answerText = "Yeşil ışıkta fotosentezin neden yavaşladığını karıştırıyorum." }
                }, JsonOptions)
            },
            new ExitTicketResponse
            {
                ExitTicketId = exitTicket.Id,
                StudentId = student3.Id,
                ConfidenceRating = 4,
                SubmittedAt = now.AddDays(-1),
                ResponsesJson = JsonSerializer.Serialize(new[]
                {
                    new { promptIndex = 0, answerText = "Kontrollü deneyde sabit tutulan değişkenleri belirlemeyi öğrendim." },
                    new { promptIndex = 1, answerText = "Fotosentez ile solunum arasındaki farkı tekrar özetleyebiliriz." }
                }, JsonOptions)
            });

        await dbContext.SaveChangesAsync();
        await EnsureDemoGamificationProfilesAsync(dbContext, student1.Id, student2.Id, student3.Id);
    }

    private static async Task EnsureDemoGamificationProfilesAsync(
        PedagoDbContext dbContext,
        Guid student1Id,
        Guid student2Id,
        Guid student3Id)
    {
        var now = DateTime.UtcNow;
        var existingStudentIds = await dbContext.StudentGamificationProfiles
            .AsNoTracking()
            .Where(p => p.StudentId == student1Id || p.StudentId == student2Id || p.StudentId == student3Id)
            .Select(p => p.StudentId)
            .ToListAsync();

        var toAdd = new List<StudentGamificationProfile>();

        if (!existingStudentIds.Contains(student1Id))
        {
            toAdd.Add(new StudentGamificationProfile
            {
                StudentId = student1Id,
                TotalXp = 310,
                Coins = 140,
                Level = 3,
                Title = "Kavram Avcısı",
                League = GamificationLeague.Bilgin,
                CurrentStreak = 4,
                LongestStreak = 5,
                LastActivityDate = now.AddHours(-4),
                LearningGoal = "deep_understanding",
                StudyStyle = "socratic",
                SelectedMascotTheme = "default",
                HasCompletedOnboarding = true
            });
        }

        if (!existingStudentIds.Contains(student2Id))
        {
            toAdd.Add(new StudentGamificationProfile
            {
                StudentId = student2Id,
                TotalXp = 165,
                Coins = 85,
                Level = 2,
                Title = "Meraklı Kaşif",
                League = GamificationLeague.Kasif,
                CurrentStreak = 2,
                LongestStreak = 3,
                LastActivityDate = now.AddDays(-1),
                LearningGoal = "exam_prep",
                StudyStyle = "step_by_step",
                SelectedMascotTheme = "default",
                HasCompletedOnboarding = true
            });
        }

        if (!existingStudentIds.Contains(student3Id))
        {
            toAdd.Add(new StudentGamificationProfile
            {
                StudentId = student3Id,
                TotalXp = 95,
                Coins = 45,
                Level = 1,
                Title = "Meraklı Kaşif",
                League = GamificationLeague.Kasif,
                CurrentStreak = 1,
                LongestStreak = 2,
                LastActivityDate = now.AddDays(-1),
                LearningGoal = "daily_practice",
                StudyStyle = "visual",
                SelectedMascotTheme = "default",
                HasCompletedOnboarding = false
            });
        }

        if (toAdd.Count > 0)
        {
            await dbContext.StudentGamificationProfiles.AddRangeAsync(toAdd);
            await dbContext.SaveChangesAsync();
        }
    }

    private static QuizSubmission CreateSyntheticSubmission(
        Guid quizId,
        Guid classroomId,
        Guid studentId,
        DateTime submittedAt,
        IReadOnlyList<(Question Question, string Answer, bool? IsCorrect, decimal AutoPts, decimal FinalPts)> items,
        decimal autoScore,
        decimal finalScore,
        decimal maxScore,
        string feedback)
    {
        var submission = new QuizSubmission
        {
            QuizId = quizId,
            ClassroomId = classroomId,
            StudentId = studentId,
            SubmittedAt = submittedAt,
            AutoScore = autoScore,
            FinalScore = finalScore,
            MaxScore = maxScore,
            Status = SubmissionStatus.GradedApproved,
            TeacherFeedback = feedback,
            ApprovedAt = submittedAt.AddHours(3)
        };

        foreach (var item in items)
        {
            submission.Answers.Add(new StudentAnswer
            {
                QuizSubmissionId = submission.Id,
                QuestionId = item.Question.Id,
                AnswerText = item.Answer,
                IsCorrect = item.IsCorrect,
                AwardedPoints = item.AutoPts,
                TeacherFinalPoints = item.FinalPts
            });
        }

        return submission;
    }

    private static async Task<ApplicationUser?> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string firstName,
        string lastName,
        string email,
        string password,
        string role)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            if (!await userManager.IsInRoleAsync(existing, role))
            {
                await userManager.AddToRoleAsync(existing, role);
            }
            return existing;
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            UserName = email,
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return null;

        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
