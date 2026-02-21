using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class init6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("2fc6a9e8-930c-4291-a2a8-9db8b9e704ff"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dae5b2ea-f3c6-45a9-9a83-9d39549bb524"));

            //migrationBuilder.RenameColumn(
            //    name: "Limit",
            //    table: "Cards",
            //    newName: "DailyTransactionLimit");

            //migrationBuilder.AddColumn<decimal>(
            //    name: "CreditLimit",
            //    table: "Cards",
            //    type: "decimal(18,2)",
            //    nullable: false,
            //    defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Debts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreditDebt = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InterestRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StatementDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastPaymentTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DelayInterest = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinimumAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsLastPayment = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Debts", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "OperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Name", "UpdatedDate" },
                values: new object[,]
                {
                    { 66, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Debts.Admin", null },
                    { 67, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Debts.Read", null },
                    { 68, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Debts.Write", null },
                    { 69, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Debts.Create", null },
                    { 70, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Debts.Update", null },
                    { 71, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Debts.Delete", null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "PasswordHash", "PasswordSalt", "UpdatedDate" },
                values: new object[] { new Guid("65dfadc1-b0ad-4737-b7a2-edc9d44c876e"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", new byte[] { 113, 234, 107, 73, 248, 6, 78, 1, 111, 16, 171, 176, 128, 188, 122, 20, 167, 224, 14, 144, 173, 45, 31, 16, 117, 16, 149, 88, 64, 252, 70, 157, 75, 217, 191, 135, 100, 53, 111, 201, 47, 254, 147, 158, 26, 175, 170, 186, 147, 253, 36, 103, 81, 163, 173, 81, 24, 231, 17, 222, 180, 97, 198, 187 }, new byte[] { 204, 229, 72, 73, 95, 219, 34, 244, 161, 158, 46, 176, 51, 77, 23, 1, 122, 5, 137, 183, 189, 52, 247, 219, 213, 119, 113, 244, 25, 254, 44, 156, 163, 150, 80, 168, 213, 148, 107, 171, 234, 114, 231, 98, 163, 170, 11, 143, 121, 70, 218, 99, 195, 14, 132, 38, 72, 82, 147, 27, 110, 11, 188, 119, 46, 127, 190, 62, 121, 196, 204, 124, 52, 162, 96, 145, 95, 227, 32, 103, 71, 254, 84, 36, 83, 246, 177, 137, 88, 130, 24, 144, 81, 195, 133, 228, 64, 38, 21, 98, 98, 153, 42, 241, 253, 22, 116, 166, 230, 37, 22, 230, 199, 18, 197, 20, 54, 27, 226, 148, 7, 57, 231, 141, 227, 143, 110, 52 }, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("225f0920-b1cf-4450-9ad0-d38d0a9981fc"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("65dfadc1-b0ad-4737-b7a2-edc9d44c876e") });
            migrationBuilder.AddForeignKey(
                name: "FK_Debts_Accounts_CardId",
                table: "Debts",
                column: "CardId",
                principalTable: "Cards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Debts");

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("225f0920-b1cf-4450-9ad0-d38d0a9981fc"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("65dfadc1-b0ad-4737-b7a2-edc9d44c876e"));

            //migrationBuilder.DropColumn(
            //    name: "CreditLimit",
            //    table: "Cards");

            //migrationBuilder.RenameColumn(
            //    name: "DailyTransactionLimit",
            //    table: "Cards",
            //    newName: "Limit");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "PasswordHash", "PasswordSalt", "UpdatedDate" },
                values: new object[] { new Guid("dae5b2ea-f3c6-45a9-9a83-9d39549bb524"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", new byte[] { 101, 93, 20, 78, 217, 172, 101, 39, 48, 3, 115, 56, 47, 55, 98, 126, 144, 135, 19, 110, 18, 14, 122, 173, 80, 141, 23, 60, 18, 94, 73, 72, 121, 188, 58, 161, 132, 157, 192, 208, 81, 136, 183, 221, 240, 4, 203, 67, 10, 195, 192, 147, 25, 200, 209, 12, 43, 112, 173, 161, 130, 224, 82, 169 }, new byte[] { 39, 1, 19, 31, 251, 212, 155, 250, 68, 211, 37, 177, 200, 11, 252, 27, 156, 153, 225, 60, 59, 44, 116, 136, 252, 126, 245, 178, 67, 237, 167, 107, 162, 118, 71, 181, 114, 171, 151, 225, 2, 53, 153, 172, 91, 104, 201, 228, 253, 90, 38, 7, 211, 118, 17, 182, 239, 14, 32, 107, 56, 132, 250, 1, 149, 172, 13, 109, 137, 137, 183, 251, 65, 251, 154, 144, 179, 66, 209, 231, 223, 158, 49, 123, 191, 244, 254, 220, 20, 104, 219, 136, 15, 119, 225, 194, 251, 105, 12, 246, 19, 236, 137, 200, 136, 189, 227, 118, 238, 229, 69, 84, 163, 57, 44, 51, 222, 128, 220, 57, 12, 31, 245, 62, 38, 120, 24, 91 }, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("2fc6a9e8-930c-4291-a2a8-9db8b9e704ff"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("dae5b2ea-f3c6-45a9-9a83-9d39549bb524") });
        }
    }
}
