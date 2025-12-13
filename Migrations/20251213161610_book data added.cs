using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace firstASP_API.Migrations
{
    /// <inheritdoc />
    public partial class bookdataadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Title", "YearPublished" },
                values: new object[,]
                {
                    { 1, "Robert C. Martin", "Clean Code", 2008 },
                    { 2, "Andrew Hunt & David Thomas", "The Pragmatic Programmer", 1999 },
                    { 3, "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides", "Design Patterns", 1994 },
                    { 4, "Martin Fowler", "Refactoring", 1999 },
                    { 5, "Thomas H. Cormen et al.", "Introduction to Algorithms", 1990 },
                    { 6, "Steve McConnell", "Code Complete", 1993 },
                    { 7, "Kyle Simpson", "You Don't Know JS", 2015 },
                    { 8, "Gayle Laakmann McDowell", "Cracking the Coding Interview", 2015 },
                    { 9, "Cal Newport", "Deep Work", 2016 },
                    { 10, "James Clear", "Atomic Habits", 2018 },
                    { 11, "Robert C. Martin", "The Clean Coder", 2011 },
                    { 12, "John Sonmez", "Soft Skills", 2014 },
                    { 13, "Frederick P. Brooks Jr.", "The Mythical Man-Month", 1975 },
                    { 14, "Donald E. Knuth", "The Art of Computer Programming", 1968 },
                    { 15, "Michael Feathers", "Working Effectively with Legacy Code", 2004 },
                    { 16, "Gene Kim, Kevin Behr, George Spafford", "The Phoenix Project", 2013 },
                    { 17, "Gene Kim et al.", "The DevOps Handbook", 2016 },
                    { 18, "Martin Fowler", "Patterns of Enterprise Application Architecture", 2002 },
                    { 19, "Eric Ries", "The Lean Startup", 2011 },
                    { 20, "Jake Knapp", "Sprint", 2016 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
