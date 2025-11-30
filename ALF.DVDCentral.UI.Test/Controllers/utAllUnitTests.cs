using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.UI.Controllers;
using ALF.DVDCentral.UI.Test;
using ALF.DVDCentral.UI.ViewModels;
using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.UI.Controllers;
using ALF.DVDCentral.UI.ViewModels;

namespace ALF.DVDCentral.UI.Test
{
    [TestClass]
    public class utAllUnitTests : utBase
    {

        [TestMethod]
        public void IndexTests()
        {
            // This will depends on your specific data in your DefaultData
            IndexTest<MovieController, Movie>(5);
            IndexTest<RatingController, Rating>(5);
            IndexTest<FormatController, Format>(3);
            IndexTest<GenreController, Genre>(5);
            IndexTest<OrderController, Order>(3);

            // This will depends on your specific data in your DefaultData
            string[] searchFields = { "FormatId", "Description" };
            DetailsTest<MovieController, Movie>(searchFields);
            DetailsTest<RatingController, Rating>();
            DetailsTest<FormatController, Format>();
            DetailsTest<GenreController, Genre>();
            searchFields = new string[] { "CustomerId", "OrderDate", "ShipDate" };
            DetailsTest<OrderController, Order>(searchFields);
        }

        /*[TestMethod]
        public void InsertTest()
        {

            //CreateTest<StudentController, StudentVM>(new StudentVM
            //{
            //    Student = new Student
            //    {
            //        FirstName = "Test",
            //        LastName = "Test",
            //        StudentId = "Test"
            //    }
            //});

            CreateTest<DegreeTypeController, DegreeType>(new DegreeType { Description = "Test" });
            CreateTest<ProgramController, ProgramVM>(new ProgramVM
            {
                Program = new Program
                {
                    Description = "Test",
                    DegreeTypeId = 1,
                    ImagePath = "Test"

                }
            });

            //CreateTest<DVDCentralController, DVDCentralVM>(new DVDCentralVM
            //{
            //    DVDCentral = new BL.Models.DVDCentral
            //    {
            //        ChangeDate = DateTime.Now,
            //        StudentId = 2,
            //        ProgramId = 3
            //    }
            //});
        }

        [TestMethod]
        public void EditTest()
        {
            int id = 1;
            //EditTest<StudentController, StudentVM>(id, new StudentVM
            //{
            //    Student = new Student
            //    {
            //        Id = id,
            //        FirstName = "Test",
            //        LastName = "Test",
            //        StudentId = "Test"
            //    }
            //});


            EditTest<DegreeTypeController, DegreeType>(id, new DegreeType { Id = id, Description = "Test" });
            EditTest<ProgramController, ProgramVM>(id, new ProgramVM
            {
                Program = new Program
                {
                    Id = id,
                    Description = "Test",
                    DegreeTypeId = 1,
                    ImagePath = "Test"
                }
            });

            EditTest<DVDCentralController, DVDCentralVM>(id, new DVDCentralVM
            {
                DVDCentral = new BL.Models.DVDCentral
                {
                    Id = id,
                    ChangeDate = DateTime.Now,
                    StudentId = 2,
                    ProgramId = 3
                }
            });

        }

        [TestMethod]
        public void DeleteTest()
        {
            int id = 1;
            DeleteTest<StudentController, Student>(id);
            DeleteTest<DegreeTypeController, DegreeType>(id);
            DeleteTest<ProgramController, Program>(id);
            DeleteTest<DVDCentralController, BL.Models.DVDCentral>(id);
        }*/

    }
}