using Domain;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext dbContext;
        // Thread-safe dictionary to store and reuse repository instances.
        // Key: Entity type name, Value: repository object.
        private ConcurrentDictionary<string, object> _repositories;

        public UnitOfWork(StoreDbContext _dbContext)
        {
            // Store the shared DbContext instance that will be used by all repositories.
            dbContext = _dbContext;

            // Initialize the repositories dictionary.
            // Using ConcurrentDictionary ensures thread-safe access if used concurrently.
            _repositories = new ConcurrentDictionary<string, object>();
        }

        /// <summary>
        /// Get a generic repository instance for the requested entity type (TEntity) and key (TKey).
        /// Repositories are created lazily and cached in _repositories so that multiple calls
        /// for the same entity type return the same repository instance within this UnitOfWork.
        /// </summary>
        //// <typeparam name="TEntity">Entity type (must inherit BaseEntity&lt;TKey&gt;)</typeparam>
        //// <typeparam name="TKey">Type of the primary key</typeparam>
        /// <returns>IGenericRepository&lt;TEntity, TKey&gt; instance</returns>
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : BaseEntity<TKey>

            // GetOrAdd: if repository already exists in dictionary, return it;
            // otherwise, create a new GenericRepository and add it to the dictionary.
            => (IGenericRepository<TEntity, TKey>)_repositories.GetOrAdd(typeof(TEntity).Name,
                (_) => new GenericRepository<TEntity, TKey>(dbContext));

        // Save all pending changes to the database through the shared DbContext.
        public async Task<int> SaveChangesAsync()
            // Call EF Core SaveChangesAsync to commit changes asynchronously.
            => await dbContext.SaveChangesAsync();

    }
}