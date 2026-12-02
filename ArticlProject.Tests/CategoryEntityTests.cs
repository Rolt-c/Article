using ArticlProject.Data.SqlServerEF;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ArticlProject.Tests
{
    [TestClass]
    public class CategoryEntityTests
    {
        private TestDb testDb = null!;
        private CategoryEntity repo = null!;

        [TestInitialize]
        public void Setup()
        {
            testDb = new TestDb();
            repo = new CategoryEntity(testDb.Context);
        }

        [TestCleanup]
        public void Cleanup() => testDb.Dispose();

        [TestMethod]
        public void Add_ReturnsOne_AndSavesRow()
        {
            Assert.AreEqual(1, repo.Add(TestDb.NewCategory("علوم")));
            Assert.AreEqual(1, repo.GetAllData().Count);
        }

        [TestMethod]
        public void Find_ReturnsRow_WhenItExists_AndNullWhenMissing()
        {
            repo.Add(TestDb.NewCategory("علوم"));
            var id = repo.GetAllData()[0].Id;
            Assert.AreEqual("علوم", repo.Find(id)!.Name);
            Assert.IsNull(repo.Find(9999));
        }

        [TestMethod]
        public void Edit_ReturnsOne_AndUpdatesName()
        {
            repo.Add(TestDb.NewCategory("قديم"));
            var id = repo.GetAllData()[0].Id;
            Assert.AreEqual(1, repo.Edit(id, new ArticlProject.Core.Category { Name = "جديد" }));
            Assert.AreEqual("جديد", repo.Find(id)!.Name);
        }

        [TestMethod]
        public void Edit_ReturnsZero_WhenRowDoesNotExist()
        {
            Assert.AreEqual(0, repo.Edit(9999, new ArticlProject.Core.Category { Name = "لا يوجد" }));
        }

        [TestMethod]
        public void Delete_ReturnsOne_AndRemovesRow()
        {
            repo.Add(TestDb.NewCategory());
            var id = repo.GetAllData()[0].Id;
            Assert.AreEqual(1, repo.Delete(id));
            Assert.AreEqual(0, repo.GetAllData().Count);
        }

        [TestMethod]
        public void Delete_ReturnsZero_WhenRowDoesNotExist()
        {
            Assert.AreEqual(0, repo.Delete(9999));
        }

        [TestMethod]
        public void Delete_ReturnsZero_WhenCategoryStillHasPosts()
        {
            var authors = new AuthorEntity(testDb.Context);
            var posts = new AuthorPostEntity(testDb.Context);
            authors.Add(TestDb.NewAuthor());
            repo.Add(TestDb.NewCategory());
            var authorId = authors.GetAllData()[0].Id;
            var categoryId = repo.GetAllData()[0].Id;
            Assert.AreEqual(1, posts.Add(TestDb.NewPost(authorId, categoryId)));

            Assert.AreEqual(0, repo.Delete(categoryId)); // NoAction foreign key protects the data
            Assert.AreEqual(1, repo.GetAllData().Count);
        }

        [TestMethod]
        public void Search_FindsByName_AndEmptyTermReturnsEverything()
        {
            repo.Add(TestDb.NewCategory("برمجة"));
            repo.Add(TestDb.NewCategory("طب"));
            Assert.AreEqual(1, repo.Search("برم").Count);
            Assert.AreEqual(0, repo.Search("غير موجود").Count);
            Assert.AreEqual(2, repo.Search("").Count);
        }

        [TestMethod]
        public void GetDataByUser_ReturnsEmptyList_BecauseCategoriesAreNotUserOwned()
        {
            repo.Add(TestDb.NewCategory());
            Assert.AreEqual(0, repo.GetDataByUser("user-1").Count);
        }

        [TestMethod]
        public void EveryWriteReturnsZero_WhenDatabaseIsUnreachable()
        {
            using var db = TestDb.CreateUnreachable();
            var broken = new CategoryEntity(db);
            Assert.AreEqual(0, broken.Add(TestDb.NewCategory()));
            Assert.AreEqual(0, broken.Edit(1, TestDb.NewCategory()));
            Assert.AreEqual(0, broken.Delete(1));
            Assert.IsNull(broken.Find(1));
        }
    }
}
