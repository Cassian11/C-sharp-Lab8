using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations {
        /// <inheritdoc />
        public partial class DodaniePsow : Migration {
                /// <inheritdoc />
                protected override void Up(MigrationBuilder migrationBuilder) {
                        migrationBuilder.CreateTable(
                                name: "Psy",
                                columns: table => new {
                                        PiesID = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                                        Imie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                                        Waga = table.Column<double>(type: "float", nullable: false)
                                },
                                constraints: table => {
                                        table.PrimaryKey("PK_Psy", x => x.PiesID);
                                }
                        );
                }
                /// <inheritdoc />
                protected override void Down(MigrationBuilder migrationBuilder) {
                        migrationBuilder.DropTable(name: "Psy");
                }
        }
}
