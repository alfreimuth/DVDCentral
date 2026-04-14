using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ALF.DVDCentral.PL.Migrations
{
    /// <inheritdoc />
    public partial class AddStoredProc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateTable(
                name: "spGetMoviesResult",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FormatId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DirectorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RatingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Cost = table.Column<double>(type: "float", nullable: false),
                    InStkQty = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.InsertData(
                table: "tblDirector",
                columns: new[] { "Id", "FirstName", "LastName" },
                values: new object[,]
                {
                    { new Guid("0c30bb73-5fd5-4e68-9667-2cae8696b25a"), "Steven", "Spielberg" },
                    { new Guid("63b4f1bb-aa18-4766-9a01-d8f2ed0143bb"), "George", "Lucas" },
                    { new Guid("789c94cd-9f25-465c-b311-eb553e919501"), "Clint", "Eastwood" },
                    { new Guid("8ef61ccc-e559-4a48-a580-2cfbc7a19fc8"), "John", "Avildsen" },
                    { new Guid("a90be77c-7353-46df-bfc3-fff8c74da8aa"), "Rob", "Reiner" },
                    { new Guid("db97332b-59cb-4e8d-9ae9-5d0a0911cb39"), "Other", "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblFormat",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("2f473595-2290-4c2a-9c05-ed477cdf36d4"), "Blu-Ray" },
                    { new Guid("94f7cbdd-9003-493a-a470-e0026d840808"), "VHS" },
                    { new Guid("b954300c-5291-420b-8032-c740e565e52f"), "Other" },
                    { new Guid("f1d53085-08a1-49f4-8b75-85023c79b99c"), "DVD" }
                });

            migrationBuilder.InsertData(
                table: "tblGenre",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("415cb8e7-af02-45e5-9f20-90dfb20ba6a7"), "Horror" },
                    { new Guid("48e8bae9-5a3a-4909-bb21-5572734b4cb9"), "Western" },
                    { new Guid("4e67da45-420a-4c3c-9037-50b824da727d"), "Documentary" },
                    { new Guid("67db6f8e-2fa2-4405-b2ca-dc4b056a6fdf"), "Action" },
                    { new Guid("7022389e-f846-4edb-b163-51c0894b7f64"), "Romance" },
                    { new Guid("74592c74-da7d-4abb-8d02-2b9e88b29752"), "Mystery" },
                    { new Guid("98d3159f-15a2-4652-ad46-7c288e0ea4ab"), "Other" },
                    { new Guid("a5aa4e17-40fd-4833-abc3-60b0631f85c2"), "Sci-Fi" },
                    { new Guid("b41a332a-7628-4879-9d41-6df373cce2e7"), "Musical" },
                    { new Guid("f221179e-3463-48ce-8fab-facfbe0d6fe9"), "Comedy" }
                });

            migrationBuilder.InsertData(
                table: "tblRating",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("30f6a5b1-8446-45d2-aab5-376a7163c4e0"), "Other" },
                    { new Guid("5b4fe9cb-f000-459f-a5f9-df8576ae6d0d"), "R" },
                    { new Guid("8cfe8d20-ea88-49e6-a0ca-e341efcfe22c"), "PG" },
                    { new Guid("afba8614-017e-492a-9580-13549365f5ff"), "G" },
                    { new Guid("ca6d0479-79d2-428f-8957-51dbd91099a2"), "PG-13" }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "FirstName", "LastName", "Password", "UserId" },
                values: new object[,]
                {
                    { new Guid("27f07902-fa7b-4903-a162-bbac3bad0049"), "John", "Doro", "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "jdoro" },
                    { new Guid("3dbc6444-f690-49be-b7d8-d56d7fc0b7a0"), "Brian", "Foote", "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "bfoote" },
                    { new Guid("78f01929-8d02-4cae-9c6d-13b58427c79b"), "Steve", "Marin", "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "smarin" },
                    { new Guid("e1c87777-f15c-4783-adc9-58a5178f42ed"), "Other", "Other", "X1BEO/529yeajg8vCpiXXNv/OOk=", "sophie" }
                });

            migrationBuilder.InsertData(
                table: "tblCustomer",
                columns: new[] { "Id", "Address", "City", "FirstName", "LastName", "Phone", "State", "UserId", "Zip" },
                values: new object[,]
                {
                    { new Guid("1971c07a-d4c7-45ba-8244-775c83d2e2bc"), "453 Oak Street", "Fond du Lac", "Steve", "Marin", "9205879797", "WI", new Guid("78f01929-8d02-4cae-9c6d-13b58427c79b"), "54935" },
                    { new Guid("5abf0014-289a-43bf-abc5-850b2886ffe8"), "987 Willow Road", "Slinger", "John", "Doro", "9202623345", "WI", new Guid("27f07902-fa7b-4903-a162-bbac3bad0049"), "56495" },
                    { new Guid("7eef012d-e148-4d85-aff4-122a1413671a"), "159 Johnson Avenue", "Allenton", "Other", "Other", "9202623415", "WI", new Guid("3dbc6444-f690-49be-b7d8-d56d7fc0b7a0"), "53142" },
                    { new Guid("a15c7da7-c7ea-492a-9d11-04d4567c894f"), "159 Johnson Avenue", "Allenton", "Brian", "Foote", "9202623415", "WI", new Guid("3dbc6444-f690-49be-b7d8-d56d7fc0b7a0"), "53142" }
                });

            migrationBuilder.InsertData(
                table: "tblMovie",
                columns: new[] { "Id", "Cost", "Description", "DirectorId", "FormatId", "ImagePath", "InStkQty", "RatingId", "Title" },
                values: new object[,]
                {
                    { new Guid("03142fe2-615a-4bed-91b5-23312bf95860"), 10.5, "Indiana Jones and the Last Crusade is a 1989 American action-adventure film directed by Steven Spielberg, from a story co-written by executive producer George Lucas.", new Guid("63b4f1bb-aa18-4766-9a01-d8f2ed0143bb"), new Guid("2f473595-2290-4c2a-9c05-ed477cdf36d4"), "IndianaJonesLastCrusade.jpg", 2, new Guid("5b4fe9cb-f000-459f-a5f9-df8576ae6d0d"), "Indiana Jones and the Last Crusade" },
                    { new Guid("393acf4b-300b-4c5b-8df2-57fed45168a5"), 12.5, "The Princess Bride is a 1987 American fantasy adventure comedy film directed and co-produced by Rob Reiner, starring Cary Elwes, Robin Wright, Mandy Patinkin, Chris Sarandon, Wallace Shawn, André the Giant, and Christopher Guest.", new Guid("a90be77c-7353-46df-bfc3-fff8c74da8aa"), new Guid("2f473595-2290-4c2a-9c05-ed477cdf36d4"), "PrincessBride.jpg", 4, new Guid("8cfe8d20-ea88-49e6-a0ca-e341efcfe22c"), "The Princess Bride" },
                    { new Guid("5de2b290-5b38-45c2-bbd7-6126f7ad58bc"), 6.9900000000000002, "Rocky is a 1976 American sports drama film directed by John G. Avildsen, written by and starring Sylvester Stallone.", new Guid("8ef61ccc-e559-4a48-a580-2cfbc7a19fc8"), new Guid("94f7cbdd-9003-493a-a470-e0026d840808"), "Rocky.jpg", 2, new Guid("afba8614-017e-492a-9580-13549365f5ff"), "Rocky" },
                    { new Guid("78511c61-fde9-43e5-890a-9a3e9fb3fef3"), 9.9900000000000002, "Pale Rider is a 1985 American Western film produced and directed by Clint Eastwood, who also stars in the lead role.", new Guid("0c30bb73-5fd5-4e68-9667-2cae8696b25a"), new Guid("f1d53085-08a1-49f4-8b75-85023c79b99c"), "PaleRider.jpg", 1, new Guid("ca6d0479-79d2-428f-8957-51dbd91099a2"), "Pale Rider" },
                    { new Guid("7db6bf96-cc58-4718-84cf-aff51e2facc9"), 7.5, "Star Wars: Episode IV – A New Hope is a 1977 American epic space-opera film written and directed by George Lucas, produced by Lucasfilm and distributed by 20th Century Fox.", new Guid("0c30bb73-5fd5-4e68-9667-2cae8696b25a"), new Guid("f1d53085-08a1-49f4-8b75-85023c79b99c"), "StarWarsNewHope.jpg", 1, new Guid("ca6d0479-79d2-428f-8957-51dbd91099a2"), "Star Wars: Episode IV – A New Hope" },
                    { new Guid("a4cae4b0-4189-4e15-ba36-7d9a7512a74d"), 8.9900000000000002, "Jaws is a 1975 American thriller film directed by Steven Spielberg and based on the Peter Benchley 1974 novel of the same name.", new Guid("0c30bb73-5fd5-4e68-9667-2cae8696b25a"), new Guid("f1d53085-08a1-49f4-8b75-85023c79b99c"), "Jaws1.jpg", 1, new Guid("ca6d0479-79d2-428f-8957-51dbd91099a2"), "Jaws" },
                    { new Guid("d018632e-1971-407b-b9a3-4d3745bbbcb7"), 6.9900000000000002, "Other", new Guid("8ef61ccc-e559-4a48-a580-2cfbc7a19fc8"), new Guid("94f7cbdd-9003-493a-a470-e0026d840808"), "Rocky.jpg", 2, new Guid("afba8614-017e-492a-9580-13549365f5ff"), "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblMovieGenre",
                columns: new[] { "Id", "GenreId", "MovieId" },
                values: new object[,]
                {
                    { new Guid("047151c4-2a7f-4f00-961a-bdc23e8ef078"), new Guid("4e67da45-420a-4c3c-9037-50b824da727d"), new Guid("03142fe2-615a-4bed-91b5-23312bf95860") },
                    { new Guid("05d3cf20-f70a-4b43-a2f7-b92a77101029"), new Guid("a5aa4e17-40fd-4833-abc3-60b0631f85c2"), new Guid("a4cae4b0-4189-4e15-ba36-7d9a7512a74d") },
                    { new Guid("0b0ff2d9-945e-4f22-a31e-06555eac7fe2"), new Guid("a5aa4e17-40fd-4833-abc3-60b0631f85c2"), new Guid("5de2b290-5b38-45c2-bbd7-6126f7ad58bc") },
                    { new Guid("1e5039b6-2123-4677-8528-2fb760bca79c"), new Guid("4e67da45-420a-4c3c-9037-50b824da727d"), new Guid("5de2b290-5b38-45c2-bbd7-6126f7ad58bc") },
                    { new Guid("5ad16c00-4d14-40e4-9494-09922146cc46"), new Guid("74592c74-da7d-4abb-8d02-2b9e88b29752"), new Guid("78511c61-fde9-43e5-890a-9a3e9fb3fef3") },
                    { new Guid("6ce7c5d6-cfd6-460c-9094-4df8637773c2"), new Guid("4e67da45-420a-4c3c-9037-50b824da727d"), new Guid("393acf4b-300b-4c5b-8df2-57fed45168a5") },
                    { new Guid("777c8810-2a17-45b8-bcfb-55f80fd1e6e4"), new Guid("67db6f8e-2fa2-4405-b2ca-dc4b056a6fdf"), new Guid("393acf4b-300b-4c5b-8df2-57fed45168a5") },
                    { new Guid("81f62ffe-4cb8-4a1e-8e24-37f48ddb7afb"), new Guid("415cb8e7-af02-45e5-9f20-90dfb20ba6a7"), new Guid("a4cae4b0-4189-4e15-ba36-7d9a7512a74d") },
                    { new Guid("85791a35-bdb4-4aca-8c53-6a8afcafa55a"), new Guid("f221179e-3463-48ce-8fab-facfbe0d6fe9"), new Guid("393acf4b-300b-4c5b-8df2-57fed45168a5") },
                    { new Guid("9b3b87ff-9c09-49f0-b5f0-24202dab5581"), new Guid("415cb8e7-af02-45e5-9f20-90dfb20ba6a7"), new Guid("7db6bf96-cc58-4718-84cf-aff51e2facc9") },
                    { new Guid("ae404d2c-20b0-45be-b6a3-3c00c07de50d"), new Guid("415cb8e7-af02-45e5-9f20-90dfb20ba6a7"), new Guid("5de2b290-5b38-45c2-bbd7-6126f7ad58bc") },
                    { new Guid("c26ed960-7abb-4c92-ada5-fc03104c4122"), new Guid("b41a332a-7628-4879-9d41-6df373cce2e7"), new Guid("7db6bf96-cc58-4718-84cf-aff51e2facc9") },
                    { new Guid("c5a9ac9e-aa8d-4c38-a8af-7e540674f7fc"), new Guid("415cb8e7-af02-45e5-9f20-90dfb20ba6a7"), new Guid("03142fe2-615a-4bed-91b5-23312bf95860") }
                });

            migrationBuilder.InsertData(
                table: "tblOrder",
                columns: new[] { "Id", "CustomerId", "OrderDate", "ShipDate", "UserId" },
                values: new object[,]
                {
                    { new Guid("15db2c29-55b9-4923-9549-dfd6adbeced9"), new Guid("5abf0014-289a-43bf-abc5-850b2886ffe8"), new DateTime(2017, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("27f07902-fa7b-4903-a162-bbac3bad0049") },
                    { new Guid("3eddc6dd-d166-455c-8c50-3154b2e0cb19"), new Guid("a15c7da7-c7ea-492a-9d11-04d4567c894f"), new DateTime(2022, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("3dbc6444-f690-49be-b7d8-d56d7fc0b7a0") },
                    { new Guid("705ed802-1e5b-4d3d-a1e0-dda04648b9dc"), new Guid("a15c7da7-c7ea-492a-9d11-04d4567c894f"), new DateTime(2021, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("27f07902-fa7b-4903-a162-bbac3bad0049") }
                });

            migrationBuilder.InsertData(
                table: "tblOrderItem",
                columns: new[] { "Id", "Cost", "MovieId", "OrderId", "Quantity" },
                values: new object[,]
                {
                    { new Guid("0ac2f627-0a5c-4c85-8903-29825f0f600b"), 8.9900000000000002, new Guid("5de2b290-5b38-45c2-bbd7-6126f7ad58bc"), new Guid("705ed802-1e5b-4d3d-a1e0-dda04648b9dc"), 1 },
                    { new Guid("624aeb23-ae93-4029-bba7-2bbc29c63c4d"), 9.9900000000000002, new Guid("a4cae4b0-4189-4e15-ba36-7d9a7512a74d"), new Guid("705ed802-1e5b-4d3d-a1e0-dda04648b9dc"), 1 },
                    { new Guid("8611f58a-f0e6-4baf-8103-ec44c64fdc73"), 10.99, new Guid("a4cae4b0-4189-4e15-ba36-7d9a7512a74d"), new Guid("3eddc6dd-d166-455c-8c50-3154b2e0cb19"), 1 }
                });

            migrationBuilder.Sql(@"CREATE PROCEDURE [dbo].[spGetMovies]
                AS
                SELECT m.Id, m.RatingId, 
                m.DirectorId, m.FormatId, m.Cost, m.Title, m.InStkQty,
                r.Description RatingDescription,
                f.Description FormatDescription,
                d.FirstName, d.LastName
                FROM tblMovie m
                INNER JOIN tblRating r on m.RatingId = r.Id
                INNER JOIN tblFormat f on m.FormatId = f.Id
                INNER JOIN tblDirector d on m.DirectorId = d.Id

                return 0
                ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[spGetMovies]");

            migrationBuilder.DropTable(
                name: "spGetMoviesResult");

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("1971c07a-d4c7-45ba-8244-775c83d2e2bc"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("7eef012d-e148-4d85-aff4-122a1413671a"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("789c94cd-9f25-465c-b311-eb553e919501"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("db97332b-59cb-4e8d-9ae9-5d0a0911cb39"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("b954300c-5291-420b-8032-c740e565e52f"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("48e8bae9-5a3a-4909-bb21-5572734b4cb9"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("7022389e-f846-4edb-b163-51c0894b7f64"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("98d3159f-15a2-4652-ad46-7c288e0ea4ab"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("d018632e-1971-407b-b9a3-4d3745bbbcb7"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("047151c4-2a7f-4f00-961a-bdc23e8ef078"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("05d3cf20-f70a-4b43-a2f7-b92a77101029"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("0b0ff2d9-945e-4f22-a31e-06555eac7fe2"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("1e5039b6-2123-4677-8528-2fb760bca79c"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("5ad16c00-4d14-40e4-9494-09922146cc46"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("6ce7c5d6-cfd6-460c-9094-4df8637773c2"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("777c8810-2a17-45b8-bcfb-55f80fd1e6e4"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("81f62ffe-4cb8-4a1e-8e24-37f48ddb7afb"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("85791a35-bdb4-4aca-8c53-6a8afcafa55a"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("9b3b87ff-9c09-49f0-b5f0-24202dab5581"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("ae404d2c-20b0-45be-b6a3-3c00c07de50d"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("c26ed960-7abb-4c92-ada5-fc03104c4122"));

            migrationBuilder.DeleteData(
                table: "tblMovieGenre",
                keyColumn: "Id",
                keyValue: new Guid("c5a9ac9e-aa8d-4c38-a8af-7e540674f7fc"));

            migrationBuilder.DeleteData(
                table: "tblOrder",
                keyColumn: "Id",
                keyValue: new Guid("15db2c29-55b9-4923-9549-dfd6adbeced9"));

            migrationBuilder.DeleteData(
                table: "tblOrderItem",
                keyColumn: "Id",
                keyValue: new Guid("0ac2f627-0a5c-4c85-8903-29825f0f600b"));

            migrationBuilder.DeleteData(
                table: "tblOrderItem",
                keyColumn: "Id",
                keyValue: new Guid("624aeb23-ae93-4029-bba7-2bbc29c63c4d"));

            migrationBuilder.DeleteData(
                table: "tblOrderItem",
                keyColumn: "Id",
                keyValue: new Guid("8611f58a-f0e6-4baf-8103-ec44c64fdc73"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("30f6a5b1-8446-45d2-aab5-376a7163c4e0"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("e1c87777-f15c-4783-adc9-58a5178f42ed"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("5abf0014-289a-43bf-abc5-850b2886ffe8"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("415cb8e7-af02-45e5-9f20-90dfb20ba6a7"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("4e67da45-420a-4c3c-9037-50b824da727d"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("67db6f8e-2fa2-4405-b2ca-dc4b056a6fdf"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("74592c74-da7d-4abb-8d02-2b9e88b29752"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("a5aa4e17-40fd-4833-abc3-60b0631f85c2"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("b41a332a-7628-4879-9d41-6df373cce2e7"));

            migrationBuilder.DeleteData(
                table: "tblGenre",
                keyColumn: "Id",
                keyValue: new Guid("f221179e-3463-48ce-8fab-facfbe0d6fe9"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("03142fe2-615a-4bed-91b5-23312bf95860"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("393acf4b-300b-4c5b-8df2-57fed45168a5"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("5de2b290-5b38-45c2-bbd7-6126f7ad58bc"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("78511c61-fde9-43e5-890a-9a3e9fb3fef3"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("7db6bf96-cc58-4718-84cf-aff51e2facc9"));

            migrationBuilder.DeleteData(
                table: "tblMovie",
                keyColumn: "Id",
                keyValue: new Guid("a4cae4b0-4189-4e15-ba36-7d9a7512a74d"));

            migrationBuilder.DeleteData(
                table: "tblOrder",
                keyColumn: "Id",
                keyValue: new Guid("3eddc6dd-d166-455c-8c50-3154b2e0cb19"));

            migrationBuilder.DeleteData(
                table: "tblOrder",
                keyColumn: "Id",
                keyValue: new Guid("705ed802-1e5b-4d3d-a1e0-dda04648b9dc"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("78f01929-8d02-4cae-9c6d-13b58427c79b"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("a15c7da7-c7ea-492a-9d11-04d4567c894f"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("0c30bb73-5fd5-4e68-9667-2cae8696b25a"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("63b4f1bb-aa18-4766-9a01-d8f2ed0143bb"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("8ef61ccc-e559-4a48-a580-2cfbc7a19fc8"));

            migrationBuilder.DeleteData(
                table: "tblDirector",
                keyColumn: "Id",
                keyValue: new Guid("a90be77c-7353-46df-bfc3-fff8c74da8aa"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("2f473595-2290-4c2a-9c05-ed477cdf36d4"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("94f7cbdd-9003-493a-a470-e0026d840808"));

            migrationBuilder.DeleteData(
                table: "tblFormat",
                keyColumn: "Id",
                keyValue: new Guid("f1d53085-08a1-49f4-8b75-85023c79b99c"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("5b4fe9cb-f000-459f-a5f9-df8576ae6d0d"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("8cfe8d20-ea88-49e6-a0ca-e341efcfe22c"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("afba8614-017e-492a-9580-13549365f5ff"));

            migrationBuilder.DeleteData(
                table: "tblRating",
                keyColumn: "Id",
                keyValue: new Guid("ca6d0479-79d2-428f-8957-51dbd91099a2"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("27f07902-fa7b-4903-a162-bbac3bad0049"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("3dbc6444-f690-49be-b7d8-d56d7fc0b7a0"));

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
        }
    }
}
