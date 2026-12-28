using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YarganCore.Migrations
{
    /// <inheritdoc />
    public partial class SeedDefaultPassScript : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Planlama, geçişe script atanmadıysa bu kaydı kullanır. HasData yerine SQL kullanıldı, elle eklenmiş kayıt korunur.
            migrationBuilder.Sql(@"
                INSERT INTO ""Scripts"" (""Id"", ""Name"", ""Script"", ""CreatedDate"", ""UpdateDate"", ""IsRunning"", ""IsDeleted"")
                VALUES ('01a07bfc-71f0-782a-a22f-e6f1d864249f', 'Default', '/* Varsayilan gecis scripti */', LOCALTIMESTAMP, LOCALTIMESTAMP, false, false)
                ON CONFLICT (""Id"") DO NOTHING;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Kayıt elle eklenmiş ya da değiştirilmiş olabileceği için silinmez.
        }
    }
}
