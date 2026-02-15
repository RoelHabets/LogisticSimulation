using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogisticSimulationData.Migrations
{
    /// <inheritdoc />
    public partial class CreateConstrains : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trucks_Deliveries_DeliveryId",
                table: "Trucks");

            migrationBuilder.DropIndex(
                name: "IX_Trucks_DeliveryId",
                table: "Trucks");

            migrationBuilder.DropColumn(
                name: "DeliveryId",
                table: "Trucks");

            migrationBuilder.AlterColumn<int>(
                name: "CurrentLoad",
                table: "Trucks",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "MaxCapacity",
                table: "Trucks",
                type: "int",
                nullable: false,
                defaultValue: 24000);

            migrationBuilder.AlterColumn<string>(
                name: "Origin",
                table: "Deliveries",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Destination",
                table: "Deliveries",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "TruckId",
                table: "Deliveries",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_TruckId",
                table: "Deliveries",
                column: "TruckId",
                unique: true,
                filter: "[TruckId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Deliveries_Trucks_TruckId",
                table: "Deliveries",
                column: "TruckId",
                principalTable: "Trucks",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Deliveries_Trucks_TruckId",
                table: "Deliveries");

            migrationBuilder.DropIndex(
                name: "IX_Deliveries_TruckId",
                table: "Deliveries");

            migrationBuilder.DropColumn(
                name: "MaxCapacity",
                table: "Trucks");

            migrationBuilder.DropColumn(
                name: "TruckId",
                table: "Deliveries");

            migrationBuilder.AlterColumn<int>(
                name: "CurrentLoad",
                table: "Trucks",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DeliveryId",
                table: "Trucks",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Origin",
                table: "Deliveries",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Destination",
                table: "Deliveries",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.CreateIndex(
                name: "IX_Trucks_DeliveryId",
                table: "Trucks",
                column: "DeliveryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trucks_Deliveries_DeliveryId",
                table: "Trucks",
                column: "DeliveryId",
                principalTable: "Deliveries",
                principalColumn: "Id");
        }
    }
}
