using CafeFlow.Dto.CategoryDtos;
using CafeFlow.Dto.CommonDtos;

namespace CafeFlow.Business.Services.Abstract
{
    public interface ICategoryService
    {
        Task<List<CategoryMenuDto>>
            GetActiveCategoriesAsync();

        Task<List<CategoryListDto>>
            GetAllCategoriesAsync();

        Task<ResultDto<CategoryListDto>>
            GetByIdAsync(int id);

        Task<ResultDto<CategoryListDto>>
            CreateAsync(CreateCategoryDto dto);

        Task<ResultDto>
            UpdateAsync(UpdateCategoryDto dto);

        Task<ResultDto>
            DeleteAsync(int id);

        Task<ResultDto>
            ChangeStatusAsync(int id);
    }
}