using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AniMarket_app.Migrations
{
    /// <inheritdoc />
    public partial class reviewsuser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_products_ProductId",
                table: "reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reviews",
                table: "reviews");



            migrationBuilder.AddColumn<int>(
                name: "UsersId",
                table: "reviews",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "userId",
                table: "reviews",
                type: "integer",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_reviews",
                table: "reviews",
                column: "id");

            migrationBuilder.CreateIndex(
                name: "IX_reviews_UsersId",
                table: "reviews",
                column: "UsersId");

            migrationBuilder.AddForeignKey(
                name: "FK_reviews_products_productId",
                table: "reviews",
                column: "productId",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_reviews_users_UsersId",
                table: "reviews",
                column: "UsersId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_reviews_products_productId",
                table: "reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_reviews_users_UsersId",
                table: "reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_reviews",
                table: "reviews");

            migrationBuilder.DropIndex(
                name: "IX_reviews_UsersId",
                table: "reviews");

            migrationBuilder.DropColumn(
                name: "UsersId",
                table: "reviews");

            migrationBuilder.DropColumn(
                name: "userId",
                table: "reviews");


            migrationBuilder.AddPrimaryKey(
                name: "PK_Reviews",
                table: "reviews",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_products_ProductId",
                table: "reviews",
                column: "ProductId",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
