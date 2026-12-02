using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PedagoAI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddGamificationSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Badges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IconKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    XpBonus = table.Column<int>(type: "int", nullable: false),
                    CoinBonus = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Badges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Period = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    TriggerType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    TargetCount = table.Column<int>(type: "int", nullable: false),
                    XpReward = table.Column<int>(type: "int", nullable: false),
                    CoinReward = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RewardItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    PreviewKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CoinCost = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RewardItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentGamificationProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalXp = table.Column<int>(type: "int", nullable: false),
                    Coins = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    League = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    CurrentStreak = table.Column<int>(type: "int", nullable: false),
                    LongestStreak = table.Column<int>(type: "int", nullable: false),
                    LastActivityDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LearningGoal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    StudyStyle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SelectedMascotTheme = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: "default"),
                    HasCompletedOnboarding = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentGamificationProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentGamificationProfiles_AspNetUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "XpTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    XpDelta = table.Column<int>(type: "int", nullable: false),
                    CoinDelta = table.Column<int>(type: "int", nullable: false),
                    SourceType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ReferenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AwardedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClassroomId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XpTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_XpTransactions_AspNetUsers_AwardedByUserId",
                        column: x => x.AwardedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_XpTransactions_AspNetUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_XpTransactions_Classrooms_ClassroomId",
                        column: x => x.ClassroomId,
                        principalTable: "Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentBadges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BadgeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EarnedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentBadges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentBadges_AspNetUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentBadges_Badges_BadgeId",
                        column: x => x.BadgeId,
                        principalTable: "Badges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentQuests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PeriodKey = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    TargetCount = table.Column<int>(type: "int", nullable: false),
                    CurrentCount = table.Column<int>(type: "int", nullable: false),
                    XpReward = table.Column<int>(type: "int", nullable: false),
                    CoinReward = table.Column<int>(type: "int", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsClaimed = table.Column<bool>(type: "bit", nullable: false),
                    ClaimedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentQuests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentQuests_AspNetUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentQuests_Quests_QuestId",
                        column: x => x.QuestId,
                        principalTable: "Quests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentRewards",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RewardItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnlockedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsEquipped = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentRewards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentRewards_AspNetUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentRewards_RewardItems_RewardItemId",
                        column: x => x.RewardItemId,
                        principalTable: "RewardItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Badges",
                columns: new[] { "Id", "Category", "Code", "CoinBonus", "CreatedAt", "Description", "DisplayOrder", "IconKey", "IsActive", "Name", "UpdatedAt", "XpBonus" },
                values: new object[,]
                {
                    { new Guid("b1000000-0000-0000-0000-000000000001"), "Başlangıç", "FIRST_STEP", 10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "İlk öğrenme etkinliğini tamamlayarak PedagoAI yolculuğuna başladın.", 1, "footprints", true, "İlk Adım", null, 20 },
                    { new Guid("b1000000-0000-0000-0000-000000000002"), "Başarı", "SHARP_MIND", 20, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bir quizde %85 ve üzeri başarı oranına ulaştın.", 2, "zap", true, "Keskin Zekâ", null, 40 },
                    { new Guid("b1000000-0000-0000-0000-000000000003"), "Pedagoji", "BLOOM_MASTER", 25, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Analiz, Değerlendirme veya Yaratma düzeyinde en az 3 soruyu doğru yanıtladın.", 3, "crown", true, "Bloom Ustası", null, 50 },
                    { new Guid("b1000000-0000-0000-0000-000000000004"), "Geri Bildirim", "CONCEPT_DETECTIVE", 15, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kavram yanılgısı geri bildirimini inceleyerek öğrenme boşluklarını keşfettin.", 4, "search", true, "Kavram Dedektifi", null, 30 },
                    { new Guid("b1000000-0000-0000-0000-000000000005"), "Sorgulama", "SOCRATIC_THINKER", 20, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sokratik Asistan ile en az 3 etkileşimli sorgulama adımı tamamladın.", 5, "message-circle", true, "Sokratik Düşünür", null, 35 },
                    { new Guid("b1000000-0000-0000-0000-000000000006"), "İstikrar", "STREAK_3", 25, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Üst üste 3 gün boyunca düzenli öğrenme etkinliği gerçekleştirdin.", 6, "flame", true, "3 Günlük Seri", null, 45 }
                });

            migrationBuilder.InsertData(
                table: "Quests",
                columns: new[] { "Id", "Code", "CoinReward", "CreatedAt", "Description", "DisplayOrder", "IsActive", "Period", "TargetCount", "Title", "TriggerType", "UpdatedAt", "XpReward" },
                values: new object[,]
                {
                    { new Guid("c1000000-0000-0000-0000-000000000001"), "DAILY_QUIZ_1", 20, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bugün sınıfta yayınlanan en az 1 quizi tamamla.", 1, true, "Daily", 1, "1 Quiz Çöz", "QuizSubmitted", null, 40 },
                    { new Guid("c1000000-0000-0000-0000-000000000002"), "DAILY_SOCRATIC_WORK", 15, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sokratik Asistan ile en az 2 yönlendirici soru-cevap etkileşimi yap.", 2, true, "Daily", 2, "Sokratik Asistanla Çalış", "SocraticInteraction", null, 35 },
                    { new Guid("c1000000-0000-0000-0000-000000000003"), "DAILY_MISCONCEPTION_REVIEW", 15, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Öğretmen onaylı bir kavram yanılgısı geri bildirimini incele.", 3, true, "Daily", 1, "Kavram Yanılgısı Geri Bildirimini İncele", "MisconceptionReviewed", null, 30 },
                    { new Guid("c1000000-0000-0000-0000-000000000004"), "WEEKLY_HIGHER_BLOOM", 40, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bu hafta Analiz, Değerlendirme veya Yaratma düzeyinde 3 soruyu doğru yanıtla.", 4, true, "Weekly", 3, "Üst Düzey Bloom Sorusu Doğru Yap", "HigherOrderBloomCorrect", null, 80 },
                    { new Guid("c1000000-0000-0000-0000-000000000005"), "WEEKLY_QUIZ_MARATHON", 50, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bu hafta toplam 3 quizi tamamlayarak bilgini pekiştir.", 5, true, "Weekly", 3, "Haftalık Quiz Maratonu", "QuizSubmitted", null, 100 }
                });

            migrationBuilder.InsertData(
                table: "RewardItems",
                columns: new[] { "Id", "Category", "Code", "CoinCost", "CreatedAt", "Description", "DisplayOrder", "IsActive", "Name", "PreviewKey", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("d1000000-0000-0000-0000-000000000001"), "ProfileFrame", "GOLDEN_FRAME", 60, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Profil kartına sıcak altın parıltılı başarı çerçevesi ekler.", 1, true, "Altın Çerçeve", "golden-frame", null },
                    { new Guid("d1000000-0000-0000-0000-000000000002"), "MascotTheme", "SPACE_MASCOT", 100, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Pedago maskotunu yıldız kaşifi kozmik temasıyla özelleştirir.", 2, true, "Uzay Maskot", "space-mascot", null },
                    { new Guid("d1000000-0000-0000-0000-000000000003"), "Accessory", "WISE_GLASSES", 50, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Maskotuna Sokratik düşünür simgesi klasik gözlük aksesuarı ekler.", 3, true, "Bilge Gözlük", "wise-glasses", null },
                    { new Guid("d1000000-0000-0000-0000-000000000004"), "MascotTheme", "FOREST_SCHOLAR", 80, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Odaklanmayı destekleyen zümrüt yeşili maskot teması sunar.", 4, true, "Doğa Bilgini", "forest-scholar", null },
                    { new Guid("d1000000-0000-0000-0000-000000000005"), "ProfileFrame", "AURORA_FRAME", 120, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Üst düzey başarılar için kuzey ışıkları temalı profil çerçevesi.", 5, true, "Kutup Işığı Çerçevesi", "aurora-frame", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Badges_Code",
                table: "Badges",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quests_Code",
                table: "Quests",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RewardItems_Code",
                table: "RewardItems",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentBadges_BadgeId",
                table: "StudentBadges",
                column: "BadgeId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentBadges_StudentId_BadgeId",
                table: "StudentBadges",
                columns: new[] { "StudentId", "BadgeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentGamificationProfiles_StudentId",
                table: "StudentGamificationProfiles",
                column: "StudentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentGamificationProfiles_TotalXp",
                table: "StudentGamificationProfiles",
                column: "TotalXp");

            migrationBuilder.CreateIndex(
                name: "IX_StudentQuests_QuestId",
                table: "StudentQuests",
                column: "QuestId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentQuests_StudentId_PeriodKey",
                table: "StudentQuests",
                columns: new[] { "StudentId", "PeriodKey" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentQuests_StudentId_QuestId_PeriodKey",
                table: "StudentQuests",
                columns: new[] { "StudentId", "QuestId", "PeriodKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentRewards_RewardItemId",
                table: "StudentRewards",
                column: "RewardItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentRewards_StudentId_RewardItemId",
                table: "StudentRewards",
                columns: new[] { "StudentId", "RewardItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_XpTransactions_AwardedByUserId",
                table: "XpTransactions",
                column: "AwardedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_XpTransactions_ClassroomId_CreatedAt",
                table: "XpTransactions",
                columns: new[] { "ClassroomId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_XpTransactions_StudentId_CreatedAt",
                table: "XpTransactions",
                columns: new[] { "StudentId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_XpTransactions_StudentId_SourceType_ReferenceId",
                table: "XpTransactions",
                columns: new[] { "StudentId", "SourceType", "ReferenceId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentBadges");

            migrationBuilder.DropTable(
                name: "StudentGamificationProfiles");

            migrationBuilder.DropTable(
                name: "StudentQuests");

            migrationBuilder.DropTable(
                name: "StudentRewards");

            migrationBuilder.DropTable(
                name: "XpTransactions");

            migrationBuilder.DropTable(
                name: "Badges");

            migrationBuilder.DropTable(
                name: "Quests");

            migrationBuilder.DropTable(
                name: "RewardItems");
        }
    }
}
