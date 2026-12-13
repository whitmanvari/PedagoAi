using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PedagoAI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddDuelArena : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DuelChallenges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassroomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChallengerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OpponentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TopicTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    QuestionsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChallengerScore = table.Column<int>(type: "int", nullable: false),
                    ChallengerTimeSeconds = table.Column<int>(type: "int", nullable: false),
                    OpponentScore = table.Column<int>(type: "int", nullable: true),
                    OpponentTimeSeconds = table.Column<int>(type: "int", nullable: true),
                    WinnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StakeXp = table.Column<int>(type: "int", nullable: false, defaultValue: 40),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuelChallenges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DuelChallenges_AspNetUsers_ChallengerId",
                        column: x => x.ChallengerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DuelChallenges_AspNetUsers_OpponentId",
                        column: x => x.OpponentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DuelChallenges_AspNetUsers_WinnerId",
                        column: x => x.WinnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DuelChallenges_Classrooms_ClassroomId",
                        column: x => x.ClassroomId,
                        principalTable: "Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Badges",
                columns: new[] { "Id", "Category", "Code", "CoinBonus", "CreatedAt", "Description", "DisplayOrder", "IconKey", "IsActive", "Name", "UpdatedAt", "XpBonus" },
                values: new object[] { new Guid("b1000000-0000-0000-0000-000000000007"), "Rekabet", "DUEL_CHAMPION", 0, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "İlk 1v1 bilgi düellosunu kazanarak arenada adını duyurdun.", 7, "swords", true, "Arena Şampiyonu", null, 50 });

            migrationBuilder.InsertData(
                table: "Quests",
                columns: new[] { "Id", "Code", "CoinReward", "CreatedAt", "Description", "DisplayOrder", "IsActive", "Period", "TargetCount", "Title", "TriggerType", "UpdatedAt", "XpReward" },
                values: new object[] { new Guid("c1000000-0000-0000-0000-000000000006"), "WEEKLY_DUEL_WIN", 20, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "1 Bilgi Düellosu kazanarak haftalık arena görevini tamamla.", 6, true, "Weekly", 1, "Arena Galibi", "DuelWon", null, 45 });

            migrationBuilder.CreateIndex(
                name: "IX_DuelChallenges_ChallengerId_Status",
                table: "DuelChallenges",
                columns: new[] { "ChallengerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_DuelChallenges_ClassroomId_Status_CreatedAt",
                table: "DuelChallenges",
                columns: new[] { "ClassroomId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DuelChallenges_ClassroomId_WinnerId",
                table: "DuelChallenges",
                columns: new[] { "ClassroomId", "WinnerId" });

            migrationBuilder.CreateIndex(
                name: "IX_DuelChallenges_OpponentId_Status",
                table: "DuelChallenges",
                columns: new[] { "OpponentId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_DuelChallenges_WinnerId",
                table: "DuelChallenges",
                column: "WinnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DuelChallenges");

            migrationBuilder.DeleteData(
                table: "Badges",
                keyColumn: "Id",
                keyValue: new Guid("b1000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Quests",
                keyColumn: "Id",
                keyValue: new Guid("c1000000-0000-0000-0000-000000000006"));
        }
    }
}
