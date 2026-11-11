
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestordePasantiasEmpresariales.Infrastructure.Migrations
{
    public partial class InitialInfrastructure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Students e Internships ya existen.
            // Solo creamos la tabla Supervisors.

            migrationBuilder.CreateTable(
                name: "Supervisors",
                columns: table => new
                {
                    SupervisorId = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    CompanyId = table.Column<int>(
                        type: "int",
                        nullable: false),

                    Position = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    HireDate = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    IsActive = table.Column<bool>(
                        type: "bit",
                        nullable: false),

                    Name = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    Lastname = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    Email = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    PhoneNumber = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_Supervisors",
                        x => x.SupervisorId);
                });

            // Índice para la clave foránea existente.
            migrationBuilder.CreateIndex(
                name: "IX_Internships_StudentId",
                table: "Internships",
                column: "StudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revertir únicamente los cambios
            // realizados por esta migración.

            migrationBuilder.DropIndex(
                name: "IX_Internships_StudentId",
                table: "Internships");

            migrationBuilder.DropTable(
                name: "Supervisors");
        }
    }
}
