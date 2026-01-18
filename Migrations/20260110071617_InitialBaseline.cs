using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VillageOutbreakAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialBaseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Baseline migration – schema already exists
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No rollback for baseline
        }
    }
}
