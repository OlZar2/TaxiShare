using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CarModelTextSearchIndexMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM sys.fulltext_catalogs WHERE name = 'ftCatalog')
                BEGIN
                 CREATE FULLTEXT CATALOG ftCatalog AS DEFAULT;
                END
            """, suppressTransaction: true);

            migrationBuilder.Sql("""
                IF NOT EXISTS (
                 SELECT 1
                 FROM sys.fulltext_indexes fi
                 WHERE fi.object_id = OBJECT_ID('dbo.CarModels')
                )
                BEGIN
                 CREATE FULLTEXT INDEX ON dbo.CarModels
                 (
                     SearchText LANGUAGE 1033,
                     SearchTextRus LANGUAGE 1049
                 )
                 KEY INDEX PK_CarModels
                 ON ftCatalog
                 WITH CHANGE_TRACKING AUTO;
                END
            """, suppressTransaction: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                 SELECT 1
                 FROM sys.fulltext_indexes fi
                 WHERE fi.object_id = OBJECT_ID('dbo.CarModels')
                )
                BEGIN
                 DROP FULLTEXT INDEX ON dbo.CarModels;
                END
            """, suppressTransaction: true);

            migrationBuilder.Sql("""
                IF EXISTS (
                 SELECT 1
                 FROM sys.fulltext_catalogs
                 WHERE name = 'ftCatalog'
                )
                AND NOT EXISTS (
                 SELECT 1
                 FROM sys.fulltext_indexes fi
                 INNER JOIN sys.fulltext_catalogs fc
                     ON fi.fulltext_catalog_id = fc.fulltext_catalog_id
                 WHERE fc.name = 'ftCatalog'
                )
                BEGIN
                 DROP FULLTEXT CATALOG ftCatalog;
                END
            """, suppressTransaction: true);
        }
    }
}
