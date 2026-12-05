using ArticlProject.Core;
using Microsoft.EntityFrameworkCore;

namespace ArticlProject.Data.SqlServerEF
{
    public class AuthorEntity : IDataHelper<Author>
    {
        private readonly DBContext db;

        public AuthorEntity(DBContext db)
        {
            this.db = db;
        }

        public int Add(Author table)
        {
            if (!db.Database.CanConnect()) return 0;
            try
            {
                db.Author.Add(table);
                db.SaveChanges();
                db.Entry(table).State = EntityState.Detached;
                return 1;
            }
            catch (DbUpdateException)
            {
                db.Entry(table).State = EntityState.Detached;
                return 0;
            }
        }

        public int Edit(int Id, Author table)
        {
            if (!db.Database.CanConnect()) return 0;
            try
            {
                table.Id = Id;
                db.Author.Update(table);
                db.SaveChanges();
                db.Entry(table).State = EntityState.Detached;
                return 1;
            }
            catch (DbUpdateException)
            {
                db.Entry(table).State = EntityState.Detached;
                return 0;
            }
        }

        public int Delete(int Id)
        {
            if (!db.Database.CanConnect()) return 0;
            var entity = db.Author.Find(Id);
            if (entity == null) return 0;
            try
            {
                db.Author.Remove(entity);
                db.SaveChanges();
                return 1;
            }
            catch (DbUpdateException)
            {
                // Usually means the author still owns posts (the foreign key is NoAction).
                db.Entry(entity).State = EntityState.Unchanged;
                return 0;
            }
        }

        public Author? Find(int Id)
        {
            if (!db.Database.CanConnect()) return null;
            return db.Author.AsNoTracking().FirstOrDefault(x => x.Id == Id);
        }

        public List<Author> GetAllData()
        {
            if (!db.Database.CanConnect()) return new List<Author>();
            return db.Author.AsNoTracking().OrderBy(x => x.Id).ToList();
        }

        public List<Author> GetDataByUser(string UserId)
        {
            if (!db.Database.CanConnect()) return new List<Author>();
            return db.Author.AsNoTracking().Where(x => x.UserId == UserId).OrderBy(x => x.Id).ToList();
        }

        public List<Author> Search(string SearchItem)
        {
            if (string.IsNullOrWhiteSpace(SearchItem)) return GetAllData();
            if (!db.Database.CanConnect()) return new List<Author>();
            return db.Author.AsNoTracking()
                .Where(x => x.FullName.Contains(SearchItem)
                    || x.UserName.Contains(SearchItem)
                    || (x.Bio != null && x.Bio.Contains(SearchItem))
                    || (x.FaceBook != null && x.FaceBook.Contains(SearchItem))
                    || (x.Instagram != null && x.Instagram.Contains(SearchItem))
                    || (x.Twitter != null && x.Twitter.Contains(SearchItem)))
                .OrderBy(x => x.Id)
                .ToList();
        }
    }
}
