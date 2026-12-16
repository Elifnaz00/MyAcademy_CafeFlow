using CafeFlow.Business.Services.Abstract;
using CafeFlow.Dto.CategoryDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(
            ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories =
                await _categoryService.GetAllCategoriesAsync();

            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateCategoryDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateCategoryDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result =
                await _categoryService.CreateAsync(dto);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.Message ?? "Category could not be created.");

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty, error);
                }

                return View(dto);
            }

            TempData["SuccessMessage"] =
                "Category created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var result =
                await _categoryService.GetByIdAsync(id);

            if (!result.IsSuccess || result.Data == null)
                return NotFound();

            var category = result.Data;

            var dto = new UpdateCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ImageUrl = category.ImageUrl,
                Icon = category.Icon,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            UpdateCategoryDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result =
                await _categoryService.UpdateAsync(dto);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.Message ?? "Category could not be updated.");

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty, error);
                }

                return View(dto);
            }

            TempData["SuccessMessage"] =
                "Category updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result =
                await _categoryService.DeleteAsync(id);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] =
                    "Category deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    result.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id)
        {
            var result =
                await _categoryService.ChangeStatusAsync(id);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] =
                    "Category status updated.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    result.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}