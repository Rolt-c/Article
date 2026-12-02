using ArticlProject.Core;
using ArticlProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArticlProject.Controllers
{
    [Authorize(Policy = "Admin")]
    public class CategoryController : Controller
    {
        private const int pageItem = 10;

        private readonly IDataHelper<Category> dataHelper;

        public CategoryController(IDataHelper<Category> dataHelper)
        {
            this.dataHelper = dataHelper;
        }

        // GET: Category
        public IActionResult Index(int? id)
        {
            IEnumerable<Category> query = dataHelper.GetAllData();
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

        // GET: Category/Search
        public IActionResult Search(string? SearchItem)
        {
            var result = string.IsNullOrWhiteSpace(SearchItem) ? dataHelper.GetAllData() : dataHelper.Search(SearchItem);
            ViewData["IsSearch"] = true;
            return View("Index", result.OrderBy(x => x.Id).ToList());
        }

        // GET: Category/Create
        public IActionResult Create()
        {
            return View(new Category());
        }

        // POST: Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category collection)
        {
            if (!ModelState.IsValid) return View(collection);

            if (dataHelper.Add(collection) == 1)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "تعذر حفظ الصنف. الرجاء المحاولة مرة أخرى.");
            return View(collection);
        }

        // GET: Category/Edit/5
        public IActionResult Edit(int id)
        {
            var category = dataHelper.Find(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: Category/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category collection)
        {
            if (id != collection.Id) return BadRequest();
            if (!ModelState.IsValid) return View(collection);

            if (dataHelper.Edit(id, collection) == 1)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "تعذر حفظ التعديلات. الرجاء المحاولة مرة أخرى.");
            return View(collection);
        }

        // GET: Category/Delete/5  (confirmation page; it never deletes)
        public IActionResult Delete(int id)
        {
            var category = dataHelper.Find(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: Category/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = dataHelper.Find(id);
            if (category == null) return NotFound();

            if (dataHelper.Delete(id) == 1)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "لا يمكن حذف هذا الصنف لأنه مرتبط بمقالات.");
            return View(category);
        }
    }
}
