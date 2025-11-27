using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiyimSitesi.Migrations
{
    /// <inheritdoc />
    public partial class commnetpaket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Commentss",
                columns: table => new
                {
                    CommentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunId = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commentss", x => x.CommentId);
                    table.ForeignKey(
                        name: "FK_Commentss_Urunlers_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunlers",
                        principalColumn: "UrunId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Commentss_UrunId",
                table: "Commentss",
                column: "UrunId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Commentss");
        }
    }
}
