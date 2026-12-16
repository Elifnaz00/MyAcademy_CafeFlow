using CafeFlow.Dto.CategoryDtos;
using CafeFlow.Dto.ProductDtos;
using CafeFlow.Dto.CustomerDtos;
using CafeFlow.Dto.TableDtos;
using CafeFlow.Entities.Concrete;
using Mapster;

namespace CafeFlow.Business.Mappings
{
    public static class MappingConfig
    {
        public static void RegisterMappings()
        {
            // Category -> CategoryMenuDto
            TypeAdapterConfig<Category, CategoryMenuDto>
                .NewConfig();

            // Category -> CategoryListDto
            TypeAdapterConfig<Category, CategoryListDto>
                .NewConfig()
                .Ignore(dest => dest.ProductCount);

            // CreateCategoryDto -> Category
            TypeAdapterConfig<CreateCategoryDto, Category>
                .NewConfig()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.CreatedAt)
                .Ignore(dest => dest.UpdatedAt)
                .Ignore(dest => dest.Products)
                .Map(dest => dest.Name,
                     src => src.Name.Trim());

            // UpdateCategoryDto -> Category
            TypeAdapterConfig<UpdateCategoryDto, Category>
                .NewConfig()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.CreatedAt)
                .Ignore(dest => dest.UpdatedAt)
                .Ignore(dest => dest.Products)
                .Map(dest => dest.Name,
                     src => src.Name.Trim());

            // Product -> ProductListDto
            TypeAdapterConfig<Product, ProductListDto>
                .NewConfig()
                .Map(dest => dest.CategoryName,
                     src => src.Category.Name)
                .Ignore(dest => dest.StartingPrice)
                .Ignore(dest => dest.DefaultSizePrice);

            // Product -> ProductDetailDto
            TypeAdapterConfig<Product, ProductDetailDto>
                .NewConfig()
                .Map(dest => dest.CategoryName,
                     src => src.Category.Name)
                .Ignore(dest => dest.DefaultSizeId)
                .Ignore(dest => dest.DefaultSizePrice)
                .Ignore(dest => dest.Sizes)
                .Ignore(dest => dest.OptionGroups);

            // Customer -> CustomerDto
            TypeAdapterConfig<Customer, CustomerDto>
                .NewConfig()
                .Map(dest => dest.FullName,
                     src => src.FirstName + " " + src.LastName);

            // CreateCustomerDto -> Customer
            TypeAdapterConfig<CreateCustomerDto, Customer>
                .NewConfig()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.CreatedAt)
                .Ignore(dest => dest.UpdatedAt)
                .Ignore(dest => dest.AppUserId)
                .Ignore(dest => dest.AppUser)
                .Ignore(dest => dest.Orders);

            // Table -> TableDto
            TypeAdapterConfig<Table, TableDto>
                .NewConfig();
        }
    }
}