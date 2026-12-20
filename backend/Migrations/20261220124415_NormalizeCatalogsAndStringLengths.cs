using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupportDesk.Api.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeCatalogsAndStringLengths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                LOCK TABLE categories, users, tickets IN ACCESS EXCLUSIVE MODE;
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM categories WHERE char_length(name) > 150)
                       OR EXISTS (
                           SELECT 1 FROM users
                           WHERE char_length(login) > 100
                              OR char_length(display_name) > 150
                              OR char_length(role) > 32
                              OR char_length(password_hash) > 256
                       )
                       OR EXISTS (
                           SELECT 1 FROM tickets
                           WHERE char_length(number) > 32
                              OR char_length(title) > 80
                              OR char_length(description) > 500
                              OR char_length(priority) > 16
                              OR char_length(status) > 16
                       )
                    THEN
                        RAISE EXCEPTION 'Existing values exceed the new varchar lengths; migration stopped to preserve data.'
                          USING ERRCODE = '22001';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "tickets_status_check",
                table: "tickets");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "users",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "login",
                table: "users",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "display_name",
                table: "users",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "title",
                table: "tickets",
                type: "character varying(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "tickets",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "New",
                oldClrType: typeof(string),
                oldType: "text",
                oldDefaultValue: "New");

            migrationBuilder.AlterColumn<string>(
                name: "priority",
                table: "tickets",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "Normal",
                oldClrType: typeof(string),
                oldType: "text",
                oldDefaultValue: "Normal");

            migrationBuilder.AlterColumn<string>(
                name: "number",
                table: "tickets",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "tickets",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "categories",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("roles_pkey", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "statuses",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("statuses_pkey", x => x.code);
                });

            migrationBuilder.InsertData(
                table: "roles",
                column: "code",
                values: new object[]
                {
                    "Dispatcher",
                    "Supervisor",
                    "SupportSpecialist"
                });

            migrationBuilder.InsertData(
                table: "statuses",
                column: "code",
                values: new object[]
                {
                    "Cancelled",
                    "Closed",
                    "InProgress",
                    "New"
                });

            migrationBuilder.AddForeignKey(
                name: "tickets_status_fkey",
                table: "tickets",
                column: "status",
                principalTable: "statuses",
                principalColumn: "code");

            migrationBuilder.AddForeignKey(
                name: "users_role_fkey",
                table: "users",
                column: "role",
                principalTable: "roles",
                principalColumn: "code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "tickets_status_fkey",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "users_role_fkey",
                table: "users");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "statuses");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "users",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "login",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "display_name",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "title",
                table: "tickets",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "tickets",
                type: "text",
                nullable: false,
                defaultValue: "New",
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16,
                oldDefaultValue: "New");

            migrationBuilder.AlterColumn<string>(
                name: "priority",
                table: "tickets",
                type: "text",
                nullable: false,
                defaultValue: "Normal",
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16,
                oldDefaultValue: "Normal");

            migrationBuilder.AlterColumn<string>(
                name: "number",
                table: "tickets",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "tickets",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "categories",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Dispatcher', 'SupportSpecialist', 'Supervisor')");

            migrationBuilder.AddCheckConstraint(
                name: "tickets_status_check",
                table: "tickets",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
        }
    }
}
