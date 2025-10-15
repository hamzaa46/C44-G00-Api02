namespace Domain.Contracts
{
    public interface IGenericRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        // Add your method signatures here

        // GetAll we can use AsNoTracking for read-only scenarios to improve performance
        // By default, AsNoTracking is false
        // we used IEnumerable <TEntity> To return a collection of entities
        // But IEnumerable is more flexible and can be converted to a list if needed
        // Also, we used Task<IEnumerable<TEntity>> to make the method asynchronous
        // This is important for performance, especially when dealing with I/O operations like database access

        // Asynchronous methods help to avoid blocking the main thread and improve scalability
              
        Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false); 
        
        // GetById
        Task<TEntity?> GetByIdAsync(TKey id);
        // Add
        Task AddAsync(TEntity entity);
        // Update
        void Update(TEntity entity);
        // Remove
        void Delete(TEntity entity);
    }
}
