using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class init7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("59028843-f7f7-4824-834a-222deca4287f"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("f666544f-6454-45e8-b861-d7ff152a8adc"));

            migrationBuilder.CreateTable(
                name: "Faces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RealPersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FaceEncoding = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    FaceImage = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    CardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Faces_Cards_CardId",
                        column: x => x.CardId,
                        principalTable: "Cards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Faces_RealPersons_RealPersonId",
                        column: x => x.RealPersonId,
                        principalTable: "RealPersons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "OperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Name", "UpdatedDate" },
                values: new object[,]
                {
                    { 72, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Faces.Admin", null },
                    { 73, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Faces.Read", null },
                    { 74, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Faces.Write", null },
                    { 75, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Faces.Create", null },
                    { 76, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Faces.Update", null },
                    { 77, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Faces.Delete", null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "PasswordHash", "PasswordSalt", "UpdatedDate" },
                values: new object[] { new Guid("9bb4338a-2ff5-46bb-ae40-7fd4c7eff13b"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", new byte[] { 96, 28, 69, 158, 52, 232, 0, 77, 21, 62, 124, 161, 235, 95, 217, 115, 52, 239, 90, 238, 113, 53, 87, 50, 47, 177, 229, 195, 185, 61, 96, 95, 207, 88, 182, 218, 102, 86, 210, 118, 20, 237, 41, 111, 112, 16, 147, 47, 158, 20, 142, 141, 2, 12, 227, 205, 180, 231, 155, 21, 68, 243, 57, 94 }, new byte[] { 205, 33, 196, 41, 175, 183, 150, 150, 168, 134, 207, 206, 17, 108, 224, 132, 10, 206, 17, 254, 157, 145, 183, 84, 18, 217, 1, 171, 59, 147, 209, 200, 112, 214, 35, 66, 211, 84, 185, 131, 12, 42, 192, 34, 159, 252, 178, 92, 254, 162, 85, 155, 144, 116, 184, 85, 104, 3, 159, 198, 105, 166, 148, 161, 238, 13, 92, 168, 181, 109, 181, 113, 212, 83, 151, 21, 130, 209, 28, 224, 96, 68, 155, 244, 72, 165, 57, 71, 100, 118, 133, 219, 192, 63, 146, 89, 96, 100, 66, 164, 169, 185, 4, 248, 159, 85, 216, 127, 166, 91, 200, 221, 56, 163, 192, 151, 204, 215, 92, 139, 36, 56, 29, 182, 163, 131, 66, 87 }, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("bf55defe-96f5-41fd-a9a1-07683bffe621"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("9bb4338a-2ff5-46bb-ae40-7fd4c7eff13b") });

            migrationBuilder.CreateIndex(
                name: "IX_Faces_CardId",
                table: "Faces",
                column: "CardId");

            migrationBuilder.CreateIndex(
                name: "IX_Faces_RealPersonId",
                table: "Faces",
                column: "RealPersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Faces");

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "OperationClaims",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("bf55defe-96f5-41fd-a9a1-07683bffe621"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("9bb4338a-2ff5-46bb-ae40-7fd4c7eff13b"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "PasswordHash", "PasswordSalt", "UpdatedDate" },
                values: new object[] { new Guid("f666544f-6454-45e8-b861-d7ff152a8adc"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", new byte[] { 81, 135, 1, 32, 19, 97, 113, 25, 198, 145, 55, 193, 96, 71, 227, 15, 55, 215, 19, 81, 221, 201, 36, 219, 0, 85, 84, 231, 244, 215, 2, 120, 130, 83, 171, 132, 78, 23, 204, 236, 46, 59, 148, 42, 225, 4, 46, 56, 39, 19, 255, 146, 142, 254, 24, 38, 129, 107, 73, 235, 182, 166, 104, 108 }, new byte[] { 190, 216, 204, 255, 3, 151, 106, 145, 221, 194, 75, 206, 5, 94, 182, 53, 15, 240, 91, 58, 124, 22, 58, 134, 139, 190, 126, 240, 204, 167, 137, 204, 166, 5, 212, 202, 254, 73, 6, 231, 153, 240, 213, 176, 53, 212, 128, 108, 235, 152, 117, 172, 89, 245, 115, 165, 214, 179, 224, 237, 229, 156, 146, 111, 131, 6, 237, 214, 112, 88, 196, 61, 85, 130, 78, 90, 97, 15, 90, 82, 50, 121, 32, 74, 31, 29, 39, 255, 81, 249, 235, 225, 254, 232, 47, 166, 144, 146, 190, 76, 113, 229, 209, 62, 254, 173, 44, 56, 24, 146, 251, 233, 247, 41, 4, 1, 80, 81, 130, 167, 19, 126, 107, 100, 191, 156, 63, 234 }, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("59028843-f7f7-4824-834a-222deca4287f"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("f666544f-6454-45e8-b861-d7ff152a8adc") });
        }
    }
}
