using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("924a52c1-c86e-4898-9a83-a31a827f896c"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bf279017-0a13-4625-a75e-78daa61be61a"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "PasswordHash", "PasswordSalt", "UpdatedDate" },
                values: new object[] { new Guid("d45d9178-3f50-4433-aca4-ed65046160a4"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", new byte[] { 1, 24, 106, 155, 121, 200, 113, 158, 4, 96, 157, 9, 236, 185, 126, 151, 37, 239, 31, 244, 182, 55, 127, 200, 54, 139, 184, 82, 61, 196, 128, 98, 82, 253, 6, 11, 41, 187, 229, 188, 107, 246, 194, 150, 49, 80, 98, 161, 162, 144, 114, 113, 53, 164, 182, 24, 144, 172, 98, 6, 135, 211, 29, 217 }, new byte[] { 206, 235, 97, 123, 8, 152, 2, 78, 180, 101, 53, 236, 223, 90, 103, 216, 134, 3, 127, 150, 15, 1, 92, 185, 225, 209, 226, 93, 215, 83, 92, 207, 68, 12, 194, 166, 253, 16, 228, 137, 161, 48, 174, 28, 110, 230, 133, 8, 93, 96, 229, 89, 236, 243, 215, 208, 78, 185, 240, 87, 224, 121, 57, 231, 216, 29, 117, 160, 1, 159, 195, 18, 172, 182, 250, 111, 91, 242, 70, 149, 214, 229, 107, 49, 197, 85, 251, 167, 154, 42, 16, 89, 245, 205, 178, 196, 184, 80, 174, 64, 106, 35, 117, 167, 126, 69, 240, 92, 235, 198, 200, 165, 253, 35, 17, 11, 140, 71, 170, 122, 54, 33, 89, 242, 119, 50, 54, 192 }, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("44cb8b00-2960-4724-9ce7-5d1713277034"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("d45d9178-3f50-4433-aca4-ed65046160a4") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("44cb8b00-2960-4724-9ce7-5d1713277034"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("d45d9178-3f50-4433-aca4-ed65046160a4"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "PasswordHash", "PasswordSalt", "UpdatedDate" },
                values: new object[] { new Guid("bf279017-0a13-4625-a75e-78daa61be61a"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", new byte[] { 200, 255, 11, 38, 15, 10, 133, 166, 119, 171, 4, 160, 23, 238, 95, 242, 71, 16, 173, 162, 241, 36, 115, 228, 86, 188, 104, 149, 12, 249, 119, 2, 184, 74, 145, 129, 37, 11, 109, 219, 239, 182, 31, 19, 249, 227, 91, 226, 231, 77, 222, 32, 134, 44, 99, 133, 29, 92, 44, 221, 10, 30, 48, 46 }, new byte[] { 71, 14, 13, 209, 224, 225, 128, 84, 169, 3, 253, 162, 189, 29, 105, 200, 115, 73, 3, 33, 219, 229, 53, 223, 62, 153, 11, 55, 62, 53, 239, 167, 9, 100, 38, 173, 229, 56, 102, 217, 53, 202, 108, 5, 37, 17, 154, 229, 149, 31, 115, 246, 207, 120, 221, 165, 43, 238, 202, 96, 236, 31, 208, 107, 54, 68, 205, 64, 74, 179, 122, 214, 236, 253, 77, 135, 151, 82, 93, 101, 82, 86, 115, 100, 231, 179, 181, 55, 156, 214, 145, 85, 202, 65, 118, 101, 182, 227, 124, 177, 100, 193, 0, 225, 25, 214, 43, 146, 141, 193, 187, 38, 143, 126, 144, 11, 180, 93, 179, 114, 181, 253, 248, 163, 43, 227, 109, 135 }, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("924a52c1-c86e-4898-9a83-a31a827f896c"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("bf279017-0a13-4625-a75e-78daa61be61a") });
        }
    }
}
