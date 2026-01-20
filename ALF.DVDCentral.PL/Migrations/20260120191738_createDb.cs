using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ALF.DVDCentral.PL.Migrations
{
    /// <inheritdoc />
    public partial class createDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblCustomer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Address = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    City = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    State = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Zip = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false),
                    Phone = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCustomer_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblDirector",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDirector_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblFormat",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFormat_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblGenre",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblGenre_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblMovie",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    FormatId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DirectorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RatingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Cost = table.Column<double>(type: "float", nullable: false),
                    InStkQty = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMovie_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblMovieGenre",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MovieId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GenreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMovieGenre_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblOrder",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ShipDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblOrder_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblOrderItem",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    MovieId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Cost = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblOrderItem_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblRating",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRating_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblUser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    UserId = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: false),
                    Password = table.Column<string>(type: "varchar(28)", unicode: false, maxLength: 28, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUser_Id", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "tblCustomer",
                columns: new[] { "Id", "Address", "City", "FirstName", "LastName", "Phone", "State", "UserId", "Zip" },
                values: new object[,]
                {
                    { new Guid("32242627-989e-4e89-9fde-143ffaba499f"), "987 Willow Road", "Slinger", "John", "Doro", "9202623345", "WI", new Guid("b94ba245-27cf-4a62-bf90-d9cd29a81829"), "56495" },
                    { new Guid("63e94523-73b1-47e7-8ad7-2dde730db12c"), "159 Johnson Avenue", "Allenton", "Other", "Other", "9202623415", "WI", new Guid("d5ca2583-7f06-45be-b050-ef1b50581619"), "53142" },
                    { new Guid("a3f361a7-fdc9-4bc5-bf6c-77b49288cb56"), "159 Johnson Avenue", "Allenton", "Brian", "Foote", "9202623415", "WI", new Guid("d5ca2583-7f06-45be-b050-ef1b50581619"), "53142" },
                    { new Guid("e520e260-9aa0-4cb4-934c-73f25bc35ec7"), "453 Oak Street", "Fond du Lac", "Steve", "Marin", "9205879797", "WI", new Guid("870e09db-93a7-4b5f-a0ef-78a7b40333b7"), "54935" }
                });

            migrationBuilder.InsertData(
                table: "tblDirector",
                columns: new[] { "Id", "FirstName", "LastName" },
                values: new object[,]
                {
                    { new Guid("27ede9a9-6273-46f8-88c1-31767e70c9be"), "George", "Lucas" },
                    { new Guid("2eff3905-0a93-4782-8113-530f72fa04fc"), "Rob", "Reiner" },
                    { new Guid("4c692e81-a14e-43ae-8b4f-bfd47ee003a1"), "John", "Avildsen" },
                    { new Guid("9e2e42dd-eb36-4bab-869b-0a668e80b288"), "Clint", "Eastwood" },
                    { new Guid("e6feaafb-9ef1-40f8-bed4-acaf6bb46194"), "Steven", "Spielberg" },
                    { new Guid("f425d5bf-7972-4dde-8fd7-227ef0bad43a"), "Other", "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblFormat",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("2a4e08aa-1f9b-4db6-9fc3-94a77b50b586"), "VHS" },
                    { new Guid("392e3f7c-3b43-410e-aa98-a72910e731a0"), "Other" },
                    { new Guid("87d11ca2-ca12-46f6-acc1-e354f85775f5"), "DVD" },
                    { new Guid("efe2fe32-917d-4d6e-8eee-d32a8b13d96e"), "Blu-Ray" }
                });

            migrationBuilder.InsertData(
                table: "tblGenre",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("0744d33d-f76f-414d-8310-0767fe3a7e8f"), "Sci-Fi" },
                    { new Guid("13fd779d-2b8f-4eea-bf17-32df013cfa29"), "Musical" },
                    { new Guid("20c4f9ce-36d8-4ef1-a28b-606a8f168edb"), "Romance" },
                    { new Guid("4c67676e-fbc8-4e05-9b33-d5a425522d8f"), "Western" },
                    { new Guid("6195fc7f-7282-4e25-9d10-1217a7b44425"), "Horror" },
                    { new Guid("92850493-f0ab-4fd1-a2fb-b3110a229df6"), "Documentary" },
                    { new Guid("c72e49b2-ec2a-4d8f-a5d2-c26e528c24a5"), "Other" },
                    { new Guid("c8e7726e-2323-4813-975f-5059e2252d6a"), "Comedy" },
                    { new Guid("d0168733-b97c-4db5-af10-43ecd29db749"), "Mystery" },
                    { new Guid("fa555b04-1ade-4499-bcc1-5dd069d0fb82"), "Action" }
                });

            migrationBuilder.InsertData(
                table: "tblMovie",
                columns: new[] { "Id", "Cost", "Description", "DirectorId", "FormatId", "ImagePath", "InStkQty", "RatingId", "Title" },
                values: new object[,]
                {
                    { new Guid("14730d2e-7cc5-4490-8713-a7a47ac93d63"), 10.5, "Indiana Jones and the Last Crusade is a 1989 American action-adventure film directed by Steven Spielberg, from a story co-written by executive producer George Lucas.", new Guid("27ede9a9-6273-46f8-88c1-31767e70c9be"), new Guid("efe2fe32-917d-4d6e-8eee-d32a8b13d96e"), "IndianaJonesLastCrusade.jpg", 2, new Guid("b259fa7e-f874-43f0-a6b6-c947ae034cfc"), "Indiana Jones and the Last Crusade" },
                    { new Guid("2aae12d5-317f-4494-bdf7-787bd68ef591"), 6.9900000000000002, "Rocky is a 1976 American sports drama film directed by John G. Avildsen, written by and starring Sylvester Stallone.", new Guid("4c692e81-a14e-43ae-8b4f-bfd47ee003a1"), new Guid("2a4e08aa-1f9b-4db6-9fc3-94a77b50b586"), "Rocky.jpg", 2, new Guid("d7c13916-0302-44d0-8f7f-3aff003081e0"), "Rocky" },
                    { new Guid("5f94c426-ed11-4c15-ba1e-ff2b8daab05e"), 12.5, "The Princess Bride is a 1987 American fantasy adventure comedy film directed and co-produced by Rob Reiner, starring Cary Elwes, Robin Wright, Mandy Patinkin, Chris Sarandon, Wallace Shawn, André the Giant, and Christopher Guest.", new Guid("2eff3905-0a93-4782-8113-530f72fa04fc"), new Guid("efe2fe32-917d-4d6e-8eee-d32a8b13d96e"), "PrincessBride.jpg", 4, new Guid("1bda7ca8-07e4-48bf-be75-58879a1b2b05"), "The Princess Bride" },
                    { new Guid("6b04cb01-040e-4023-826a-a753ae320737"), 7.5, "Star Wars: Episode IV – A New Hope is a 1977 American epic space-opera film written and directed by George Lucas, produced by Lucasfilm and distributed by 20th Century Fox.", new Guid("e6feaafb-9ef1-40f8-bed4-acaf6bb46194"), new Guid("87d11ca2-ca12-46f6-acc1-e354f85775f5"), "StarWarsNewHope.jpg", 1, new Guid("a30c7717-8f44-4a84-8d4a-aef7a06df232"), "Star Wars: Episode IV – A New Hope" },
                    { new Guid("9afc1be2-f977-4c7d-9c7b-6e698dd9b25f"), 9.9900000000000002, "Pale Rider is a 1985 American Western film produced and directed by Clint Eastwood, who also stars in the lead role.", new Guid("e6feaafb-9ef1-40f8-bed4-acaf6bb46194"), new Guid("87d11ca2-ca12-46f6-acc1-e354f85775f5"), "PaleRider.jpg", 1, new Guid("a30c7717-8f44-4a84-8d4a-aef7a06df232"), "Pale Rider" },
                    { new Guid("e0b5de62-3d83-4cd6-a4fd-ee93e53ed43d"), 6.9900000000000002, "Other", new Guid("4c692e81-a14e-43ae-8b4f-bfd47ee003a1"), new Guid("2a4e08aa-1f9b-4db6-9fc3-94a77b50b586"), "Rocky.jpg", 2, new Guid("d7c13916-0302-44d0-8f7f-3aff003081e0"), "Other" },
                    { new Guid("e3ba69cb-a490-48c1-8bf2-e37cbee7fd86"), 8.9900000000000002, "Jaws is a 1975 American thriller film directed by Steven Spielberg and based on the Peter Benchley 1974 novel of the same name.", new Guid("e6feaafb-9ef1-40f8-bed4-acaf6bb46194"), new Guid("87d11ca2-ca12-46f6-acc1-e354f85775f5"), "Jaws1.jpg", 1, new Guid("a30c7717-8f44-4a84-8d4a-aef7a06df232"), "Jaws" }
                });

            migrationBuilder.InsertData(
                table: "tblMovieGenre",
                columns: new[] { "Id", "GenreId", "MovieId" },
                values: new object[,]
                {
                    { new Guid("05717005-41f2-4bbf-a55a-1bb21ce8e8ad"), new Guid("d0168733-b97c-4db5-af10-43ecd29db749"), new Guid("9afc1be2-f977-4c7d-9c7b-6e698dd9b25f") },
                    { new Guid("5f079bdb-7790-41be-bb9c-8025f1bddfd3"), new Guid("fa555b04-1ade-4499-bcc1-5dd069d0fb82"), new Guid("5f94c426-ed11-4c15-ba1e-ff2b8daab05e") },
                    { new Guid("6252b3ff-2ecc-40ff-8d2a-31a78a587f0d"), new Guid("6195fc7f-7282-4e25-9d10-1217a7b44425"), new Guid("14730d2e-7cc5-4490-8713-a7a47ac93d63") },
                    { new Guid("7bcf3a3b-f869-4ffb-8a15-005d27410a61"), new Guid("c8e7726e-2323-4813-975f-5059e2252d6a"), new Guid("5f94c426-ed11-4c15-ba1e-ff2b8daab05e") },
                    { new Guid("7bf73c55-e5ae-4b96-86fc-04340fbaee1b"), new Guid("92850493-f0ab-4fd1-a2fb-b3110a229df6"), new Guid("5f94c426-ed11-4c15-ba1e-ff2b8daab05e") },
                    { new Guid("891c495d-c314-43c9-b1ed-9c145fdee273"), new Guid("6195fc7f-7282-4e25-9d10-1217a7b44425"), new Guid("2aae12d5-317f-4494-bdf7-787bd68ef591") },
                    { new Guid("a0aef656-7c2d-4d23-ba1c-be8e08f48c99"), new Guid("0744d33d-f76f-414d-8310-0767fe3a7e8f"), new Guid("2aae12d5-317f-4494-bdf7-787bd68ef591") },
                    { new Guid("a3a15c0a-1672-4334-a76e-51543c02ab3c"), new Guid("13fd779d-2b8f-4eea-bf17-32df013cfa29"), new Guid("6b04cb01-040e-4023-826a-a753ae320737") },
                    { new Guid("b2e3c2f3-7543-4901-9d5c-4560a972249f"), new Guid("92850493-f0ab-4fd1-a2fb-b3110a229df6"), new Guid("2aae12d5-317f-4494-bdf7-787bd68ef591") },
                    { new Guid("c0117533-ceec-4588-af92-381270a1583f"), new Guid("6195fc7f-7282-4e25-9d10-1217a7b44425"), new Guid("6b04cb01-040e-4023-826a-a753ae320737") },
                    { new Guid("d5ba33c1-85ce-4dc0-b02c-54210566c705"), new Guid("0744d33d-f76f-414d-8310-0767fe3a7e8f"), new Guid("e3ba69cb-a490-48c1-8bf2-e37cbee7fd86") },
                    { new Guid("de8e2262-6c08-49b6-94f0-f5fb2b194a2a"), new Guid("92850493-f0ab-4fd1-a2fb-b3110a229df6"), new Guid("14730d2e-7cc5-4490-8713-a7a47ac93d63") },
                    { new Guid("e52fb01f-3814-4aba-9222-decdee41c570"), new Guid("6195fc7f-7282-4e25-9d10-1217a7b44425"), new Guid("e3ba69cb-a490-48c1-8bf2-e37cbee7fd86") }
                });

            migrationBuilder.InsertData(
                table: "tblOrder",
                columns: new[] { "Id", "CustomerId", "OrderDate", "ShipDate", "UserId" },
                values: new object[,]
                {
                    { new Guid("4eb8315c-3de3-4a1a-be7d-a6e203cfb6be"), new Guid("a3f361a7-fdc9-4bc5-bf6c-77b49288cb56"), new DateTime(2021, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("b94ba245-27cf-4a62-bf90-d9cd29a81829") },
                    { new Guid("61ab3ab4-2fa8-4d24-ac76-b0b108d19351"), new Guid("32242627-989e-4e89-9fde-143ffaba499f"), new DateTime(2017, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("b94ba245-27cf-4a62-bf90-d9cd29a81829") },
                    { new Guid("6ed45981-14c4-45f8-a66d-4853f5e509cd"), new Guid("a3f361a7-fdc9-4bc5-bf6c-77b49288cb56"), new DateTime(2022, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("d5ca2583-7f06-45be-b050-ef1b50581619") }
                });

            migrationBuilder.InsertData(
                table: "tblOrderItem",
                columns: new[] { "Id", "Cost", "MovieId", "OrderId", "Quantity" },
                values: new object[,]
                {
                    { new Guid("0b446897-dddc-4208-ac33-e68770d49f7a"), 10.99, new Guid("e3ba69cb-a490-48c1-8bf2-e37cbee7fd86"), new Guid("6ed45981-14c4-45f8-a66d-4853f5e509cd"), 1 },
                    { new Guid("10edba21-b75d-4963-ad3b-48eba0701ff6"), 8.9900000000000002, new Guid("2aae12d5-317f-4494-bdf7-787bd68ef591"), new Guid("4eb8315c-3de3-4a1a-be7d-a6e203cfb6be"), 1 },
                    { new Guid("43052010-49fe-4fa7-a409-053a644f4b3a"), 9.9900000000000002, new Guid("e3ba69cb-a490-48c1-8bf2-e37cbee7fd86"), new Guid("4eb8315c-3de3-4a1a-be7d-a6e203cfb6be"), 1 }
                });

            migrationBuilder.InsertData(
                table: "tblRating",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("1bda7ca8-07e4-48bf-be75-58879a1b2b05"), "PG" },
                    { new Guid("a30c7717-8f44-4a84-8d4a-aef7a06df232"), "PG-13" },
                    { new Guid("b259fa7e-f874-43f0-a6b6-c947ae034cfc"), "R" },
                    { new Guid("d7c13916-0302-44d0-8f7f-3aff003081e0"), "G" },
                    { new Guid("fc0c53f6-7003-454a-9d5e-fdc8c36a173b"), "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "FirstName", "LastName", "Password", "UserId" },
                values: new object[,]
                {
                    { new Guid("870e09db-93a7-4b5f-a0ef-78a7b40333b7"), "Steve", "Marin", "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "smarin" },
                    { new Guid("b94ba245-27cf-4a62-bf90-d9cd29a81829"), "John", "Doro", "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "jdoro" },
                    { new Guid("d5ca2583-7f06-45be-b050-ef1b50581619"), "Brian", "Foote", "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "bfoote" },
                    { new Guid("dc21f80e-17ed-4645-b7f9-32bfaf1bac4a"), "Other", "Other", "X1BEO/529yeajg8vCpiXXNv/OOk=", "sophie" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCustomer");

            migrationBuilder.DropTable(
                name: "tblDirector");

            migrationBuilder.DropTable(
                name: "tblFormat");

            migrationBuilder.DropTable(
                name: "tblGenre");

            migrationBuilder.DropTable(
                name: "tblMovie");

            migrationBuilder.DropTable(
                name: "tblMovieGenre");

            migrationBuilder.DropTable(
                name: "tblOrder");

            migrationBuilder.DropTable(
                name: "tblOrderItem");

            migrationBuilder.DropTable(
                name: "tblRating");

            migrationBuilder.DropTable(
                name: "tblUser");
        }
    }
}
