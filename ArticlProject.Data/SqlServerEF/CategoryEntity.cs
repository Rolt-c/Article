using ArticlProject.Core;
using Microsoft.EntityFrameworkCore;

namespace ArticlProject.Data.SqlServerEF
{
    public class CategoryEntity : IDataHelper<Category>
    {
        private readonly DBContext db;

        public CategoryEntity(DBContext db)
        {
            this.db = db;
        }

        public int Add(Category table)
        {
            if (!db.Database.CanConnect()) return 0;
            try
            {
                db.Category.Add(table);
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

        public int Edit(int Id, Category table)
        {
            if (!db.Database.CanConnect()) return 0;
            try
            {
                table.Id = Id;
                db.Category.Update(table);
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
            var entity = db.Category.Find(Id);
            if (entity == null) return 0;
            try
            {
                db.Category.Remove(entity);
                db.SaveChanges();
                return 1;
            }
            catch (DbUpdateException)
            {
                db.Entry(entity).State = EntityState.Unchanged;
                return 0;
            }
        }

        public Category? Find(int Id)
        {
            if (!db.Database.CanConnect()) return null;
            return db.Category.AsNoTracking().FirstOrDefault(x => x.Id == Id);
        }

        public List<Category> GetAllData()
        {
            if (!db.Database.CanConnect()) return new List<Category>();
            return db.Category.AsNoTracking().OrderBy(x => x.Id).ToList();
        }

        // Categories do not belong to a user, so there is nothing to filter by.
        public List<Category> GetDataByUser(string UserId)
        {
            return new List<Category>();
        }

        public List<Category> Search(string SearchItem)
        {
            if (string.IsNullOrWhiteSpace(SearchItem)) return GetAllData();
            if (!db.Database.CanConnect()) return new List<Category>();
            return db.Category.AsNoTracking()
                .Where(x => x.Name.Contains(SearchItem))
                .OrderBy(x => x.Id)
                .ToList();
        }
    }
}
