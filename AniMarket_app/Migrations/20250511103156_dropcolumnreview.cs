using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AniMarket_app.Migrations
{
    /// <inheritdoc />
    public partial class dropcolumnreview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_store_reviews_users_usersId1",
                table: "store_reviews");

            migrationBuilder.DropIndex(
                name: "IX_store_reviews_usersId1",
                table: "store_reviews");

            migrationBuilder.DropColumn(
                name: "usersId1",
                table: "store_reviews");

            migrationBuilder.RenameColumn(
                name: "usersId",
                table: "store_reviews",
                newName: "UsersId");

            migrationBuilder.CreateIndex(
                name: "IX_store_reviews_UsersId",
                table: "store_reviews",
                column: "UsersId");

            migrationBuilder.AddForeignKey(
                name: "FK_store_reviews_users_UsersId",
                table: "store_reviews",
                column: "UsersId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_store_reviews_users_UsersId",
                table: "store_reviews");

            migrationBuilder.DropIndex(
                name: "IX_store_reviews_UsersId",
                table: "store_reviews");

            migrationBuilder.RenameColumn(
                name: "UsersId",
                table: "store_reviews",
                newName: "usersId");

            migrationBuilder.AddColumn<int>(
                name: "usersId1",
                table: "store_reviews",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_store_reviews_usersId1",
                table: "store_reviews",
                column: "usersId1");

            migrationBuilder.AddForeignKey(
                name: "FK_store_reviews_users_usersId1",
                table: "store_reviews",
                column: "usersId1",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
