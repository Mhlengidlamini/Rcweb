using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace rc_tutors.Migrations
{
    /// <inheritdoc />
    public partial class Mhlengi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0–9412–4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "32a234cc-63dd-4676-87c8-a7e63af9043f", "AQAAAAEAACcQAAAAEJ6jnNbqP2ivFCu9zAuY6XuzXWMcEa6ngtNWxeyDqkp4aj/atD5sIyal6NYXArAAfA==", "312cf29b-a2e5-41ee-b132-a1b0f8686e25" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "student-user-id-1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8950635c-b549-47b1-a993-2b45f5de6db2", "AQAAAAEAACcQAAAAEOjyWQ+uoEWNuue1IM2zPuhM+XhT2zBXlSbEhxbgKl/EjElpSgwBS75mk6a5/0IxrA==", "efcc2809-6010-45d5-992f-d36a1a5ace14" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "student-user-id-2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c2150d52-9360-4626-a0ca-bf98d7fc2c6e", "AQAAAAEAACcQAAAAEDJvc+5FGgD+c6g3gOeLWkLAXtKWS0VVmIIPOkSJ0tZHLz2rXsqnr359jb1BdMjZSw==", "7eb2bd1d-aec7-4e1d-a326-e4e7b59aabef" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "tutor-user-id-1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8655d6e3-3f22-4db3-8937-529c886c3ebb", "AQAAAAEAACcQAAAAEO0VNDYQhumKtBcU6hJ8KMxdWGa+cln0V4fGwNQi9gbn+dQLfbN38EJW59VCMqo0Ig==", "397b8ff8-bc40-4c43-b959-5066e91e2946" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "02174cf0–9412–4cfe-afbf-59f706d72cf6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5a7d1d7a-deff-4acb-ae7b-12d4a3dcffed", "AQAAAAEAACcQAAAAEN/34LshrW4McKzz5mTjTrqKT6OHw/Git4GzRkZ0IwMhwaLJn7TxdAR/UK8ep0OCAA==", "3cfd644d-518a-4574-984a-15ece3b8e5eb" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "student-user-id-1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "17642357-f299-4757-8c92-a9d878576874", "AQAAAAEAACcQAAAAEPFoPmLZ2RRN00Xyq2Mm+giAAx9UMlmyOU+VFlThI61kRAu19/Nb1cuX5bIfOkefOQ==", "489df3c7-fedb-41a6-b411-e2b02c4f3e30" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "student-user-id-2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f7ffcefb-9037-4770-9eae-691dd2b07046", "AQAAAAEAACcQAAAAEKHUWQ59GAkOE/LmSlOPcoQGv0slwCG5xcOWDSZdwEZPQBmHgGaArgH8oyJkxF40Ww==", "1f7fde48-0006-4486-a2a2-d2119635fa80" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "tutor-user-id-1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b4bad88a-651a-4fc1-890d-7ab79fdc7b93", "AQAAAAEAACcQAAAAEF5QLNMH6DVoFtvIrXXRZ4Iupu29PTW6KfEwCkGIP9P2duEAOgEjIm4CHDn+IrmuSg==", "c22a455e-4363-47a1-9b27-db33e210af35" });
        }
    }
}
