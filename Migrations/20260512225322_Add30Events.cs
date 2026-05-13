using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartRent.Migrations
{
    /// <inheritdoc />
    public partial class Add30Events : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("40000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("40000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("40000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Participants",
                keyColumn: "UserId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Organizers",
                keyColumn: "UserId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"),
                column: "IconUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "IconUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"),
                column: "IconUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"),
                column: "IconUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"),
                column: "IconUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"),
                column: "IconUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000007"),
                column: "IconUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000008"),
                column: "IconUrl",
                value: null);

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "AvailableTickets", "CategoryId", "CreatedAt", "Description", "EndDate", "IsPublished", "Location", "MaxCapacity", "OrganizerId", "RejectionReason", "StartDate", "Status", "ThumbnailUrl", "TicketPrice", "Title", "UpdatedAt", "VenueName" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000000"), 100, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for AI Revolution. Join us for an amazing experience with experts.", new DateTime(2024, 6, 1, 15, 0, 0, 0, DateTimeKind.Utc), true, "New York", 100, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80", 0m, "AI Revolution", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "New York Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000001"), 150, new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Jazz Night. Join us for an amazing experience with experts.", new DateTime(2024, 6, 4, 15, 0, 0, 0, DateTimeKind.Utc), true, "London", 150, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 4, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800&q=80", 51.99m, "Jazz Night", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "London Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000002"), 200, new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Marathon 2024. Join us for an amazing experience with experts.", new DateTime(2024, 6, 7, 15, 0, 0, 0, DateTimeKind.Utc), true, "Paris", 200, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 7, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800&q=80", 53.99m, "Marathon 2024", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Paris Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000003"), 250, new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Startup Pitch. Join us for an amazing experience with experts.", new DateTime(2024, 6, 10, 15, 0, 0, 0, DateTimeKind.Utc), true, "Tokyo", 250, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 10, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=800&q=80", 0m, "Startup Pitch", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tokyo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000004"), 300, new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Modern Art Expo. Join us for an amazing experience with experts.", new DateTime(2024, 6, 13, 15, 0, 0, 0, DateTimeKind.Utc), true, "Dubai", 300, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 13, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1460661419201-fd4cecdf8a8b?w=800&q=80", 57.99m, "Modern Art Expo", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dubai Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000005"), 350, new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Code Bootcamp. Join us for an amazing experience with experts.", new DateTime(2024, 6, 16, 15, 0, 0, 0, DateTimeKind.Utc), true, "Berlin", 350, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 16, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=800&q=80", 59.99m, "Code Bootcamp", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Berlin Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000006"), 400, new Guid("20000000-0000-0000-0000-000000000007"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Street Food Fest. Join us for an amazing experience with experts.", new DateTime(2024, 6, 19, 15, 0, 0, 0, DateTimeKind.Utc), true, "Cairo", 400, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 19, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800&q=80", 0m, "Street Food Fest", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cairo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000007"), 450, new Guid("20000000-0000-0000-0000-000000000008"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Yoga Retreat. Join us for an amazing experience with experts.", new DateTime(2024, 6, 22, 15, 0, 0, 0, DateTimeKind.Utc), true, "Sydney", 450, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 22, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?w=800&q=80", 63.99m, "Yoga Retreat", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sydney Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000008"), 500, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Web3 Summit. Join us for an amazing experience with experts.", new DateTime(2024, 6, 25, 15, 0, 0, 0, DateTimeKind.Utc), true, "Toronto", 500, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 25, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1515169067868-5387ec356754?w=800&q=80", 65.99m, "Web3 Summit", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Toronto Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000009"), 550, new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Rock Festival. Join us for an amazing experience with experts.", new DateTime(2024, 6, 28, 15, 0, 0, 0, DateTimeKind.Utc), true, "Rome", 550, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 28, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800&q=80", 0m, "Rock Festival", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Rome Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000010"), 600, new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Champions League Final Screening. Join us for an amazing experience with experts.", new DateTime(2024, 7, 1, 15, 0, 0, 0, DateTimeKind.Utc), true, "New York", 600, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80", 69.99m, "Champions League Final Screening", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "New York Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000011"), 650, new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Marketing Strategy. Join us for an amazing experience with experts.", new DateTime(2024, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), true, "London", 650, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 4, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800&q=80", 71.99m, "Marketing Strategy", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "London Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000012"), 700, new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Sculpture Class. Join us for an amazing experience with experts.", new DateTime(2024, 7, 7, 15, 0, 0, 0, DateTimeKind.Utc), true, "Paris", 700, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 7, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800&q=80", 0m, "Sculpture Class", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Paris Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000013"), 750, new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Data Science 101. Join us for an amazing experience with experts.", new DateTime(2024, 7, 10, 15, 0, 0, 0, DateTimeKind.Utc), true, "Tokyo", 750, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 10, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=800&q=80", 75.99m, "Data Science 101", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tokyo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000014"), 800, new Guid("20000000-0000-0000-0000-000000000007"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Wine Tasting. Join us for an amazing experience with experts.", new DateTime(2024, 7, 13, 15, 0, 0, 0, DateTimeKind.Utc), true, "Dubai", 800, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 13, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1460661419201-fd4cecdf8a8b?w=800&q=80", 77.99m, "Wine Tasting", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dubai Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000015"), 850, new Guid("20000000-0000-0000-0000-000000000008"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Mental Health Seminar. Join us for an amazing experience with experts.", new DateTime(2024, 7, 16, 15, 0, 0, 0, DateTimeKind.Utc), true, "Berlin", 850, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 16, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=800&q=80", 0m, "Mental Health Seminar", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Berlin Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000016"), 900, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Cyber Security Conf. Join us for an amazing experience with experts.", new DateTime(2024, 7, 19, 15, 0, 0, 0, DateTimeKind.Utc), true, "Cairo", 900, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 19, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800&q=80", 81.99m, "Cyber Security Conf", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cairo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000017"), 950, new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Indie Music Showcase. Join us for an amazing experience with experts.", new DateTime(2024, 7, 22, 15, 0, 0, 0, DateTimeKind.Utc), true, "Sydney", 950, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 22, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?w=800&q=80", 83.99m, "Indie Music Showcase", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sydney Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000018"), 1000, new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Tennis Open. Join us for an amazing experience with experts.", new DateTime(2024, 7, 25, 15, 0, 0, 0, DateTimeKind.Utc), true, "Toronto", 1000, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 25, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1515169067868-5387ec356754?w=800&q=80", 0m, "Tennis Open", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Toronto Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000019"), 1050, new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for E-commerce Workshop. Join us for an amazing experience with experts.", new DateTime(2024, 7, 28, 15, 0, 0, 0, DateTimeKind.Utc), true, "Rome", 1050, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 28, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800&q=80", 87.99m, "E-commerce Workshop", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Rome Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000020"), 1100, new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Photography Exhibition. Join us for an amazing experience with experts.", new DateTime(2024, 7, 31, 15, 0, 0, 0, DateTimeKind.Utc), true, "New York", 1100, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 31, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80", 89.99m, "Photography Exhibition", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "New York Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000021"), 1150, new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Language Exchange. Join us for an amazing experience with experts.", new DateTime(2024, 8, 3, 15, 0, 0, 0, DateTimeKind.Utc), true, "London", 1150, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 3, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800&q=80", 0m, "Language Exchange", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "London Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000022"), 1200, new Guid("20000000-0000-0000-0000-000000000007"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Vegan Cooking Class. Join us for an amazing experience with experts.", new DateTime(2024, 8, 6, 15, 0, 0, 0, DateTimeKind.Utc), true, "Paris", 1200, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 6, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800&q=80", 93.99m, "Vegan Cooking Class", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Paris Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000023"), 1250, new Guid("20000000-0000-0000-0000-000000000008"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Fitness Bootcamp. Join us for an amazing experience with experts.", new DateTime(2024, 8, 9, 15, 0, 0, 0, DateTimeKind.Utc), true, "Tokyo", 1250, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 9, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=800&q=80", 95.99m, "Fitness Bootcamp", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tokyo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000024"), 1300, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Cloud Computing. Join us for an amazing experience with experts.", new DateTime(2024, 8, 12, 15, 0, 0, 0, DateTimeKind.Utc), true, "Dubai", 1300, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 12, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1460661419201-fd4cecdf8a8b?w=800&q=80", 0m, "Cloud Computing", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dubai Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000025"), 1350, new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Hip Hop Night. Join us for an amazing experience with experts.", new DateTime(2024, 8, 15, 15, 0, 0, 0, DateTimeKind.Utc), true, "Berlin", 1350, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=800&q=80", 99.99m, "Hip Hop Night", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Berlin Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000026"), 1400, new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Basketball Tournament. Join us for an amazing experience with experts.", new DateTime(2024, 8, 18, 15, 0, 0, 0, DateTimeKind.Utc), true, "Cairo", 1400, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 18, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800&q=80", 101.99m, "Basketball Tournament", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cairo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000027"), 1450, new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Investment Banking. Join us for an amazing experience with experts.", new DateTime(2024, 8, 21, 15, 0, 0, 0, DateTimeKind.Utc), true, "Sydney", 1450, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 21, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?w=800&q=80", 0m, "Investment Banking", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sydney Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000028"), 1500, new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Pottery Workshop. Join us for an amazing experience with experts.", new DateTime(2024, 8, 24, 15, 0, 0, 0, DateTimeKind.Utc), true, "Toronto", 1500, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 24, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1515169067868-5387ec356754?w=800&q=80", 105.99m, "Pottery Workshop", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Toronto Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000029"), 1550, new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Machine Learning Intro. Join us for an amazing experience with experts.", new DateTime(2024, 8, 27, 15, 0, 0, 0, DateTimeKind.Utc), true, "Rome", 1550, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 27, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800&q=80", 107.99m, "Machine Learning Intro", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Rome Main Hall" }
                });

            migrationBuilder.UpdateData(
                table: "Organizers",
                keyColumn: "UserId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "Bio", "OrganizationName" },
                values: new object[] { "We host the best events worldwide.", "Global Events Co." });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                columns: new[] { "PasswordHash", "ProfileImageUrl" },
                values: new object[] { "$2a$11$ZFn4SgXefA7wPKmQCWCS4.aC4nE5EGeIqol.dVSWelCd1pCs9daW2", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "Email", "FirstName", "LastName", "PasswordHash", "ProfileImageUrl" },
                values: new object[] { "events@global.com", "Global", "Events", "$2a$11$RUDildQFePb0z/koPcrcGOzmkiWdqZeJO1s2jhkh8o3BRdGw63qqa", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000016"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000017"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000018"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000019"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000020"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000021"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000022"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000023"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000024"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000025"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000026"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000027"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000028"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: new Guid("30000000-0000-0000-0000-000000000029"));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"),
                column: "IconUrl",
                value: "https://img.icons8.com/ios/50/000000/processor.png");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "IconUrl",
                value: "https://img.icons8.com/ios/50/000000/musical-notes.png");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"),
                column: "IconUrl",
                value: "https://img.icons8.com/ios/50/000000/stadium.png");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"),
                column: "IconUrl",
                value: "https://img.icons8.com/ios/50/000000/briefcase.png");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"),
                column: "IconUrl",
                value: "https://img.icons8.com/ios/50/000000/paint-palette.png");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"),
                column: "IconUrl",
                value: "https://img.icons8.com/ios/50/000000/graduation-cap.png");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000007"),
                column: "IconUrl",
                value: "https://img.icons8.com/ios/50/000000/dining-room.png");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: new Guid("20000000-0000-0000-0000-000000000008"),
                column: "IconUrl",
                value: "https://img.icons8.com/ios/50/000000/hospital.png");

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "AvailableTickets", "CategoryId", "CreatedAt", "Description", "EndDate", "IsPublished", "Location", "MaxCapacity", "OrganizerId", "RejectionReason", "StartDate", "Status", "ThumbnailUrl", "TicketPrice", "Title", "UpdatedAt", "VenueName" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), 5000, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "The biggest tech summit of the year featuring speakers from top companies.", new DateTime(2024, 6, 17, 18, 0, 0, 0, DateTimeKind.Utc), true, "San Francisco, CA", 5000, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80", 299.99m, "Global Tech Summit 2024", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Moscone Center" },
                    { new Guid("40000000-0000-0000-0000-000000000003"), 450, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A hands-on workshop to learn the latest AI and ML techniques.", new DateTime(2024, 8, 10, 14, 0, 0, 0, DateTimeKind.Utc), true, "Online", 500, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 10, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1677442136019-21780ecad995?w=800&q=80", 0m, "AI & Machine Learning Workshop", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Zoom" }
                });

            migrationBuilder.UpdateData(
                table: "Organizers",
                keyColumn: "UserId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "Bio", "OrganizationName" },
                values: new object[] { "We organize the best tech events.", "Tech Events Co." });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                columns: new[] { "PasswordHash", "ProfileImageUrl" },
                values: new object[] { "$2a$11$w1B072.xW/oWw5M4gM/Zt.Y5R.5uP719uR8n4M2tO7m.nZ.R5cKjy", "https://ui-avatars.com/api/?name=System+Admin&background=random" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "Email", "FirstName", "LastName", "PasswordHash", "ProfileImageUrl" },
                values: new object[] { "org1@eventhub.com", "Tech", "Organizer", "$2a$11$w1B072.xW/oWw5M4gM/Zt.Y5R.5uP719uR8n4M2tO7m.nZ.R5cKjy", "https://ui-avatars.com/api/?name=Tech+Organizer&background=random" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "BlockedAt", "BlockedReason", "CreatedAt", "Email", "FirstName", "IsActive", "IsBlocked", "LastName", "PasswordHash", "PhoneNumber", "ProfileImageUrl", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000002"), null, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "org2@eventhub.com", "Music", true, false, "Maker", "$2a$11$w1B072.xW/oWw5M4gM/Zt.Y5R.5uP719uR8n4M2tO7m.nZ.R5cKjy", null, "https://ui-avatars.com/api/?name=Music+Maker&background=random", "Organizer", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("30000000-0000-0000-0000-000000000001"), null, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "user1@eventhub.com", "John", true, false, "Doe", "$2a$11$w1B072.xW/oWw5M4gM/Zt.Y5R.5uP719uR8n4M2tO7m.nZ.R5cKjy", null, "https://ui-avatars.com/api/?name=John+Doe&background=random", "Participant", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Organizers",
                columns: new[] { "UserId", "ApprovedAt", "ApprovedByAdminId", "BankAccountInfo", "Bio", "IsApproved", "OrganizationName", "WebsiteUrl" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000002"), null, new Guid("00000000-0000-0000-0000-000000000001"), null, "Your source for live music.", true, "Live Music Prod.", null });

            migrationBuilder.InsertData(
                table: "Participants",
                columns: new[] { "UserId", "DateOfBirth", "PreferredCategories" },
                values: new object[] { new Guid("30000000-0000-0000-0000-000000000001"), null, "Technology,Music" });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "AvailableTickets", "CategoryId", "CreatedAt", "Description", "EndDate", "IsPublished", "Location", "MaxCapacity", "OrganizerId", "RejectionReason", "StartDate", "Status", "ThumbnailUrl", "TicketPrice", "Title", "UpdatedAt", "VenueName" },
                values: new object[] { new Guid("40000000-0000-0000-0000-000000000002"), 10000, new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Three days of non-stop live music with the best artists.", new DateTime(2024, 7, 22, 23, 0, 0, 0, DateTimeKind.Utc), true, "Austin, TX", 10000, new Guid("10000000-0000-0000-0000-000000000002"), null, new DateTime(2024, 7, 20, 12, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800&q=80", 150.00m, "Summer Music Festival", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Zilker Park" });
        }
    }
}
