using ArticlProject.Core;
using Microsoft.EntityFrameworkCore;

namespace ArticlProject.Data.SqlServerEF
{
    public class AuthorPostEntity : IDataHelper<AuthorPost>
    {
        private readonly DBContext db;

        public AuthorPostEntity(DBContext db)
        {
            this.db = db;
        }

        public int Add(AuthorPost table)
        {
            if (!db.Database.CanConnect()) return 0;
            try
            {
                db.AuthorPost.Add(table);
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

        public int Edit(int Id, AuthorPost table)
        {
            if (!db.Database.CanConnect()) return 0;
            try
            {
                table.Id = Id;
                db.AuthorPost.Update(table);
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
            var entity = db.AuthorPost.Find(Id);
            if (entity == null) return 0;
            try
            {
                db.AuthorPost.Remove(entity);
                db.SaveChanges();
                return 1;
            }
            catch (DbUpdateException)
            {
                db.Entry(entity).State = EntityState.Unchanged;
                return 0;
            }
        }

        public AuthorPost? Find(int Id)
        {
            if (!db.Database.CanConnect()) return null;
            return db.AuthorPost.AsNoTracking().FirstOrDefault(x => x.Id == Id);
        }

        public List<AuthorPost> GetAllData()
        {
            if (!db.Database.CanConnect()) return new List<AuthorPost>();
            return db.AuthorPost.AsNoTracking().OrderBy(x => x.Id).ToList();
        }

        public List<AuthorPost> GetDataByUser(string UserId)
        {
            if (!db.Database.CanConnect()) return new List<AuthorPost>();
            return db.AuthorPost.AsNoTracking().Where(x => x.UserId == UserId).OrderBy(x => x.Id).ToList();
        }

        public List<AuthorPost> Search(string SearchItem)
        {
            if (string.IsNullOrWhiteSpace(SearchItem)) return GetAllData();
            if (!db.Database.CanConnect()) return new List<AuthorPost>();
            return db.AuthorPost.AsNoTracking()
                .Where(x => x.FullName.Contains(SearchItem)
                    || x.UserName.Contains(SearchItem)
                    || x.PostCategory.Contains(SearchItem)
                    || x.PostTitle.Contains(SearchItem)
                    || x.PostDescription.Contains(SearchItem))
                .OrderBy(x => x.Id)
                .ToList();
        }
    }
}
