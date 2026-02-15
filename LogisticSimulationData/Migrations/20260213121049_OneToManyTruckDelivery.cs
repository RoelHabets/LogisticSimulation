using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogisticSimulationData.Migrations
{
    /// <inheritdoc />
    public partial class OneToManyTruckDelivery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Deliveries_TruckId",
                table: "Deliveries");

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_TruckId",
                table: "Deliveries",
                column: "TruckId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Deliveries_TruckId",
                table: "Deliveries");

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_TruckId",
                table: "Deliveries",
                column: "TruckId",
                unique: true,
                filter: "[TruckId] IS NOT NULL");
        }
    }
}
