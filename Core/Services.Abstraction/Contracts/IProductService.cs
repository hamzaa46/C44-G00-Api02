using Shared.Dtos;

namespace Services.Abstraction.Contracts
{
    public interface IProductService
    {
        // Get All Product
        Task<IEnumerable<ProductResultDto>> GetAllProductAsync();

        // Get All Product By ID
        Task<ProductResultDto> GetProductByIdAsync(int id);
        // Get All Brands
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();

        // Get All Types
        Task<IEnumerable<TypeResultDto>> GetAllTypeAsync();
    }
}
