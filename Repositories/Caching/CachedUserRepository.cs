using GenericRepositoryExample.Entities;
using GenericRepositoryExample.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace GenericRepositoryExample.Repositories.Caching
{
    /// <summary>
    /// Adds caching to user retrieval logic using IMemoryCache.
    /// </summary>
    public class CachedUserRepository : IUserRepository
    {
        private readonly IUserRepository _inner;
        private readonly IDistributedCache _cache;
        private readonly JsonSerializerOptions _jsonOptions;
        public CachedUserRepository(IUserRepository inner, IDistributedCache cache)
        {
            _inner = inner;
            _cache = cache;
            _jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase};
        }
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            string cacheKey = "users:all";
            var cachedData = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cachedData))
            {
                return JsonSerializer.Deserialize<IEnumerable<User>>(cachedData, _jsonOptions)!;
            }

            var users = await _inner.GetAllAsync();

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            };

            var serialized = JsonSerializer.Serialize(users, _jsonOptions);
            await _cache.SetStringAsync(cacheKey, serialized, options);

            return users;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            string cacheKey = $"user:{id}";
            var cachedData = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cachedData))
            {
                return JsonSerializer.Deserialize<User>(cachedData, _jsonOptions);
            }

            var user = await _inner.GetByIdAsync(id);

            if (user != null)
            {
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
                };

                var serialized = JsonSerializer.Serialize(user, _jsonOptions);
                await _cache.SetStringAsync(cacheKey, serialized, options);
            }

            return user;
        }

        public async Task AddAsync(User entity)
        {
            await _inner.AddAsync(entity);

            // Invalidate cache
            await _cache.RemoveAsync("users:all");
        }

        public async Task UpdateAsync(User entity)
        {
            await _inner.UpdateAsync(entity);

            // Invalidate relevant cache
            await _cache.RemoveAsync($"user:{entity.Id}");
            await _cache.RemoveAsync("users:all");
        }

        public async Task DeleteAsync(int id)
        {
            await _inner.DeleteAsync(id);

            // Invalidate cache
            await _cache.RemoveAsync($"user:{id}");
            await _cache.RemoveAsync("users:all");
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            // This is not cached — you can cache by email if needed
            return await _inner.GetByEmailAsync(email);
        }

    }
}
