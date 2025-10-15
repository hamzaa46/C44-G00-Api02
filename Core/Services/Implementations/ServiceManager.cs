using AutoMapper;
using Domain.Contracts;
using Services.Abstraction.Contracts;

namespace Services.Implementations
{
    // ----------------------------------------------------
    // This class acts as a single access point for all application services.
    // Instead of injecting multiple individual services into controllers,
    // we inject only the ServiceManager, which creates and manages them as needed.
    public class ServiceManager(IUnitOfWork _unitOfWork, IMapper _mapper) : IServiceManager
    {
        //  Lazy<IProductService> explanation:
        // The ProductService will NOT be created until it’s actually requested.
        // This improves performance and avoids unnecessary resource usage.

        private readonly Lazy<IProductService> _productService =
            new Lazy<IProductService>(() => new ProductService(_unitOfWork, _mapper));

        //  Public property that exposes the ProductService instance.
        // On the first access → it creates a new ProductService object.
        // On subsequent accesses → it returns the same previously created instance.
        public IProductService productService => _productService.Value;
    }
}
