using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace clase10.Migrations
{
    /// <inheritdoc />
    public partial class inicial4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cursos_Estudiantes_EstudianteModelcedula",
                table: "Cursos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Estudiantes",
                table: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Cursos_EstudianteModelcedula",
                table: "Cursos");

            migrationBuilder.DropColumn(
                name: "EstudianteModelcedula",
                table: "Cursos");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Estudiantes",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Estudiantes",
                table: "Estudiantes",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Cursos_EstudianteModelId",
                table: "Cursos",
                column: "EstudianteModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cursos_Estudiantes_EstudianteModelId",
                table: "Cursos",
                column: "EstudianteModelId",
                principalTable: "Estudiantes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cursos_Estudiantes_EstudianteModelId",
                table: "Cursos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Estudiantes",
                table: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Cursos_EstudianteModelId",
                table: "Cursos");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Estudiantes",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            migrationBuilder.AddColumn<string>(
                name: "EstudianteModelcedula",
                table: "Cursos",
                type: "varchar(10)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Estudiantes",
                table: "Estudiantes",
                column: "cedula");

            migrationBuilder.CreateIndex(
                name: "IX_Cursos_EstudianteModelcedula",
                table: "Cursos",
                column: "EstudianteModelcedula");

            migrationBuilder.AddForeignKey(
                name: "FK_Cursos_Estudiantes_EstudianteModelcedula",
                table: "Cursos",
                column: "EstudianteModelcedula",
                principalTable: "Estudiantes",
                principalColumn: "cedula",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
