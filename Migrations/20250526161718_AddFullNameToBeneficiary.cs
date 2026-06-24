using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartPayAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddFullNameToBeneficiary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.UniqueConstraint("AK_Users_MobileNumber", x => x.MobileNumber);
                });

            migrationBuilder.CreateTable(
                name: "Beneficiaries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerMobile = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BeneficiaryMobile = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beneficiaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Beneficiaries_Users_BeneficiaryMobile",
                        column: x => x.BeneficiaryMobile,
                        principalTable: "Users",
                        principalColumn: "MobileNumber");
                    table.ForeignKey(
                        name: "FK_Beneficiaries_Users_OwnerMobile",
                        column: x => x.OwnerMobile,
                        principalTable: "Users",
                        principalColumn: "MobileNumber");
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderMobile = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ReceiverMobile = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_Users_ReceiverMobile",
                        column: x => x.ReceiverMobile,
                        principalTable: "Users",
                        principalColumn: "MobileNumber");
                    table.ForeignKey(
                        name: "FK_Transactions_Users_SenderMobile",
                        column: x => x.SenderMobile,
                        principalTable: "Users",
                        principalColumn: "MobileNumber");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Beneficiaries_BeneficiaryMobile",
                table: "Beneficiaries",
                column: "BeneficiaryMobile");

            migrationBuilder.CreateIndex(
                name: "IX_Beneficiaries_OwnerMobile",
                table: "Beneficiaries",
                column: "OwnerMobile");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ReceiverMobile",
                table: "Transactions",
                column: "ReceiverMobile");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_SenderMobile",
                table: "Transactions",
                column: "SenderMobile");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Beneficiaries");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
