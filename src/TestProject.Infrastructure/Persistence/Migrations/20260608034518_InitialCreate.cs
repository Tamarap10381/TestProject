using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TestProject.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER DATABASE CHARACTER SET utf8mb4;");

            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS `TestProjectRoles` (
                    `Id` int NOT NULL AUTO_INCREMENT,
                    `Name` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
                    CONSTRAINT `PK_TestProjectRoles` PRIMARY KEY (`Id`),
                    UNIQUE KEY `IX_TestProjectRoles_Name` (`Name`)
                ) CHARACTER SET=utf8mb4;
                """);

            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS `TestProjectUsers` (
                    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
                    `UserName` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
                    `PasswordHash` longtext CHARACTER SET utf8mb4 NOT NULL,
                    CONSTRAINT `PK_TestProjectUsers` PRIMARY KEY (`Id`),
                    UNIQUE KEY `IX_TestProjectUsers_UserName` (`UserName`)
                ) CHARACTER SET=utf8mb4;
                """);

            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS `TestProjectTransactions` (
                    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
                    `Amount` decimal(18,2) NOT NULL,
                    `Currency` varchar(3) CHARACTER SET utf8mb4 NOT NULL,
                    `Description` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
                    `Status` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
                    `RequestedByUserId` char(36) COLLATE ascii_general_ci NOT NULL,
                    `AuthorizedByUserId` char(36) COLLATE ascii_general_ci NULL,
                    `CreatedAt` datetime(6) NOT NULL,
                    `UpdatedAt` datetime(6) NULL,
                    `AuthorizedAt` datetime(6) NULL,
                    CONSTRAINT `PK_TestProjectTransactions` PRIMARY KEY (`Id`),
                    KEY `IX_TestProjectTransactions_AuthorizedByUserId` (`AuthorizedByUserId`),
                    KEY `IX_TestProjectTransactions_RequestedByUserId` (`RequestedByUserId`),
                    CONSTRAINT `FK_TestProjectTransactions_TestProjectUsers_AuthorizedByUserId`
                        FOREIGN KEY (`AuthorizedByUserId`) REFERENCES `TestProjectUsers` (`Id`) ON DELETE RESTRICT,
                    CONSTRAINT `FK_TestProjectTransactions_TestProjectUsers_RequestedByUserId`
                        FOREIGN KEY (`RequestedByUserId`) REFERENCES `TestProjectUsers` (`Id`) ON DELETE RESTRICT
                ) CHARACTER SET=utf8mb4;
                """);

            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS `TestProjectUserRoles` (
                    `RolesId` int NOT NULL,
                    `UsersId` char(36) COLLATE ascii_general_ci NOT NULL,
                    CONSTRAINT `PK_TestProjectUserRoles` PRIMARY KEY (`RolesId`, `UsersId`),
                    KEY `IX_TestProjectUserRoles_UsersId` (`UsersId`),
                    CONSTRAINT `FK_TestProjectUserRoles_TestProjectRoles_RolesId`
                        FOREIGN KEY (`RolesId`) REFERENCES `TestProjectRoles` (`Id`) ON DELETE CASCADE,
                    CONSTRAINT `FK_TestProjectUserRoles_TestProjectUsers_UsersId`
                        FOREIGN KEY (`UsersId`) REFERENCES `TestProjectUsers` (`Id`) ON DELETE CASCADE
                ) CHARACTER SET=utf8mb4;
                """);

            migrationBuilder.Sql("""
                INSERT IGNORE INTO `TestProjectRoles` (`Id`, `Name`)
                VALUES (1, 'Operator'), (2, 'Controller');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestProjectTransactions");

            migrationBuilder.DropTable(
                name: "TestProjectUserRoles");

            migrationBuilder.DropTable(
                name: "TestProjectRoles");

            migrationBuilder.DropTable(
                name: "TestProjectUsers");
        }
    }
}
