namespace Domain.Contracts
{
    public interface IUnitOfWork
    {
        // Save changes to the database asynchronously
        // Returns the number of state entries written to the database
        
        Task<int> SaveChangesAsync();


        // Get a generic repository for the specified entity type and key type
        // TEntity: The type of the entity
        // TKey: The type of the entity's key
        
        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
        
    }
}
