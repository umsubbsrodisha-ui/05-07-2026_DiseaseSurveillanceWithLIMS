using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UPHC.SurveillanceDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddBmcLocalitiesFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bmc_localities",
                columns: table => new
                {
                    sl_no = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    locality_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ward_no = table.Column<int>(type: "integer", nullable: false),
                    zone_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bmc_localities", x => x.sl_no);
                });

            migrationBuilder.InsertData(
                table: "bmc_localities",
                columns: new[] { "sl_no", "locality_name", "ward_no", "zone_name" },
                values: new object[,]
                {
                    { 1, "Prasanti Vihar", 1, "North Zone" },
                    { 2, "Info City Area", 1, "North Zone" },
                    { 3, "KIIT Campus", 1, "North Zone" },
                    { 4, "Maruti Vihar", 1, "North Zone" },
                    { 5, "Trishna Enclave", 1, "North Zone" },
                    { 6, "Adarsha Vihar", 1, "North Zone" },
                    { 7, "KIIT Square", 1, "North Zone" },
                    { 8, "Star City Area", 2, "North Zone" },
                    { 9, "Kalarahanga", 2, "North Zone" },
                    { 10, "Nandan Vihar", 2, "North Zone" },
                    { 11, "Laxmi Vihar", 2, "North Zone" },
                    { 12, "Raghunathpur", 2, "North Zone" },
                    { 13, "Patia Village", 3, "North Zone" },
                    { 14, "Kanan Vihar", 3, "North Zone" },
                    { 15, "Shree Vihar", 3, "North Zone" },
                    { 16, "Damana Village", 3, "North Zone" },
                    { 17, "Padkeshari Vihar", 3, "North Zone" },
                    { 18, "Pahal", 4, "North Zone" },
                    { 19, "Nakhara", 4, "North Zone" },
                    { 20, "Hanspal", 4, "North Zone" },
                    { 21, "Rudrapur", 4, "North Zone" },
                    { 22, "Chakeisihani", 5, "North Zone" },
                    { 23, "Mancheswar Village", 5, "North Zone" },
                    { 24, "Satya Vihar", 5, "North Zone" },
                    { 25, "Bhagabat Sandhan", 5, "North Zone" },
                    { 26, "Sailashree Vihar", 6, "North Zone" },
                    { 27, "Sishu Vihar", 6, "North Zone" },
                    { 28, "Silicon College Area", 6, "North Zone" },
                    { 29, "Niladri Vihar", 7, "North Zone" },
                    { 30, "Chandrasekharpur", 7, "North Zone" },
                    { 31, "Maitri Vihar", 7, "North Zone" },
                    { 32, "Rail Vihar", 8, "North Zone" },
                    { 33, "Nalco Nagar", 8, "North Zone" },
                    { 34, "CSpur BDA Colony", 8, "North Zone" },
                    { 35, "Lumbini Vihar", 9, "North Zone" },
                    { 36, "Doordarshan Colony", 9, "North Zone" },
                    { 37, "Gajapati Nagar", 10, "North Zone" },
                    { 38, "Damana Square Area", 10, "North Zone" },
                    { 39, "VSS Nagar", 11, "North Zone" },
                    { 40, "Sainik School Area", 12, "North Zone" },
                    { 41, "Gadakana", 12, "North Zone" },
                    { 42, "Mancheswar Industrial Area", 13, "North Zone" },
                    { 43, "Bhoi Nagar", 14, "North Zone" },
                    { 44, "Utkal University Campus", 14, "North Zone" },
                    { 45, "Vani Vihar", 14, "North Zone" },
                    { 46, "Acharya Vihar", 27, "North Zone" },
                    { 47, "New AG Colony", 27, "North Zone" },
                    { 48, "Regional Science Park Area", 27, "North Zone" },
                    { 49, "Ghatikia", 23, "South-West Zone" },
                    { 50, "SUM Hospital Area", 23, "South-West Zone" },
                    { 51, "Kalinga Studio Area", 23, "South-West Zone" },
                    { 52, "Baramunda Housing Board", 24, "South-West Zone" },
                    { 53, "Jagannath Vihar", 24, "South-West Zone" },
                    { 54, "IRC Village", 25, "South-West Zone" },
                    { 55, "ISKCON Temple Area", 25, "South-West Zone" },
                    { 56, "Jayadev Vihar", 26, "South-West Zone" },
                    { 57, "Indradhanu Market Area", 26, "South-West Zone" },
                    { 58, "Nayapalli", 43, "South-West Zone" },
                    { 59, "Behera Sahi", 43, "South-West Zone" },
                    { 60, "Rental Colony", 44, "South-West Zone" },
                    { 61, "CRPF Square Area", 44, "South-West Zone" },
                    { 62, "Unit 8", 40, "South-West Zone" },
                    { 63, "Gopabandhu Nagar", 40, "South-West Zone" },
                    { 64, "Shastri Nagar", 40, "South-West Zone" },
                    { 65, "Kalinga Stadium Area", 47, "South-West Zone" },
                    { 66, "Unit 6", 47, "South-West Zone" },
                    { 67, "Forest Park", 47, "South-West Zone" },
                    { 68, "Aiginia", 61, "South-West Zone" },
                    { 69, "Kolathia", 61, "South-West Zone" },
                    { 70, "Khandagiri Hills", 61, "South-West Zone" },
                    { 71, "Dharma Vihar", 63, "South-West Zone" },
                    { 72, "Barabari", 63, "South-West Zone" },
                    { 73, "Jagamara", 63, "South-West Zone" },
                    { 74, "Panchasakha Nagar", 64, "South-West Zone" },
                    { 75, "ITER College Area", 64, "South-West Zone" },
                    { 76, "Jadupur", 64, "South-West Zone" },
                    { 77, "Dumduma Phase 1", 65, "South-West Zone" },
                    { 78, "Dumduma Phase 2", 65, "South-West Zone" },
                    { 79, "Patrapada", 65, "South-West Zone" },
                    { 80, "Bhagabanpur", 65, "South-West Zone" },
                    { 81, "Gothapatna", 66, "South-West Zone" },
                    { 82, "Shampur", 66, "South-West Zone" },
                    { 83, "Subudhipur", 66, "South-West Zone" },
                    { 84, "Malipada", 66, "South-West Zone" },
                    { 85, "Kalinga Nagar Sector 1", 22, "South-West Zone" },
                    { 86, "Kalinga Nagar Sector 2", 22, "South-West Zone" },
                    { 87, "Kalinga Nagar Sector 3", 22, "South-West Zone" },
                    { 88, "Kalinga Nagar Sector 4", 22, "South-West Zone" },
                    { 89, "Tomando", 15, "South-West Zone" },
                    { 90, "Jharapada", 32, "South-East Zone" },
                    { 91, "Shanti Nagar", 32, "South-East Zone" },
                    { 92, "Laxmisagar", 33, "South-East Zone" },
                    { 93, "Satya Nagar", 34, "South-East Zone" },
                    { 94, "Kharavela Nagar", 34, "South-East Zone" },
                    { 95, "Unit 9", 34, "South-East Zone" },
                    { 96, "Saheed Nagar", 37, "South-East Zone" },
                    { 97, "Bhouma Nagar", 37, "South-East Zone" },
                    { 98, "Unit 1", 41, "South-East Zone" },
                    { 99, "Unit 2", 41, "South-East Zone" },
                    { 100, "Ashok Nagar", 41, "South-East Zone" },
                    { 101, "Unit 3", 42, "South-East Zone" },
                    { 102, "Madhusudan Nagar", 46, "South-East Zone" },
                    { 103, "Unit 4", 46, "South-East Zone" },
                    { 104, "Bapuji Nagar", 48, "South-East Zone" },
                    { 105, "Kedarpalli", 48, "South-East Zone" },
                    { 106, "Naveen Niwas Area", 48, "South-East Zone" },
                    { 107, "Pokhariput", 49, "South-East Zone" },
                    { 108, "Lingaraj Vihar", 49, "South-East Zone" },
                    { 109, "Ananta Vihar", 49, "South-East Zone" },
                    { 110, "Airport Area", 51, "South-East Zone" },
                    { 111, "Pallashpalli", 51, "South-East Zone" },
                    { 112, "Bhimpur", 51, "South-East Zone" },
                    { 113, "Nageswar Tangi", 55, "South-East Zone" },
                    { 114, "Goutam Nagar", 55, "South-East Zone" },
                    { 115, "Gosagareswar", 55, "South-East Zone" },
                    { 116, "BJB Nagar", 56, "South-East Zone" },
                    { 117, "Museum Colony", 56, "South-East Zone" },
                    { 118, "Badagada Brit Colony", 57, "South-East Zone" },
                    { 119, "Pandaba Nagar", 57, "South-East Zone" },
                    { 120, "Tankapani Road", 58, "South-East Zone" },
                    { 121, "Brahmeswar Temple Area", 58, "South-East Zone" },
                    { 122, "Old Town", 59, "South-East Zone" },
                    { 123, "Samantarapur", 59, "South-East Zone" },
                    { 124, "Lingaraj Nagar", 59, "South-East Zone" },
                    { 125, "Bhimatangi Housing Board", 60, "South-East Zone" },
                    { 126, "Poonama Gate Area", 60, "South-East Zone" },
                    { 127, "Sundarpada", 67, "South-East Zone" },
                    { 128, "Kapila Prasad Village", 67, "South-East Zone" },
                    { 129, "Air Field Area", 67, "South-East Zone" },
                    { 130, "Kesura", 58, "South-East Zone" },
                    { 131, "Joka", 58, "South-East Zone" },
                    { 132, "Bankual", 58, "South-East Zone" },
                    { 133, "Sisupalgarh", 58, "South-East Zone" },
                    { 134, "Nuagaon", 58, "South-East Zone" },
                    { 135, "Kapileswar", 59, "South-East Zone" },
                    { 136, "Chintamaniswar", 33, "South-East Zone" },
                    { 137, "Bomikhal", 33, "South-East Zone" },
                    { 138, "Cuttack Road Area", 33, "South-East Zone" },
                    { 139, "Dhauli Area", 67, "South-East Zone" },
                    { 140, "Govind Prasad", 32, "South-East Zone" }
                });

            migrationBuilder.CreateIndex(
                name: "idx_locality_name",
                table: "bmc_localities",
                column: "locality_name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bmc_localities");
        }
    }
}
