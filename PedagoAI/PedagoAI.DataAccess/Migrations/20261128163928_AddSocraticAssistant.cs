using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PedagoAI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddSocraticAssistant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SocraticSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassroomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TopicContext = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastMessageAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocraticSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SocraticSessions_AspNetUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SocraticSessions_Classrooms_ClassroomId",
                        column: x => x.ClassroomId,
                        principalTable: "Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SocraticMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SocraticSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SenderRole = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    MessageText = table.Column<string>(type: "nvarchar(2500)", maxLength: 2500, nullable: false),
                    GuidingQuestion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    HintLevel = table.Column<int>(type: "int", nullable: true),
                    OffTopicDetected = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocraticMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SocraticMessages_SocraticSessions_SocraticSessionId",
                        column: x => x.SocraticSessionId,
                        principalTable: "SocraticSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SocraticMessages_SocraticSessionId_CreatedAt",
                table: "SocraticMessages",
                columns: new[] { "SocraticSessionId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SocraticSessions_ClassroomId_LastMessageAt",
                table: "SocraticSessions",
                columns: new[] { "ClassroomId", "LastMessageAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SocraticSessions_StudentId_LastMessageAt",
                table: "SocraticSessions",
                columns: new[] { "StudentId", "LastMessageAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SocraticMessages");

            migrationBuilder.DropTable(
                name: "SocraticSessions");
        }
    }
}
