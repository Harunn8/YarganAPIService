using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YarganCore.Migrations
{
    /// <summary>
    /// Silinen DataInUse ve GroundStationWithTleDatas migration'larının yerine geçer.
    /// O migration'lar bazı veritabanlarında kısmen uygulandığı için adımlar IF (NOT) EXISTS ile
    /// yazıldı: hangi adımda kalmış olursa olsun veritabanı aynı şemaya ulaşır.
    /// </summary>
    public partial class GroundStationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TABLE IF EXISTS "DataInUses";
                DROP TABLE IF EXISTS "DataInUse";

                CREATE TABLE IF NOT EXISTS "Role" (
                    "Id" uuid NOT NULL,
                    "Name" text NOT NULL,
                    "Permissions" text[] NOT NULL,
                    "UpdateDate" timestamp without time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL,
                    CONSTRAINT "PK_Role" PRIMARY KEY ("Id")
                );

                CREATE TABLE IF NOT EXISTS "GroundStations" (
                    "Id" uuid NOT NULL,
                    "Name" text NOT NULL,
                    "Latitude" double precision NOT NULL,
                    "Longitude" double precision NOT NULL,
                    "Altitude" double precision NOT NULL,
                    "StartAt" timestamp without time zone NOT NULL,
                    "EndAt" timestamp without time zone NOT NULL,
                    "MinElevation" integer NOT NULL,
                    "SetupTime" integer NOT NULL,
                    "UpdateDate" timestamp without time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL,
                    CONSTRAINT "PK_GroundStations" PRIMARY KEY ("Id")
                );

                ALTER TABLE "GroundStations" ADD COLUMN IF NOT EXISTS "TleDatas" jsonb NOT NULL DEFAULT '[]';
                ALTER TABLE "GroundStations" ALTER COLUMN "TleDatas" SET DEFAULT '[]';
                UPDATE "GroundStations" SET "TleDatas" = '[]' WHERE "TleDatas" = '{}';

                ALTER TABLE "SatellitePasses" ADD COLUMN IF NOT EXISTS "GroundStationId" uuid NOT NULL
                    DEFAULT '00000000-0000-0000-0000-000000000000';
                """);

            // Eski TLE tabloları artık kullanılmıyor, ama içinde kayıt varsa silinmez.
            migrationBuilder.Sql("""
                DO $$
                DECLARE
                    old_table text;
                    has_rows boolean;
                BEGIN
                    FOREACH old_table IN ARRAY ARRAY['TleData', 'Tle'] LOOP
                        IF to_regclass(format('%I', old_table)) IS NOT NULL THEN
                            EXECUTE format('SELECT EXISTS (SELECT 1 FROM %I)', old_table) INTO has_rows;
                            IF has_rows THEN
                                RAISE NOTICE '% tablosunda kayıt var, silinmedi.', old_table;
                            ELSE
                                EXECUTE format('DROP TABLE %I', old_table);
                            END IF;
                        END IF;
                    END LOOP;
                END $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS "Tle" (
                    "Id" uuid NOT NULL,
                    "Name" text NOT NULL,
                    "Latitude" double precision NOT NULL,
                    "Longitude" double precision NOT NULL,
                    "Altitude" double precision NOT NULL,
                    "MinElevation" double precision NOT NULL,
                    "StartAt" timestamp without time zone NOT NULL,
                    "EndAt" timestamp without time zone NOT NULL,
                    "SetupInterval" integer NOT NULL,
                    "UpdateDate" timestamp without time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL,
                    "TleData" jsonb,
                    CONSTRAINT "PK_Tle" PRIMARY KEY ("Id")
                );

                ALTER TABLE "SatellitePasses" DROP COLUMN "GroundStationId";
                DROP TABLE IF EXISTS "TleData";
                DROP TABLE "GroundStations";
                DROP TABLE "Role";
                """);
        }
    }
}
