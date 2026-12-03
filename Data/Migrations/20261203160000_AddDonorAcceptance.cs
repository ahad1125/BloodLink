using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Web_Project.Models;

#nullable disable

namespace Web_Project.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261203160000_AddDonorAcceptance")]
public partial class AddDonorAcceptance : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "DonorId",
            table: "BloodRequests",
            type: "TEXT",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DonorId",
            table: "BloodRequests");
    }
}
