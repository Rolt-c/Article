using ArticlProject.Data.SqlServerEF;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ArticlProject.Tests
{
    [TestClass]
    public class AuthorEntityTests
    {
        private TestDb testDb = null!;
        private AuthorEntity repo = null!;

        [TestInitialize]
        public void Setup()
        {
            testDb = new TestDb();
            repo = new AuthorEntity(testDb.Context);
        }

        [TestCleanup]
        public void Cleanup() => testDb.Dispose();

        [TestMethod]
        public void Add_ReturnsOne_AndSavesRow()
        {
            Assert.AreEqual(1, repo.Add(TestDb.NewAuthor()));
            Assert.AreEqual(1, repo.GetAllData().Count);
        }

        [TestMethod]
        public void Find_ReturnsRow_WhenItExists_AndNullWhenMissing()
        {
            repo.Add(TestDb.NewAuthor("u1", "ليلى"));
            var id = repo.GetAllData()[0].Id;
            Assert.AreEqual("ليلى", repo.Find(id)!.FullName);
            Assert.IsNull(repo.Find(9999));
        }

        [TestMethod]
        public void Edit_ReturnsOne_AndUpdatesProfile()
        {
            repo.Add(TestDb.NewAuthor("u1", "الاسم القديم"));
            var original = repo.GetAllData()[0];
            var updated = TestDb.NewAuthor("u1", "الاسم الجديد");
            updated.Bio = "نبذة عن الكاتب";
            Assert.AreEqual(1, repo.Edit(original.Id, updated));

            var saved = repo.Find(original.Id)!;
            Assert.AreEqual("الاسم الجديد", saved.FullName);
            Assert.AreEqual("نبذة عن الكاتب", saved.Bio);
        }

        [TestMethod]
        public void Edit_ReturnsZero_WhenRowDoesNotExist()
        {
            Assert.AreEqual(0, repo.Edit(9999, TestDb.NewAuthor()));
        }

        [TestMethod]
        public void Delete_ReturnsOne_AndRemovesRow()
        {
            repo.Add(TestDb.NewAuthor());
            Assert.AreEqual(1, repo.Delete(repo.GetAllData()[0].Id));
            Assert.AreEqual(0, repo.GetAllData().Count);
        }

        [TestMethod]
        public void Delete_ReturnsZero_WhenRowDoesNotExist()
        {
            Assert.AreEqual(0, repo.Delete(9999));
        }

        [TestMethod]
        public void Delete_ReturnsZero_WhenAuthorStillHasPosts()
        {
            var categories = new CategoryEntity(testDb.Context);
            var posts = new AuthorPostEntity(testDb.Context);
            repo.Add(TestDb.NewAuthor());
            categories.Add(TestDb.NewCategory());
            var authorId = repo.GetAllData()[0].Id;
            posts.Add(TestDb.NewPost(authorId, categories.GetAllData()[0].Id));

            Assert.AreEqual(0, repo.Delete(authorId));
            Assert.AreEqual(1, repo.GetAllData().Count);
        }

        [TestMethod]
        public void GetDataByUser_ReturnsOnlyThatUsersAuthor()
        {
            repo.Add(TestDb.NewAuthor("u1", "الأول"));
            repo.Add(TestDb.NewAuthor("u2", "الثاني"));
            var mine = repo.GetDataByUser("u2");
            Assert.AreEqual(1, mine.Count);
            Assert.AreEqual("الثاني", mine[0].FullName);
        }

        [TestMethod]
        public void Search_FindsAcrossSeveralColumns()
        {
            var a = TestDb.NewAuthor("u1", "سارة علي");
            a.Bio = "كاتبة في التقنية";
            a.Twitter = "https://twitter.com/sara";
            repo.Add(a);
            repo.Add(TestDb.NewAuthor("u2", "خالد"));

            Assert.AreEqual(1, repo.Search("سارة").Count);       // FullName
            Assert.AreEqual(1, repo.Search("التقنية").Count);    // Bio
            Assert.AreEqual(1, repo.Search("twitter").Count);    // Twitter
            Assert.AreEqual(0, repo.Search("لا شيء").Count);
        }

        [TestMethod]
        public void EveryWriteReturnsZero_WhenDatabaseIsUnreachable()
        {
            using var db = TestDb.CreateUnreachable();
            var broken = new AuthorEntity(db);
            Assert.AreEqual(0, broken.Add(TestDb.NewAuthor()));
            Assert.AreEqual(0, broken.Edit(1, TestDb.NewAuthor()));
            Assert.AreEqual(0, broken.Delete(1));
        }
    }
}
