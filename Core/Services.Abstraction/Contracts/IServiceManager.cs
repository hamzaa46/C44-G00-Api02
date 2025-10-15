namespace Services.Abstraction.Contracts
{
    public interface IServiceManager
    {
        // Add service properties for each entity service
        // Get causes the service to be instantiated when accessed
        // why get only ? To ensure services are only created when needed
        public IProductService productService { get; }
    }
}
