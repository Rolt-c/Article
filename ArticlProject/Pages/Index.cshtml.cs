using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArticlProject.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IDataHelper<Category> dataHelperForCategory;
        private readonly IDataHelper<AuthorPost> dataHelperForPost;

        public readonly int NoOfItem = 6;

        public IndexModel(IDataHelper<Category> dataHelperForCategory, IDataHelper<AuthorPost> dataHelperForPost)
        {
            this.dataHelperForCategory = dataHelperForCategory;
            this.dataHelperForPost = dataHelperForPost;
        }

        public List<Category> ListOfCategory { get; private set; } = new();
        public List<AuthorPost> ListOfPost { get; private set; } = new();

        // The selected state is kept while paging.
        public string? SelectedCategory { get; private set; }
        public string? SearchText { get; private set; }
        public bool IsSearch { get; private set; }
        public bool HasNext { get; private set; }
        public bool HasPrevious { get; private set; }

        public void OnGet(string? LoadState, string? CategoryName, string? search, int id)
        {
            ListOfCategory = dataHelperForCategory.GetAllData();

            if (LoadState == "Search")
            {
                IsSearch = true;
                SearchText = search;
                ListOfPost = dataHelperForPost.Search(search ?? string.Empty).OrderBy(x => x.Id).ToList();
                return;
            }

            // Every other state works on the posts of the selected category (or all posts).
            IEnumerable<AuthorPost> source = dataHelperForPost.GetAllData();
            var useCategory = !string.IsNullOrWhiteSpace(CategoryName) && LoadState != "All";
            if (useCategory)
            {
                SelectedCategory = CategoryName;
                source = source.Where(x => x.PostCategory == CategoryName);
            }
            var filtered = source.ToList();

            if (LoadState == "Next")
            {
                ListOfPost = filtered.Where(x => x.Id > id).OrderBy(x => x.Id).Take(NoOfItem).ToList();
            }
            else if (LoadState == "Prev")
            {
                // Take the page before the cursor (newest first), then show it in ascending order.
                ListOfPost = filtered.Where(x => x.Id < id).OrderByDescending(x => x.Id).Take(NoOfItem)
                    .OrderBy(x => x.Id).ToList();
            }
            else
            {
                // null, "All" or "ByCategory"
                ListOfPost = filtered.OrderBy(x => x.Id).Take(NoOfItem).ToList();
            }

            if (ListOfPost.Count > 0)
            {
                var first = ListOfPost.First().Id;
                var last = ListOfPost.Last().Id;
                HasPrevious = filtered.Any(x => x.Id < first);
                HasNext = filtered.Any(x => x.Id > last);
            }
        }
    }
}
