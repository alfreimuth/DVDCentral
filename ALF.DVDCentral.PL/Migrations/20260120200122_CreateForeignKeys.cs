using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ALF.DVDCentral.PL.Migrations
{
    /// <inheritdoc />
    public partial class CreateForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("32242627-989e-4e89-9fde-143ffaba499f"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("63e94523-73b1-47e7-8ad7-2dde730db12c"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("a3f361a7-fdc9-4bc5-bf6c-77b49288cb56"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("e520e260-9aa0-4cb4-934c-73f25bc35ec7"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("27ede9a9-6273-46f8-88c1-31767e70c9be"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("2eff3905-0a93-4782-8113-530f72fa04fc"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("4c692e81-a14e-43ae-8b4f-bfd47ee003a1"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("9e2e42dd-eb36-4bab-869b-0a668e80b288"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("e6feaafb-9ef1-40f8-bed4-acaf6bb46194"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("f425d5bf-7972-4dde-8fd7-227ef0bad43a"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("2a4e08aa-1f9b-4db6-9fc3-94a77b50b586"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("392e3f7c-3b43-410e-aa98-a72910e731a0"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("87d11ca2-ca12-46f6-acc1-e354f85775f5"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("efe2fe32-917d-4d6e-8eee-d32a8b13d96e"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("0744d33d-f76f-414d-8310-0767fe3a7e8f"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("13fd779d-2b8f-4eea-bf17-32df013cfa29"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("20c4f9ce-36d8-4ef1-a28b-606a8f168edb"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("4c67676e-fbc8-4e05-9b33-d5a425522d8f"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("6195fc7f-7282-4e25-9d10-1217a7b44425"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("92850493-f0ab-4fd1-a2fb-b3110a229df6"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("c72e49b2-ec2a-4d8f-a5d2-c26e528c24a5"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("c8e7726e-2323-4813-975f-5059e2252d6a"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("d0168733-b97c-4db5-af10-43ecd29db749"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("fa555b04-1ade-4499-bcc1-5dd069d0fb82"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("14730d2e-7cc5-4490-8713-a7a47ac93d63"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("2aae12d5-317f-4494-bdf7-787bd68ef591"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("5f94c426-ed11-4c15-ba1e-ff2b8daab05e"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("6b04cb01-040e-4023-826a-a753ae320737"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("9afc1be2-f977-4c7d-9c7b-6e698dd9b25f"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("e0b5de62-3d83-4cd6-a4fd-ee93e53ed43d"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("e3ba69cb-a490-48c1-8bf2-e37cbee7fd86"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("05717005-41f2-4bbf-a55a-1bb21ce8e8ad"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("5f079bdb-7790-41be-bb9c-8025f1bddfd3"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("6252b3ff-2ecc-40ff-8d2a-31a78a587f0d"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("7bcf3a3b-f869-4ffb-8a15-005d27410a61"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("7bf73c55-e5ae-4b96-86fc-04340fbaee1b"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("891c495d-c314-43c9-b1ed-9c145fdee273"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("a0aef656-7c2d-4d23-ba1c-be8e08f48c99"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("a3a15c0a-1672-4334-a76e-51543c02ab3c"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("b2e3c2f3-7543-4901-9d5c-4560a972249f"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("c0117533-ceec-4588-af92-381270a1583f"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("d5ba33c1-85ce-4dc0-b02c-54210566c705"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("de8e2262-6c08-49b6-94f0-f5fb2b194a2a"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("e52fb01f-3814-4aba-9222-decdee41c570"));

            migrationBuilder.DeleteData(
                table: "tblOrder",
                keyColumn: "Id",
                keyValue: new Guid("4eb8315c-3de3-4a1a-be7d-a6e203cfb6be"));

            migrationBuilder.DeleteData(
                table: "tblOrder",
                keyColumn: "Id",
                keyValue: new Guid("61ab3ab4-2fa8-4d24-ac76-b0b108d19351"));

            migrationBuilder.DeleteData(
                table: "tblOrder",
                keyColumn: "Id",
                keyValue: new Guid("6ed45981-14c4-45f8-a66d-4853f5e509cd"));

            migrationBuilder.DeleteData(
                table: "tblOrderItem",
                keyColumn: "Id",
                keyValue: new Guid("0b446897-dddc-4208-ac33-e68770d49f7a"));

            migrationBuilder.DeleteData(
                table: "tblOrderItem",
                keyColumn: "Id",
                keyValue: new Guid("10edba21-b75d-4963-ad3b-48eba0701ff6"));

            migrationBuilder.DeleteData(
                table: "tblOrderItem",
                keyColumn: "Id",
                keyValue: new Guid("43052010-49fe-4fa7-a409-053a644f4b3a"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("1bda7ca8-07e4-48bf-be75-58879a1b2b05"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("a30c7717-8f44-4a84-8d4a-aef7a06df232"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("b259fa7e-f874-43f0-a6b6-c947ae034cfc"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("d7c13916-0302-44d0-8f7f-3aff003081e0"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("fc0c53f6-7003-454a-9d5e-fdc8c36a173b"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("870e09db-93a7-4b5f-a0ef-78a7b40333b7"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("b94ba245-27cf-4a62-bf90-d9cd29a81829"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("d5ca2583-7f06-45be-b050-ef1b50581619"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("dc21f80e-17ed-4645-b7f9-32bfaf1bac4a"));

            migrationBuilder.InsertData(
                table: "tblDirector",
                columns: new[] { "Id", "FirstName", "LastName" },
                values: new object[,]
                {
                    { new Guid("3ea47adf-52b7-4f5b-b1de-2ac5b3fe6639"), "Clint", "Eastwood" },
                    { new Guid("95437f7a-b7f8-4146-b316-2401d820a4b3"), "Rob", "Reiner" },
                    { new Guid("9ad766ed-efcd-4c78-b268-d6cd91c7ac5e"), "George", "Lucas" },
                    { new Guid("d3b93ff6-0d06-4414-849e-6a2d45bf326c"), "Steven", "Spielberg" },
                    { new Guid("d8f12fd7-b044-4b1e-9652-117741538eab"), "John", "Avildsen" },
                    { new Guid("f54aea4b-db7b-47aa-90c4-5ff20aa45c2b"), "Other", "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblFormat",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("0aa89677-f4a3-4bed-9ab8-089a72a741ae"), "Blu-Ray" },
                    { new Guid("1c473511-750f-41ce-96d6-6c01536d4fbb"), "VHS" },
                    { new Guid("88f6b2d0-cd8d-4788-9e22-4314565793ac"), "DVD" },
                    { new Guid("c3d75c86-a813-47ff-b396-b33ef4b6ca45"), "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblGenre",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("07c2b706-3582-4977-938d-d1b40bde3c2c"), "Other" },
                    { new Guid("097e3a69-393c-4629-8c45-fd8c503d7e4f"), "Documentary" },
                    { new Guid("3d8f10e7-6eb4-4232-83a7-61a77a3eb981"), "Action" },
                    { new Guid("52d41497-62c7-4287-a917-4f1767c162aa"), "Mystery" },
                    { new Guid("6c3c130a-bcc6-4e26-a6c3-1a712540fe3a"), "Horror" },
                    { new Guid("9849a2df-3307-4b2d-9ce0-cdad1f7861f7"), "Comedy" },
                    { new Guid("c438f7f1-9deb-4f8e-8f12-b2895c81f376"), "Romance" },
                    { new Guid("d5a2018e-f557-4e48-ac15-2ec435b25a4a"), "Sci-Fi" },
                    { new Guid("d792e940-2358-4636-acfd-42ec8ae33f89"), "Musical" },
                    { new Guid("e4413bb4-c68a-4c7a-a619-c2ddcaf067a3"), "Western" }
                });

            migrationBuilder.InsertData(
                table: "tblRating",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("9809f5ca-53c3-478c-af1d-14146a1b65da"), "PG-13" },
                    { new Guid("d9b50d1b-e487-44a1-8112-b12e12533693"), "PG" },
                    { new Guid("e8e08ad5-4735-4128-9a79-430d9d6974aa"), "G" },
                    { new Guid("f04b9be5-cb5e-4f76-ac2e-fe53815f6832"), "R" },
                    { new Guid("f801e29b-f7d5-4c3f-b72b-9a36f8314b44"), "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "FirstName", "LastName", "Password", "UserId" },
                values: new object[,]
                {
                    { new Guid("03653ace-7a01-489d-b57b-3a8566687186"), "Brian", "Foote", "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "bfoote" },
                    { new Guid("09c17a23-1592-4f1c-a28d-326ae1bbd311"), "Steve", "Marin", "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "smarin" },
                    { new Guid("888e0a4e-173d-40e1-8302-4d852545f08d"), "Other", "Other", "X1BEO/529yeajg8vCpiXXNv/OOk=", "sophie" },
                    { new Guid("d1f25f40-b2b9-4951-8e58-739a6cb6f3c4"), "John", "Doro", "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "jdoro" }
                });

            migrationBuilder.InsertData(
                table: "tblCustomer",
                columns: new[] { "Id", "Address", "City", "FirstName", "LastName", "Phone", "State", "UserId", "Zip" },
                values: new object[,]
                {
                    { new Guid("0f97514b-8f77-4a9b-9047-9249056d07a0"), "159 Johnson Avenue", "Allenton", "Brian", "Foote", "9202623415", "WI", new Guid("03653ace-7a01-489d-b57b-3a8566687186"), "53142" },
                    { new Guid("8ae9e867-598d-4569-b078-8ba125ff2cf6"), "159 Johnson Avenue", "Allenton", "Other", "Other", "9202623415", "WI", new Guid("03653ace-7a01-489d-b57b-3a8566687186"), "53142" },
                    { new Guid("9dc6e338-c9c6-413f-9122-1a86c9387ddf"), "987 Willow Road", "Slinger", "John", "Doro", "9202623345", "WI", new Guid("d1f25f40-b2b9-4951-8e58-739a6cb6f3c4"), "56495" },
                    { new Guid("ae2810a0-7631-471f-a524-3cb3d5e9543c"), "453 Oak Street", "Fond du Lac", "Steve", "Marin", "9205879797", "WI", new Guid("09c17a23-1592-4f1c-a28d-326ae1bbd311"), "54935" }
                });

            migrationBuilder.InsertData(
                table: "tblMovie",
                columns: new[] { "Id", "Cost", "Description", "DirectorId", "FormatId", "ImagePath", "InStkQty", "RatingId", "Title" },
                values: new object[,]
                {
                    { new Guid("362948a9-dfdd-4c82-abee-a01f296adc1b"), 6.9900000000000002, "Other", new Guid("d8f12fd7-b044-4b1e-9652-117741538eab"), new Guid("1c473511-750f-41ce-96d6-6c01536d4fbb"), "Rocky.jpg", 2, new Guid("e8e08ad5-4735-4128-9a79-430d9d6974aa"), "Other" },
                    { new Guid("3ad24231-4a2e-4eb8-8717-9594d14531f9"), 7.5, "Star Wars: Episode IV – A New Hope is a 1977 American epic space-opera film written and directed by George Lucas, produced by Lucasfilm and distributed by 20th Century Fox.", new Guid("d3b93ff6-0d06-4414-849e-6a2d45bf326c"), new Guid("88f6b2d0-cd8d-4788-9e22-4314565793ac"), "StarWarsNewHope.jpg", 1, new Guid("9809f5ca-53c3-478c-af1d-14146a1b65da"), "Star Wars: Episode IV – A New Hope" },
                    { new Guid("7e34d61c-3871-415d-a161-ab288ab40369"), 9.9900000000000002, "Pale Rider is a 1985 American Western film produced and directed by Clint Eastwood, who also stars in the lead role.", new Guid("d3b93ff6-0d06-4414-849e-6a2d45bf326c"), new Guid("88f6b2d0-cd8d-4788-9e22-4314565793ac"), "PaleRider.jpg", 1, new Guid("9809f5ca-53c3-478c-af1d-14146a1b65da"), "Pale Rider" },
                    { new Guid("9f9e8d14-e354-4f2e-a91e-c222e51f7ff5"), 12.5, "The Princess Bride is a 1987 American fantasy adventure comedy film directed and co-produced by Rob Reiner, starring Cary Elwes, Robin Wright, Mandy Patinkin, Chris Sarandon, Wallace Shawn, André the Giant, and Christopher Guest.", new Guid("95437f7a-b7f8-4146-b316-2401d820a4b3"), new Guid("0aa89677-f4a3-4bed-9ab8-089a72a741ae"), "PrincessBride.jpg", 4, new Guid("d9b50d1b-e487-44a1-8112-b12e12533693"), "The Princess Bride" },
                    { new Guid("a01f3df3-00a2-45da-ac51-7686d83a0eba"), 8.9900000000000002, "Jaws is a 1975 American thriller film directed by Steven Spielberg and based on the Peter Benchley 1974 novel of the same name.", new Guid("d3b93ff6-0d06-4414-849e-6a2d45bf326c"), new Guid("88f6b2d0-cd8d-4788-9e22-4314565793ac"), "Jaws1.jpg", 1, new Guid("9809f5ca-53c3-478c-af1d-14146a1b65da"), "Jaws" },
                    { new Guid("e9d5d145-9a02-428d-ab2d-a7827ce67cd5"), 10.5, "Indiana Jones and the Last Crusade is a 1989 American action-adventure film directed by Steven Spielberg, from a story co-written by executive producer George Lucas.", new Guid("9ad766ed-efcd-4c78-b268-d6cd91c7ac5e"), new Guid("0aa89677-f4a3-4bed-9ab8-089a72a741ae"), "IndianaJonesLastCrusade.jpg", 2, new Guid("f04b9be5-cb5e-4f76-ac2e-fe53815f6832"), "Indiana Jones and the Last Crusade" },
                    { new Guid("f69be7c8-fe15-421b-861f-e5a6d73d79c9"), 6.9900000000000002, "Rocky is a 1976 American sports drama film directed by John G. Avildsen, written by and starring Sylvester Stallone.", new Guid("d8f12fd7-b044-4b1e-9652-117741538eab"), new Guid("1c473511-750f-41ce-96d6-6c01536d4fbb"), "Rocky.jpg", 2, new Guid("e8e08ad5-4735-4128-9a79-430d9d6974aa"), "Rocky" }
                });

            migrationBuilder.InsertData(
                table: "tblMovieGenre",
                columns: new[] { "Id", "GenreId", "MovieId" },
                values: new object[,]
                {
                    { new Guid("03478ee9-6308-418c-b2ee-e836cf9b9a07"), new Guid("52d41497-62c7-4287-a917-4f1767c162aa"), new Guid("7e34d61c-3871-415d-a161-ab288ab40369") },
                    { new Guid("0c9ca241-0038-4300-b636-2c0096ca49af"), new Guid("097e3a69-393c-4629-8c45-fd8c503d7e4f"), new Guid("f69be7c8-fe15-421b-861f-e5a6d73d79c9") },
                    { new Guid("1ec44f7e-7a06-46f9-bceb-86ee8e004614"), new Guid("097e3a69-393c-4629-8c45-fd8c503d7e4f"), new Guid("e9d5d145-9a02-428d-ab2d-a7827ce67cd5") },
                    { new Guid("2140e878-c24f-48ba-8032-15c10fa6f860"), new Guid("3d8f10e7-6eb4-4232-83a7-61a77a3eb981"), new Guid("9f9e8d14-e354-4f2e-a91e-c222e51f7ff5") },
                    { new Guid("761da7df-ce03-4993-8197-49fa02feb7ec"), new Guid("6c3c130a-bcc6-4e26-a6c3-1a712540fe3a"), new Guid("3ad24231-4a2e-4eb8-8717-9594d14531f9") },
                    { new Guid("782605b8-9a18-4a39-b7e7-28a10607fe77"), new Guid("6c3c130a-bcc6-4e26-a6c3-1a712540fe3a"), new Guid("a01f3df3-00a2-45da-ac51-7686d83a0eba") },
                    { new Guid("78f7e573-3173-4a0c-942f-0f82a521f59d"), new Guid("097e3a69-393c-4629-8c45-fd8c503d7e4f"), new Guid("9f9e8d14-e354-4f2e-a91e-c222e51f7ff5") },
                    { new Guid("8f154d5d-5063-4559-8499-56718e586eed"), new Guid("6c3c130a-bcc6-4e26-a6c3-1a712540fe3a"), new Guid("f69be7c8-fe15-421b-861f-e5a6d73d79c9") },
                    { new Guid("a2e3c4ed-93fd-4dbf-a0a7-b0c89cafe904"), new Guid("6c3c130a-bcc6-4e26-a6c3-1a712540fe3a"), new Guid("e9d5d145-9a02-428d-ab2d-a7827ce67cd5") },
                    { new Guid("a70e6765-1c1c-40a4-a946-9cc378c108c0"), new Guid("d5a2018e-f557-4e48-ac15-2ec435b25a4a"), new Guid("f69be7c8-fe15-421b-861f-e5a6d73d79c9") },
                    { new Guid("ab68e1cf-22e7-4cb0-86ef-438d255a7884"), new Guid("d5a2018e-f557-4e48-ac15-2ec435b25a4a"), new Guid("a01f3df3-00a2-45da-ac51-7686d83a0eba") },
                    { new Guid("ba535ac8-d377-4b3b-9054-2362757fc4cf"), new Guid("9849a2df-3307-4b2d-9ce0-cdad1f7861f7"), new Guid("9f9e8d14-e354-4f2e-a91e-c222e51f7ff5") },
                    { new Guid("e0f2a7be-9d90-4852-9fde-48c166daf8e7"), new Guid("d792e940-2358-4636-acfd-42ec8ae33f89"), new Guid("3ad24231-4a2e-4eb8-8717-9594d14531f9") }
                });

            migrationBuilder.InsertData(
                table: "tblOrder",
                columns: new[] { "Id", "CustomerId", "OrderDate", "ShipDate", "UserId" },
                values: new object[,]
                {
                    { new Guid("06fb4eb8-6065-45ca-97a8-6200f9374b89"), new Guid("0f97514b-8f77-4a9b-9047-9249056d07a0"), new DateTime(2021, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("d1f25f40-b2b9-4951-8e58-739a6cb6f3c4") },
                    { new Guid("1ff59cdd-2c99-46ad-9bd7-677f5c6a8f20"), new Guid("9dc6e338-c9c6-413f-9122-1a86c9387ddf"), new DateTime(2017, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("d1f25f40-b2b9-4951-8e58-739a6cb6f3c4") },
                    { new Guid("9958415c-4956-45b1-9427-ca3bbf469225"), new Guid("0f97514b-8f77-4a9b-9047-9249056d07a0"), new DateTime(2022, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("03653ace-7a01-489d-b57b-3a8566687186") }
                });

            migrationBuilder.InsertData(
                table: "tblOrderItem",
                columns: new[] { "Id", "Cost", "MovieId", "OrderId", "Quantity" },
                values: new object[,]
                {
                    { new Guid("714bcf83-440c-4f4c-a84e-3ee37cc2d943"), 9.9900000000000002, new Guid("a01f3df3-00a2-45da-ac51-7686d83a0eba"), new Guid("06fb4eb8-6065-45ca-97a8-6200f9374b89"), 1 },
                    { new Guid("78726d30-eeda-4131-8c53-bbe5e8ca4b34"), 8.9900000000000002, new Guid("f69be7c8-fe15-421b-861f-e5a6d73d79c9"), new Guid("06fb4eb8-6065-45ca-97a8-6200f9374b89"), 1 },
                    { new Guid("f30a0839-d58c-46bc-b84c-75352e51f7ab"), 10.99, new Guid("a01f3df3-00a2-45da-ac51-7686d83a0eba"), new Guid("9958415c-4956-45b1-9427-ca3bbf469225"), 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblOrderItem_MovieId",
                table: "tblOrderItem",
                column: "MovieId");

            migrationBuilder.CreateIndex(
                name: "IX_tblOrderItem_OrderId",
                table: "tblOrderItem",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_tblOrder_CustomerId",
                table: "tblOrder",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblOrder_UserId",
                table: "tblOrder",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblMovieGenre_GenreId",
                table: "tblMovieGenre",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_tblMovieGenre_MovieId",
                table: "tblMovieGenre",
                column: "MovieId");

            migrationBuilder.CreateIndex(
                name: "IX_tblMovie_DirectorId",
                table: "tblMovie",
                column: "DirectorId");

            migrationBuilder.CreateIndex(
                name: "IX_tblMovie_FormatId",
                table: "tblMovie",
                column: "FormatId");

            migrationBuilder.CreateIndex(
                name: "IX_tblMovie_RatingId",
                table: "tblMovie",
                column: "RatingId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCustomer_UserId",
                table: "tblCustomer",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCustomer_UserId",
                table: "tblCustomer",
                column: "UserId",
                principalTable: "tblUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tblMovie_DirectorId",
                table: "tblMovie",
                column: "DirectorId",
                principalTable: "tblDirector",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tblMovie_FormatId",
                table: "tblMovie",
                column: "FormatId",
                principalTable: "tblFormat",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tblMovie_RatingId",
                table: "tblMovie",
                column: "RatingId",
                principalTable: "tblRating",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "tblMovieGenre_GenreId",
                table: "tblMovieGenre",
                column: "GenreId",
                principalTable: "tblGenre",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "tblMovieGenre_MovieId",
                table: "tblMovieGenre",
                column: "MovieId",
                principalTable: "tblMovie",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblOrder_CustomerId",
                table: "tblOrder",
                column: "CustomerId",
                principalTable: "tblCustomer",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tblOrder_tblUser_UserId",
                table: "tblOrder",
                column: "UserId",
                principalTable: "tblUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblOrderItem_OrderId",
                table: "tblOrderItem",
                column: "OrderId",
                principalTable: "tblOrder",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tblOrderItem_tblMovie_MovieId",
                table: "tblOrderItem",
                column: "MovieId",
                principalTable: "tblMovie",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCustomer_UserId",
                table: "tblCustomer");

            migrationBuilder.DropForeignKey(
                name: "FK_tblMovie_DirectorId",
                table: "tblMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_tblMovie_FormatId",
                table: "tblMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_tblMovie_RatingId",
                table: "tblMovie");

            migrationBuilder.DropForeignKey(
                name: "tblMovieGenre_GenreId",
                table: "tblMovieGenre");

            migrationBuilder.DropForeignKey(
                name: "tblMovieGenre_MovieId",
                table: "tblMovieGenre");

            migrationBuilder.DropForeignKey(
                name: "FK_tblOrder_CustomerId",
                table: "tblOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_tblOrder_tblUser_UserId",
                table: "tblOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_tblOrderItem_OrderId",
                table: "tblOrderItem");

            migrationBuilder.DropForeignKey(
                name: "FK_tblOrderItem_tblMovie_MovieId",
                table: "tblOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_tblOrderItem_MovieId",
                table: "tblOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_tblOrderItem_OrderId",
                table: "tblOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_tblOrder_CustomerId",
                table: "tblOrder");

            migrationBuilder.DropIndex(
                name: "IX_tblOrder_UserId",
                table: "tblOrder");

            migrationBuilder.DropIndex(
                name: "IX_tblMovieGenre_GenreId",
                table: "tblMovieGenre");

            migrationBuilder.DropIndex(
                name: "IX_tblMovieGenre_MovieId",
                table: "tblMovieGenre");

            migrationBuilder.DropIndex(
                name: "IX_tblMovie_DirectorId",
                table: "tblMovie");

            migrationBuilder.DropIndex(
                name: "IX_tblMovie_FormatId",
                table: "tblMovie");

            migrationBuilder.DropIndex(
                name: "IX_tblMovie_RatingId",
                table: "tblMovie");

            migrationBuilder.DropIndex(
                name: "IX_tblCustomer_UserId",
                table: "tblCustomer");

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("8ae9e867-598d-4569-b078-8ba125ff2cf6"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("ae2810a0-7631-471f-a524-3cb3d5e9543c"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("3ea47adf-52b7-4f5b-b1de-2ac5b3fe6639"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("f54aea4b-db7b-47aa-90c4-5ff20aa45c2b"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("c3d75c86-a813-47ff-b396-b33ef4b6ca45"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("07c2b706-3582-4977-938d-d1b40bde3c2c"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("c438f7f1-9deb-4f8e-8f12-b2895c81f376"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("e4413bb4-c68a-4c7a-a619-c2ddcaf067a3"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("362948a9-dfdd-4c82-abee-a01f296adc1b"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("03478ee9-6308-418c-b2ee-e836cf9b9a07"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("0c9ca241-0038-4300-b636-2c0096ca49af"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("1ec44f7e-7a06-46f9-bceb-86ee8e004614"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("2140e878-c24f-48ba-8032-15c10fa6f860"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("761da7df-ce03-4993-8197-49fa02feb7ec"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("782605b8-9a18-4a39-b7e7-28a10607fe77"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("78f7e573-3173-4a0c-942f-0f82a521f59d"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("8f154d5d-5063-4559-8499-56718e586eed"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("a2e3c4ed-93fd-4dbf-a0a7-b0c89cafe904"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("a70e6765-1c1c-40a4-a946-9cc378c108c0"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("ab68e1cf-22e7-4cb0-86ef-438d255a7884"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("ba535ac8-d377-4b3b-9054-2362757fc4cf"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("e0f2a7be-9d90-4852-9fde-48c166daf8e7"));

            migrationBuilder.DeleteData(
                table: "tblOrder",
                keyColumn: "Id",
                keyValue: new Guid("1ff59cdd-2c99-46ad-9bd7-677f5c6a8f20"));

            migrationBuilder.DeleteData(
                table: "tblOrderItem",
                keyColumn: "Id",
                keyValue: new Guid("714bcf83-440c-4f4c-a84e-3ee37cc2d943"));

            migrationBuilder.DeleteData(
                table: "tblOrderItem",
                keyColumn: "Id",
                keyValue: new Guid("78726d30-eeda-4131-8c53-bbe5e8ca4b34"));

            migrationBuilder.DeleteData(
                table: "tblOrderItem",
                keyColumn: "Id",
                keyValue: new Guid("f30a0839-d58c-46bc-b84c-75352e51f7ab"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("f801e29b-f7d5-4c3f-b72b-9a36f8314b44"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("888e0a4e-173d-40e1-8302-4d852545f08d"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("9dc6e338-c9c6-413f-9122-1a86c9387ddf"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("097e3a69-393c-4629-8c45-fd8c503d7e4f"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("3d8f10e7-6eb4-4232-83a7-61a77a3eb981"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("52d41497-62c7-4287-a917-4f1767c162aa"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("6c3c130a-bcc6-4e26-a6c3-1a712540fe3a"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("9849a2df-3307-4b2d-9ce0-cdad1f7861f7"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("d5a2018e-f557-4e48-ac15-2ec435b25a4a"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("d792e940-2358-4636-acfd-42ec8ae33f89"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("3ad24231-4a2e-4eb8-8717-9594d14531f9"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("7e34d61c-3871-415d-a161-ab288ab40369"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("9f9e8d14-e354-4f2e-a91e-c222e51f7ff5"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("a01f3df3-00a2-45da-ac51-7686d83a0eba"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("e9d5d145-9a02-428d-ab2d-a7827ce67cd5"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("f69be7c8-fe15-421b-861f-e5a6d73d79c9"));

            migrationBuilder.DeleteData(
                table: "tblOrder",
                keyColumn: "Id",
                keyValue: new Guid("06fb4eb8-6065-45ca-97a8-6200f9374b89"));

            migrationBuilder.DeleteData(
                table: "tblOrder",
                keyColumn: "Id",
                keyValue: new Guid("9958415c-4956-45b1-9427-ca3bbf469225"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("09c17a23-1592-4f1c-a28d-326ae1bbd311"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("0f97514b-8f77-4a9b-9047-9249056d07a0"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("95437f7a-b7f8-4146-b316-2401d820a4b3"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("9ad766ed-efcd-4c78-b268-d6cd91c7ac5e"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("d3b93ff6-0d06-4414-849e-6a2d45bf326c"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("d8f12fd7-b044-4b1e-9652-117741538eab"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("0aa89677-f4a3-4bed-9ab8-089a72a741ae"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("1c473511-750f-41ce-96d6-6c01536d4fbb"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("88f6b2d0-cd8d-4788-9e22-4314565793ac"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("9809f5ca-53c3-478c-af1d-14146a1b65da"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("d9b50d1b-e487-44a1-8112-b12e12533693"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("e8e08ad5-4735-4128-9a79-430d9d6974aa"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("f04b9be5-cb5e-4f76-ac2e-fe53815f6832"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("d1f25f40-b2b9-4951-8e58-739a6cb6f3c4"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("03653ace-7a01-489d-b57b-3a8566687186"));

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
    }
}
