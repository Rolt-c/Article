using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArticlProject.Pages
{
    public class AllUsersModel : PageModel
    {
        private readonly IDataHelper<Author> dataHelper;

        public readonly int NoOfItem = 6;

        public AllUsersModel(IDataHelper<Author> dataHelper)
        {
            this.dataHelper = dataHelper;
        }

        public List<Author> ListOfAuthor { get; private set; } = new();
        public string? SearchText { get; private set; }
        public bool IsSearch { get; private set; }
        public bool HasNext { get; private set; }
        public bool HasPrevious { get; private set; }

        public void OnGet(string? LoadState, string? search, int id)
        {
            if (LoadState == "Search")
            {
                IsSearch = true;
                SearchText = search;
                ListOfAuthor = dataHelper.Search(search ?? string.Empty).OrderBy(x => x.Id).ToList();
                return;
            }

            var all = dataHelper.GetAllData();

            if (LoadState == "Next")
            {
                ListOfAuthor = all.Where(x => x.Id > id).OrderBy(x => x.Id).Take(NoOfItem).ToList();
            }
            else if (LoadState == "Prev")
            {
                ListOfAuthor = all.Where(x => x.Id < id).OrderByDescending(x => x.Id).Take(NoOfItem)
                    .OrderBy(x => x.Id).ToList();
            }
            else
            {
                ListOfAuthor = all.OrderBy(x => x.Id).Take(NoOfItem).ToList();
            }

            if (ListOfAuthor.Count > 0)
            {
                var first = ListOfAuthor.First().Id;
                var last = ListOfAuthor.Last().Id;
                HasPrevious = all.Any(x => x.Id < first);
                HasNext = all.Any(x => x.Id > last);
            }
        }
    }
}
