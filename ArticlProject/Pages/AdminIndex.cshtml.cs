using System.Security.Claims;
using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArticlProject.Pages
{
    [Authorize]
    public class AdminIndexModel : PageModel
    {
        private readonly IDataHelper<AuthorPost> dataHelper;
        private readonly IAuthorizationService authorizationService;

        public AdminIndexModel(IDataHelper<AuthorPost> dataHelper, IAuthorizationService authorizationService)
        {
            this.dataHelper = dataHelper;
            this.authorizationService = authorizationService;
        }

        public bool IsAdmin { get; private set; }
        public int AllPost { get; private set; }
        public int PostLastMonth { get; private set; }
        public int PostThisYear { get; private set; }

        public async Task OnGetAsync()
        {
            IsAdmin = (await authorizationService.AuthorizeAsync(User, "Admin")).Succeeded;

            // Admins see site-wide numbers; normal users see their own.
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var posts = IsAdmin ? dataHelper.GetAllData() : dataHelper.GetDataByUser(userId);

            var lastMonth = DateTime.UtcNow.AddMonths(-1);
            var lastYear = DateTime.UtcNow.AddYears(-1);

            AllPost = posts.Count;
            PostLastMonth = posts.Count(x => x.AddedDate >= lastMonth);
            PostThisYear = posts.Count(x => x.AddedDate >= lastYear);
        }
    }
}
