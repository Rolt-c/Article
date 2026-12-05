using System.Security.Claims;
using ArticlProject.Code;
using ArticlProject.Core;
using ArticlProject.CoreView;
using ArticlProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArticlProject.Controllers
{
    public class AuthorController : Controller
    {
        private const int pageItem = 10;

        private readonly IDataHelper<Author> dataHelper;
        private readonly IAuthorizationService authorizationService;
        private readonly FilesHelper filesHelper;

        public AuthorController(
            IDataHelper<Author> dataHelper,
            IAuthorizationService authorizationService,
            FilesHelper filesHelper)
        {
            this.dataHelper = dataHelper;
            this.authorizationService = authorizationService;
            this.filesHelper = filesHelper;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        private async Task<bool> IsAdminAsync() =>
            (await authorizationService.AuthorizeAsync(User, "Admin")).Succeeded;

        // GET: Author  (Admin only)
        [Authorize(Policy = "Admin")]
        public IActionResult Index(int? id)
        {
            IEnumerable<Author> query = dataHelper.GetAllData();
            var hasCursor = id.HasValue && id.Value > 0;
            if (hasCursor)
            {
                query = query.Where(x => x.Id > id!.Value);
            }

            var page = query.OrderBy(x => x.Id).Take(pageItem).ToList();
            ViewData["IsFirstPage"] = !hasCursor;
            ViewData["NextId"] = page.Count == pageItem ? page.Last().Id : (int?)null;
            return View(page);
        }

        // GET: Author/Search  (Admin only)
        [Authorize(Policy = "Admin")]
        public IActionResult Search(string? SearchItem)
        {
            var result = string.IsNullOrWhiteSpace(SearchItem) ? dataHelper.GetAllData() : dataHelper.Search(SearchItem);
            ViewData["IsSearch"] = true;
            return View("Index", result.OrderBy(x => x.Id).ToList());
        }

        // GET: Author/Edit/5  (the profile's owner, or an Admin)
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var author = dataHelper.Find(id);
            if (author == null) return NotFound();

            var admin = await IsAdminAsync();
            if (author.UserId != CurrentUserId && !admin) return Forbid();

            ViewData["CurrentImage"] = author.ProfileImageUrl;
            ViewData["IsAdmin"] = admin;
            return View(new AuthorView
            {
                Id = author.Id,
                UserId = author.UserId,
                UserName = author.UserName,
                FullName = author.FullName,
                Bio = author.Bio,
                FaceBook = author.FaceBook,
                Instagram = author.Instagram,
                Twitter = author.Twitter
            });
        }

        // POST: Author/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, AuthorView collection)
        {
            if (id != collection.Id) return BadRequest();

            var existing = dataHelper.Find(id);
            if (existing == null) return NotFound();

            var admin = await IsAdminAsync();
            if (existing.UserId != CurrentUserId && !admin) return Forbid();

            var hasNewImage = collection.ProfileImageUrl != null && collection.ProfileImageUrl.Length > 0;
            if (hasNewImage)
            {
                var imageError = filesHelper.Validate(collection.ProfileImageUrl, required: false);
                if (imageError != null)
                {
                    ModelState.AddModelError(nameof(collection.ProfileImageUrl), imageError);
                }
            }

            if (!ModelState.IsValid)
            {
                ViewData["CurrentImage"] = existing.ProfileImageUrl;
                ViewData["IsAdmin"] = admin;
                collection.UserName = existing.UserName;
                return View(collection);
            }

            var newFileName = hasNewImage ? filesHelper.UploadFile(collection.ProfileImageUrl) : null;

            var updated = new Author
            {
                Id = existing.Id,
                UserId = existing.UserId,          // identity link is never editable
                UserName = existing.UserName,
                FullName = collection.FullName,
                Bio = collection.Bio,
                FaceBook = collection.FaceBook,
                Instagram = collection.Instagram,
                Twitter = collection.Twitter,
                ProfileImageUrl = newFileName ?? existing.ProfileImageUrl
            };

            if (dataHelper.Edit(id, updated) == 1)
            {
                if (newFileName != null)
                {
                    filesHelper.DeleteFile(existing.ProfileImageUrl);
                }
                return admin ? RedirectToAction(nameof(Index)) : Redirect("/AdminIndex");
            }

            if (newFileName != null)
            {
                filesHelper.DeleteFile(newFileName);
            }
            ModelState.AddModelError(string.Empty, "تعذر حفظ التعديلات. الرجاء المحاولة مرة أخرى.");
            ViewData["CurrentImage"] = existing.ProfileImageUrl;
            ViewData["IsAdmin"] = admin;
            collection.UserName = existing.UserName;
            return View(collection);
        }

        // GET: Author/Delete/5  (Admin only; confirmation page)
        [Authorize(Policy = "Admin")]
        public IActionResult Delete(int id)
        {
            var author = dataHelper.Find(id);
            if (author == null) return NotFound();
            return View(author);
        }

        // POST: Author/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var author = dataHelper.Find(id);
            if (author == null) return NotFound();

            if (dataHelper.Delete(id) == 1)
            {
                filesHelper.DeleteFile(author.ProfileImageUrl);
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "لا يمكن حذف هذا الناشر لأنه مرتبط بمقالات. احذف مقالاته أولاً.");
            return View(author);
        }
    }
}
