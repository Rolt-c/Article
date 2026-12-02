using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArticlProject.Pages
{
    public class ArticleModel : PageModel
    {
        private readonly IDataHelper<AuthorPost> dataHelperForPost;

        public ArticleModel(IDataHelper<AuthorPost> dataHelperForPost)
        {
            this.dataHelperForPost = dataHelperForPost;
        }

        public AuthorPost Post { get; private set; } = new AuthorPost();
        public string ShareUrl { get; private set; } = string.Empty;

        public IActionResult OnGet(int id)
        {
            var post = dataHelperForPost.Find(id);
            if (post == null)
            {
                return NotFound();
            }

            Post = post;
            ShareUrl = $"{Request.Scheme}://{Request.Host}{Request.Path}";
            return Page();
        }
    }
}
