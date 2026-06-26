using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersBookingsAndRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Attendee"),
                    CreatedAt = table.Column<DateTime>(type: "DATETIME2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "DATETIME2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "DATETIME2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    StartDate = table.Column<DateTime>(type: "DATETIME2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "DATETIME2", nullable: false),
                    Location = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    MaxAttendees = table.Column<int>(type: "INTEGER", nullable: true),
                    CurrentAttendees = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    OrganizerId = table.Column<int>(type: "INTEGER", nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Scheduled"),
                    CreatedAt = table.Column<DateTime>(type: "DATETIME2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "DATETIME2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "DATETIME2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Events_Users_OrganizerId",
                        column: x => x.OrganizerId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    EventId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Confirmed"),
                    NumberOfSeats = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 1),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "DATETIME2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "DATETIME2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "DATETIME2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Events_EventId",
                        column: x => x.EventId,
                        principalSchema: "dbo",
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Email", "PasswordHash", "Role", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(168), null, "john@example.com", "hash_john123", "Organizer", new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(504), "john_organizer" },
                    { 2, new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(941), null, "jane@example.com", "hash_jane456", "Attendee", new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(941), "jane_attendee" },
                    { 3, new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(945), null, "admin@example.com", "hash_admin789", "Admin", new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(945), "admin_user" },
                    { 4, new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(948), null, "bob@example.com", "hash_bob101", "Attendee", new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(948), "bob_attendee" }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Events",
                columns: new[] { "Id", "CreatedAt", "CurrentAttendees", "DeletedAt", "Description", "EndDate", "Location", "MaxAttendees", "OrganizerId", "StartDate", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), 2, null, "Annual technology conference with industry leaders", new DateTime(2026, 7, 11, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), "San Francisco, CA", 500, 1, new DateTime(2026, 7, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), "Scheduled", "Tech Conference 2025", new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271) },
                    { 2, new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), 1, null, "Hands-on workshop for modern web development", new DateTime(2026, 6, 24, 15, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), "New York, NY", 50, 1, new DateTime(2026, 6, 24, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), "Scheduled", "Web Development Workshop", new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271) }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Events",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Description", "EndDate", "Location", "MaxAttendees", "OrganizerId", "StartDate", "Status", "Title", "UpdatedAt" },
                values: new object[] { 3, new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), null, "Connect with professionals in your field", new DateTime(2026, 6, 16, 10, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), "Austin, TX", 100, 1, new DateTime(2026, 6, 16, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), "Scheduled", "Networking Meetup", new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271) });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Bookings",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "EventId", "Notes", "NumberOfSeats", "Status", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), null, 1, "Looking forward to the keynote session", 1, "Confirmed", new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), 2 },
                    { 2, new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), null, 1, "Bringing a colleague", 2, "Confirmed", new DateTime(2026, 6, 9, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), 4 },
                    { 3, new DateTime(2026, 6, 4, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), null, 2, null, 1, "Confirmed", new DateTime(2026, 6, 4, 7, 33, 56, 305, DateTimeKind.Utc).AddTicks(8271), 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_EventId",
                schema: "dbo",
                table: "Bookings",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_IsDeleted",
                schema: "dbo",
                table: "Bookings",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Status",
                schema: "dbo",
                table: "Bookings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserEvent",
                schema: "dbo",
                table: "Bookings",
                columns: new[] { "UserId", "EventId" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                schema: "dbo",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_DateRange",
                schema: "dbo",
                table: "Events",
                columns: new[] { "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Events_IsDeleted",
                schema: "dbo",
                table: "Events",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Events_OrganizerId",
                schema: "dbo",
                table: "Events",
                column: "OrganizerId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_Status",
                schema: "dbo",
                table: "Events",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                schema: "dbo",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_IsDeleted",
                schema: "dbo",
                table: "Users",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Role",
                schema: "dbo",
                table: "Users",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                schema: "dbo",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Events",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "dbo");
        }
    }
}
