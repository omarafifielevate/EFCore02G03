using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCore02G03.Migrations
{
    /// <inheritdoc />
    public partial class OneToOneCarEMPOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cars_Employees_EmployeeId",
                table: "Cars");

            migrationBuilder.DropIndex(
                name: "IX_Cars_EmployeeId",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Cars");

            migrationBuilder.CreateTable(
                name: "EmpCar",
                columns: table => new
                {
                    CarId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpCar", x => new { x.CarId, x.EmployeeId });
                    table.ForeignKey(
                        name: "FK_EmpCar_Cars_CarId",
                        column: x => x.CarId,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmpCar_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmpCar_CarId",
                table: "EmpCar",
                column: "CarId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmpCar_EmployeeId",
                table: "EmpCar",
                column: "EmployeeId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmpCar");

            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "Cars",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Cars_EmployeeId",
                table: "Cars",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_Employees_EmployeeId",
                table: "Cars",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
