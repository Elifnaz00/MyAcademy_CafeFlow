using CafeFlow.Business.Services.Abstract;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.DataAccess.UnitOfWork;
using CafeFlow.Dto.CategoryDtos;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Entities.Concrete;
using Mapster;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace CafeFlow.Business.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository
            _categoryRepository;

        private readonly IProductRepository
            _productRepository;

        private readonly IValidator<CreateCategoryDto>
    _createCategoryValidator;

        private readonly IValidator<UpdateCategoryDto>
            _updateCategoryValidator;

        private readonly IUnitOfWork _unitOfWork;

      
        public CategoryService(
    ICategoryRepository categoryRepository,
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateCategoryDto> createCategoryValidator,
    IValidator<UpdateCategoryDto> updateCategoryValidator)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _createCategoryValidator = createCategoryValidator;
            _updateCategoryValidator = updateCategoryValidator;
        }

        public async Task<List<CategoryMenuDto>>
            GetActiveCategoriesAsync()
        {
            var categories = await _categoryRepository
                .GetActiveCategoriesAsync();

            return categories
                .Adapt<List<CategoryMenuDto>>();
        }

        public async Task<List<CategoryListDto>>
            GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository
                .GetCategoriesWithProductsAsync();

            return categories.Select(category =>
            {
                var dto = category.Adapt<CategoryListDto>();

                dto.ProductCount = category.Products.Count;

                return dto;
            }).ToList();
        }

        public async Task<ResultDto<CategoryListDto>>
            GetByIdAsync(int id)
        {
            var category = await _categoryRepository
                .GetByIdAsync(id);

            if (category == null)
            {
                return new ResultDto<CategoryListDto>
                {
                    IsSuccess = false,
                    Message = "Kategori bulunamadı."
                };
            }

            var dto = category.Adapt<CategoryListDto>();

            dto.ProductCount = await _productRepository
                .CountAsync(x => x.CategoryId == id);

            return new ResultDto<CategoryListDto>
            {
                IsSuccess = true,
                Data = dto
            };
        }

        public async Task<ResultDto<CategoryListDto>>
     CreateAsync(CreateCategoryDto dto)
        {
            var validationResult =
                await _createCategoryValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ResultDto<CategoryListDto>
                {
                    IsSuccess = false,
                    Message = "Doğrulama hatası.",
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }

            var name = dto.Name.Trim();

            var exists = await _categoryRepository
                .AnyAsync(x => x.Name == name);

            if (exists)
            {
                return new ResultDto<CategoryListDto>
                {
                    IsSuccess = false,
                    Message = "Bu kategori zaten mevcut."
                };
            }

            var category = dto.Adapt<Category>();

            await _categoryRepository.AddAsync(category);

            await _unitOfWork.SaveChangesAsync();

            var result = category.Adapt<CategoryListDto>();

            result.ProductCount = 0;

            return new ResultDto<CategoryListDto>
            {
                IsSuccess = true,
                Message = "Kategori başarıyla oluşturuldu.",
                Data = result
            };
        }

        public async Task<ResultDto>
       UpdateAsync(UpdateCategoryDto dto)
        {
            var validationResult =
                await _updateCategoryValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Doğrulama hatası.",
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }

            var category = await _categoryRepository
                .GetByIdAsync(dto.Id);

            if (category == null)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Kategori bulunamadı."
                };
            }

            var name = dto.Name.Trim();

            var exists = await _categoryRepository
                .AnyAsync(x =>
                    x.Name == name &&
                    x.Id != dto.Id);

            if (exists)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Bu kategori adı zaten kullanılıyor."
                };
            }

            dto.Adapt(category);

            _categoryRepository.Update(category);

            await _unitOfWork.SaveChangesAsync();

            return new ResultDto
            {
                IsSuccess = true,
                Message = "Kategori başarıyla güncellendi."
            };
        }

        public async Task<ResultDto> DeleteAsync(int id)
        {
            var category = await _categoryRepository
                .GetByIdAsync(id);

            if (category == null)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Kategori bulunamadı."
                };
            }

            var hasProducts = await _productRepository
                .AnyAsync(x => x.CategoryId == id);

            if (hasProducts)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Kategoriye bağlı ürünler bulunmaktadır. " +
                              "Kategori silmek yerine pasife alınabilir."
                };
            }

            _categoryRepository.Delete(category);

            await _unitOfWork.SaveChangesAsync();

            return new ResultDto
            {
                IsSuccess = true,
                Message = "Kategori başarıyla silindi."
            };
        }

        public async Task<ResultDto>
            ChangeStatusAsync(int id)
        {
            var category = await _categoryRepository
                .GetByIdAsync(id);

            if (category == null)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Kategori bulunamadı."
                };
            }

            category.IsActive = !category.IsActive;

            _categoryRepository.Update(category);

            await _unitOfWork.SaveChangesAsync();

            return new ResultDto
            {
                IsSuccess = true,
                Message = category.IsActive
                    ? "Kategori aktif hale getirildi."
                    : "Kategori pasif hale getirildi."
            };
        }
    }
}