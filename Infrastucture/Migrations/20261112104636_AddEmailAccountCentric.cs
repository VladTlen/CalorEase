using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastucture.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailAccountCentric : Migration
    {
        private const string BootstrapUserId = "00000000-0000-0000-0000-000000000001";
        private const string BootstrapEmailAccountId = "00000000-0000-0000-0000-000000000002";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Messages_MessageId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ReceivedAt",
                table: "Messages");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TelegramChatId = table.Column<long>(type: "bigint", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailAccounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EmailAddress = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ImapHost = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "imap.gmail.com"),
                    EncryptedPassword = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    LastFetchedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailAccounts_Users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserEmailAccountAccess",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmailAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserEmailAccountAccess", x => new { x.UserId, x.EmailAccountId });
                    table.ForeignKey(
                        name: "FK_UserEmailAccountAccess_EmailAccounts_EmailAccountId",
                        column: x => x.EmailAccountId,
                        principalTable: "EmailAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserEmailAccountAccess_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Existing data is assigned to one bootstrap account. The API fills in
            // the real email/password from configuration on the first start.
            migrationBuilder.Sql($"""
                INSERT INTO "Users" ("Id", "TelegramChatId", "DisplayName", "CreatedAt")
                VALUES ('{BootstrapUserId}'::uuid, 0, 'owner', now())
                ON CONFLICT ("Id") DO NOTHING;

                INSERT INTO "EmailAccounts" ("Id", "EmailAddress", "OwnerUserId", "ImapHost", "EncryptedPassword", "IsActive", "LastFetchedAt", "CreatedAt")
                VALUES ('{BootstrapEmailAccountId}'::uuid, 'legacy@local', '{BootstrapUserId}'::uuid, 'imap.gmail.com', '', true, NULL, now())
                ON CONFLICT ("Id") DO NOTHING;

                INSERT INTO "UserEmailAccountAccess" ("UserId", "EmailAccountId", "Role")
                VALUES ('{BootstrapUserId}'::uuid, '{BootstrapEmailAccountId}'::uuid, 'Owner')
                ON CONFLICT ("UserId", "EmailAccountId") DO NOTHING;
                """);

            migrationBuilder.AddColumn<Guid>(
                name: "EmailAccountId",
                table: "Receipts",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EmailAccountId",
                table: "Messages",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql($"""
                UPDATE "Receipts"
                SET "EmailAccountId" = '{BootstrapEmailAccountId}'::uuid
                WHERE "EmailAccountId" IS NULL;

                UPDATE "Messages"
                SET "EmailAccountId" = '{BootstrapEmailAccountId}'::uuid
                WHERE "EmailAccountId" IS NULL;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "EmailAccountId",
                table: "Receipts",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "EmailAccountId",
                table: "Messages",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_EmailAccountId",
                table: "Receipts",
                column: "EmailAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_EmailAccountId_MessageId",
                table: "Messages",
                columns: new[] { "EmailAccountId", "MessageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_EmailAccountId_ReceivedAt",
                table: "Messages",
                columns: new[] { "EmailAccountId", "ReceivedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EmailAccounts_EmailAddress",
                table: "EmailAccounts",
                column: "EmailAddress",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmailAccounts_IsActive",
                table: "EmailAccounts",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_EmailAccounts_OwnerUserId",
                table: "EmailAccounts",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserEmailAccountAccess_EmailAccountId",
                table: "UserEmailAccountAccess",
                column: "EmailAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_TelegramChatId",
                table: "Users",
                column: "TelegramChatId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_EmailAccounts_EmailAccountId",
                table: "Messages",
                column: "EmailAccountId",
                principalTable: "EmailAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Receipts_EmailAccounts_EmailAccountId",
                table: "Receipts",
                column: "EmailAccountId",
                principalTable: "EmailAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_EmailAccounts_EmailAccountId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Receipts_EmailAccounts_EmailAccountId",
                table: "Receipts");

            migrationBuilder.DropTable(
                name: "UserEmailAccountAccess");

            migrationBuilder.DropTable(
                name: "EmailAccounts");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Receipts_EmailAccountId",
                table: "Receipts");

            migrationBuilder.DropIndex(
                name: "IX_Messages_EmailAccountId_MessageId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_EmailAccountId_ReceivedAt",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "EmailAccountId",
                table: "Receipts");

            migrationBuilder.DropColumn(
                name: "EmailAccountId",
                table: "Messages");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_MessageId",
                table: "Messages",
                column: "MessageId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ReceivedAt",
                table: "Messages",
                column: "ReceivedAt");
        }
    }
}
