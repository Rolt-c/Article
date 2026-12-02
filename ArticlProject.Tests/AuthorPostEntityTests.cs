using ArticlProject.Core;
using ArticlProject.Data.SqlServerEF;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ArticlProject.Tests
{
    [TestClass]
    public class AuthorPostEntityTests
    {
        private TestDb testDb = null!;
        private AuthorPostEntity repo = null!;
        private int authorId;
        private int categoryId;

        [TestInitialize]
        public void Setup()
        {
            testDb = new TestDb();
            repo = new AuthorPostEntity(testDb.Context);

            var authors = new AuthorEntity(testDb.Context);
            var categories = new CategoryEntity(testDb.Context);
            authors.Add(TestDb.NewAuthor("user-1"));
            categories.Add(TestDb.NewCategory());
            authorId = authors.GetAllData()[0].Id;
            categoryId = categories.GetAllData()[0].Id;
        }

        [TestCleanup]
        public void Cleanup() => testDb.Dispose();

        [TestMethod]
        public void Add_ReturnsOne_AndSavesRow()
        {
            Assert.AreEqual(1, repo.Add(TestDb.NewPost(authorId, categoryId)));
            Assert.AreEqual(1, repo.GetAllData().Count);
        }

        [TestMethod]
        public void Add_ReturnsZero_WhenAuthorOrCategoryDoesNotExist()
        {
            Assert.AreEqual(0, repo.Add(TestDb.NewPost(9999, categoryId)));
            Assert.AreEqual(0, repo.Add(TestDb.NewPost(authorId, 9999)));
            Assert.AreEqual(0, repo.GetAllData().Count);
        }

        [TestMethod]
        public void Find_ReturnsRow_WhenItExists_AndNullWhenMissing()
        {
            repo.Add(TestDb.NewPost(authorId, categoryId, title: "مقالة للبحث"));
            var id = repo.GetAllData()[0].Id;
            Assert.AreEqual("مقالة للبحث", repo.Find(id)!.PostTitle);
            Assert.IsNull(repo.Find(9999));
        }

        [TestMethod]
        public void Edit_ReturnsOne_AndUpdatesTitle()
        {
            repo.Add(TestDb.NewPost(authorId, categoryId, title: "قبل"));
            var original = repo.GetAllData()[0];
            var changed = TestDb.NewPost(authorId, categoryId, title: "بعد");
            Assert.AreEqual(1, repo.Edit(original.Id, changed));
            Assert.AreEqual("بعد", repo.Find(original.Id)!.PostTitle);
        }

        [TestMethod]
        public void Edit_ReturnsZero_WhenRowDoesNotExist()
        {
            Assert.AreEqual(0, repo.Edit(9999, TestDb.NewPost(authorId, categoryId)));
        }

        [TestMethod]
        public void Delete_ReturnsOne_AndRemovesRow()
        {
            repo.Add(TestDb.NewPost(authorId, categoryId));
            Assert.AreEqual(1, repo.Delete(repo.GetAllData()[0].Id));
            Assert.AreEqual(0, repo.GetAllData().Count);
        }

        [TestMethod]
        public void Delete_ReturnsZero_WhenRowDoesNotExist()
        {
            Assert.AreEqual(0, repo.Delete(9999));
        }

        [TestMethod]
        public void GetDataByUser_ReturnsOnlyThatUsersPosts()
        {
            var authors = new AuthorEntity(testDb.Context);
            authors.Add(TestDb.NewAuthor("user-2", "كاتب آخر"));
            var secondAuthorId = authors.GetDataByUser("user-2")[0].Id;

            repo.Add(TestDb.NewPost(authorId, categoryId, "user-1", "مقالة الأول"));
            repo.Add(TestDb.NewPost(secondAuthorId, categoryId, "user-2", "مقالة الثاني"));

            var mine = repo.GetDataByUser("user-2");
            Assert.AreEqual(1, mine.Count);
            Assert.AreEqual("مقالة الثاني", mine[0].PostTitle);
            Assert.AreEqual(0, repo.GetDataByUser("nobody").Count);
        }

        [TestMethod]
        public void Search_FindsByTitleDescriptionAndCategory()
        {
            var p = TestDb.NewPost(authorId, categoryId, title: "تعلم البرمجة");
            p.PostDescription = "شرح مفصل عن لغة سي شارب";
            repo.Add(p);
            repo.Add(TestDb.NewPost(authorId, categoryId, title: "مقالة أخرى"));

            Assert.AreEqual(1, repo.Search("البرمجة").Count);   // title
            Assert.AreEqual(1, repo.Search("سي شارب").Count);   // description
            Assert.AreEqual(2, repo.Search("برمجة").Count);     // PostCategory on both rows
            Assert.AreEqual(0, repo.Search("لا شيء").Count);
        }

        [TestMethod]
        public void GetAllData_IsOrderedById()
        {
            repo.Add(TestDb.NewPost(authorId, categoryId, title: "أ"));
            repo.Add(TestDb.NewPost(authorId, categoryId, title: "ب"));
            repo.Add(TestDb.NewPost(authorId, categoryId, title: "ج"));
            var ids = repo.GetAllData().Select(x => x.Id).ToList();
            CollectionAssert.AreEqual(ids.OrderBy(x => x).ToList(), ids);
        }

        [TestMethod]
        public void EveryWriteReturnsZero_WhenDatabaseIsUnreachable()
        {
            using var db = TestDb.CreateUnreachable();
            var broken = new AuthorPostEntity(db);
            Assert.AreEqual(0, broken.Add(TestDb.NewPost(1, 1)));
            Assert.AreEqual(0, broken.Edit(1, TestDb.NewPost(1, 1)));
            Assert.AreEqual(0, broken.Delete(1));
            Assert.AreEqual(0, broken.GetDataByUser("user-1").Count);
        }
    }
}
