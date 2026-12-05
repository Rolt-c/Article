using System.Security.Claims;
using ArticlProject.Code;
using ArticlProject.Core;
using ArticlProject.CoreView;
using ArticlProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArticlProject.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private const int pageItem = 10;

        private readonly IDataHelper<AuthorPost> dataHelper;
        private readonly IDataHelper<Author> dataHelperForAuthor;
        private readonly IDataHelper<Category> dataHelperForCategory;
        private readonly IAuthorizationService authorizationService;
        private readonly FilesHelper filesHelper;

        public PostController(
            IDataHelper<AuthorPost> dataHelper,
            IDataHelper<Author> dataHelperForAuthor,
            IDataHelper<Category> dataHelperForCategory,
            IAuthorizationService authorizationService,
            FilesHelper filesHelper)
        {
            this.dataHelper = dataHelper;
            this.dataHelperForAuthor = dataHelperForAuthor;
            this.dataHelperForCategory = dataHelperForCategory;
            this.authorizationService = authorizationService;
            this.filesHelper = filesHelper;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        private async Task<bool> IsAdminAsync() =>
            (await authorizationService.AuthorizeAsync(User, "Admin")).Succeeded;

        // Ownership rule: only the owner of a post, or an Admin, may see/change it.
        private async Task<bool> CanManageAsync(AuthorPost post) =>
            post.UserId == CurrentUserId || await IsAdminAsync();

        private void LoadCategories(string? selected = null)
        {
            ViewBag.Categories = new SelectList(dataHelperForCategory.GetAllData().Select(x => x.Name), selected);
        }

        // GET: Post  (cursor-style pagination: pass the last Id of the page to "التالي")
        public async Task<IActionResult> Index(int? id)
        {
            var source = await IsAdminAsync() ? dataHelper.GetAllData() : dataHelper.GetDataByUser(CurrentUserId);

            IEnumerable<AuthorPost> query = source;
            var hasCursor = id.HasValue && id.Value > 0;
            if (hasCursor)
            {
                query = query.Where(x => x.Id > id!.Value);
            }

            // An explicit OrderBy before Take: cursor paging is wrong without it.
            var page = query.OrderBy(x => x.Id).Take(pageItem).ToList();

            ViewData["IsFirstPage"] = !hasCursor;
            ViewData["NextId"] = page.Count == pageItem ? page.Last().Id : (int?)null;
            return View(page);
        }

        // GET: Post/Search
        public async Task<IActionResult> Search(string? SearchItem)
        {
            var admin = await IsAdminAsync();
            IEnumerable<AuthorPost> result = string.IsNullOrWhiteSpace(SearchItem)
                ? (admin ? dataHelper.GetAllData() : dataHelper.GetDataByUser(CurrentUserId))
                : dataHelper.Search(SearchItem);

            if (!admin)
            {
                result = result.Where(x => x.UserId == CurrentUserId);
            }

            ViewData["IsSearch"] = true;
            return View("Index", result.OrderBy(x => x.Id).ToList());
        }

        // GET: Post/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var post = dataHelper.Find(id);
            if (post == null) return NotFound();
            if (!await CanManageAsync(post)) return Forbid();
            return View(post);
        }

        // GET: Post/Create
        public IActionResult Create()
        {
            LoadCategories();
            return View(new AuthorPostView());
        }

        // POST: Post/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AuthorPostView collection)
        {
            var imageError = filesHelper.Validate(collection.PostImageUrl, required: true);
            if (imageError != null)
            {
                ModelState.AddModelError(nameof(collection.PostImageUrl), imageError);
            }

            // Author and category are resolved on the server, never taken from the form.
            var author = dataHelperForAuthor.GetDataByUser(CurrentUserId).FirstOrDefault();
            if (author == null)
            {
                ModelState.AddModelError(string.Empty, "لم يتم العثور على ملف الناشر الخاص بك.");
            }

            var category = dataHelperForCategory.GetAllData().FirstOrDefault(x => x.Name == collection.PostCategory);
            if (category == null)
            {
                ModelState.AddModelError(nameof(collection.PostCategory), "الصنف المحدد غير موجود.");
            }

            if (!ModelState.IsValid || author == null || category == null)
            {
                LoadCategories(collection.PostCategory);
                return View(collection);
            }

            var fileName = filesHelper.UploadFile(collection.PostImageUrl);
            var post = new AuthorPost
            {
                AddedDate = DateTime.UtcNow,
                UserId = CurrentUserId,
                UserName = author.UserName,
                FullName = author.FullName,
                AuthorId = author.Id,
                CategoryId = category.Id,
                PostCategory = category.Name,
                PostTitle = collection.PostTitle,
                PostDescription = collection.PostDescription,
                PostImageUrl = fileName
            };

            if (dataHelper.Add(post) == 1)
            {
                return RedirectToAction(nameof(Index));
            }

            filesHelper.DeleteFile(fileName);
            ModelState.AddModelError(string.Empty, "تعذر حفظ المقالة. الرجاء المحاولة مرة أخرى.");
            LoadCategories(collection.PostCategory);
            return View(collection);
        }

        // GET: Post/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var post = dataHelper.Find(id);
            if (post == null) return NotFound();
            if (!await CanManageAsync(post)) return Forbid();

            LoadCategories(post.PostCategory);
            ViewData["CurrentImage"] = post.PostImageUrl;
            return View(new AuthorPostView
            {
                Id = post.Id,
                UserId = post.UserId,
                UserName = post.UserName,
                FullName = post.FullName,
                PostCategory = post.PostCategory,
                PostTitle = post.PostTitle,
                PostDescription = post.PostDescription,
                AddedDate = post.AddedDate,
                AuthorId = post.AuthorId,
                CategoryId = post.CategoryId
            });
        }

        // POST: Post/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AuthorPostView collection)
        {
            if (id != collection.Id) return BadRequest();

            // Authorization is decided from the database row, never from hidden fields.
            var existing = dataHelper.Find(id);
            if (existing == null) return NotFound();
            if (!await CanManageAsync(existing)) return Forbid();

            var hasNewImage = collection.PostImageUrl != null && collection.PostImageUrl.Length > 0;
            if (hasNewImage)
            {
                var imageError = filesHelper.Validate(collection.PostImageUrl, required: false);
                if (imageError != null)
                {
                    ModelState.AddModelError(nameof(collection.PostImageUrl), imageError);
                }
            }

            var category = dataHelperForCategory.GetAllData().FirstOrDefault(x => x.Name == collection.PostCategory);
            if (category == null)
            {
                ModelState.AddModelError(nameof(collection.PostCategory), "الصنف المحدد غير موجود.");
            }

            if (!ModelState.IsValid || category == null)
            {
                LoadCategories(collection.PostCategory);
                ViewData["CurrentImage"] = existing.PostImageUrl;
                return View(collection);
            }

            // Keep the old image unless a new file was uploaded.
            var newFileName = hasNewImage ? filesHelper.UploadFile(collection.PostImageUrl) : null;

            var updated = new AuthorPost
            {
                Id = existing.Id,
                UserId = existing.UserId,
                UserName = existing.UserName,
                FullName = existing.FullName,
                AuthorId = existing.AuthorId,
                AddedDate = existing.AddedDate,
                CategoryId = category.Id,
                PostCategory = category.Name,
                PostTitle = collection.PostTitle,
                PostDescription = collection.PostDescription,
                PostImageUrl = newFileName ?? existing.PostImageUrl
            };

            if (dataHelper.Edit(id, updated) == 1)
            {
                if (newFileName != null)
                {
                    filesHelper.DeleteFile(existing.PostImageUrl); // replaced image is removed
                }
                return RedirectToAction(nameof(Index));
            }

            if (newFileName != null)
            {
                filesHelper.DeleteFile(newFileName);
            }
            ModelState.AddModelError(string.Empty, "تعذر حفظ التعديلات. الرجاء المحاولة مرة أخرى.");
            LoadCategories(collection.PostCategory);
            ViewData["CurrentImage"] = existing.PostImageUrl;
            return View(collection);
        }

        // GET: Post/Delete/5  (shows a confirmation form; it never deletes)
        public async Task<IActionResult> Delete(int id)
        {
            var post = dataHelper.Find(id);
            if (post == null) return NotFound();
            if (!await CanManageAsync(post)) return Forbid();
            return View(post);
        }

        // POST: Post/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var post = dataHelper.Find(id);
            if (post == null) return NotFound();
            if (!await CanManageAsync(post)) return Forbid();

            if (dataHelper.Delete(id) == 1)
            {
                filesHelper.DeleteFile(post.PostImageUrl);
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "تعذر حذف المقالة. الرجاء المحاولة مرة أخرى.");
            return View(post);
        }
    }
}
