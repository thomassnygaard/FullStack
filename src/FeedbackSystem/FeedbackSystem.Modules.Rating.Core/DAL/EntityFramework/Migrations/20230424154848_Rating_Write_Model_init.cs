using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Migrations
{
    /// <inheritdoc />
    public partial class RatingWriteModelinit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "rating");

            migrationBuilder.CreateTable(
                name: "Ratings",
                schema: "rating",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferenceId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Stars",
                schema: "rating",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferenceId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RatingItems",
                schema: "rating",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AtCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AtEdited = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Value = table.Column<bool>(type: "boolean", nullable: false),
                    RatingEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RatingItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RatingItems_Ratings_RatingEntityId",
                        column: x => x.RatingEntityId,
                        principalSchema: "rating",
                        principalTable: "Ratings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StarItems",
                schema: "rating",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AtCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AtEdited = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false),
                    StarEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StarItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StarItems_Stars_StarEntityId",
                        column: x => x.StarEntityId,
                        principalSchema: "rating",
                        principalTable: "Stars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RatingItems_RatingEntityId",
                schema: "rating",
                table: "RatingItems",
                column: "RatingEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_StarItems_StarEntityId",
                schema: "rating",
                table: "StarItems",
                column: "StarEntityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RatingItems",
                schema: "rating");

            migrationBuilder.DropTable(
                name: "StarItems",
                schema: "rating");

            migrationBuilder.DropTable(
                name: "Ratings",
                schema: "rating");

            migrationBuilder.DropTable(
                name: "Stars",
                schema: "rating");
        }
    }
}
