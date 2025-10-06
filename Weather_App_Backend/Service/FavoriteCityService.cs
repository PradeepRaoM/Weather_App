using MongoDB.Driver;
using Weather_App_Backend.Models;

namespace Weather_App_Backend.Services
{
    public class FavoriteCityService
    {
        private readonly MongoDbContext _context;

        public FavoriteCityService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task AddFavoriteAsync(string userId, string city)
        {
            var exists = await _context.FavoriteCities
                .Find(f => f.UserId == userId && f.City.ToLower() == city.ToLower())
                .AnyAsync();

            if (exists)
                throw new Exception($"{city} is already in favorites.");

            var fav = new FavoriteCity { UserId = userId, City = city };
            await _context.FavoriteCities.InsertOneAsync(fav);
        }


        public async Task<List<string>> GetFavoritesAsync(string userId)
        {
            var filter = Builders<FavoriteCity>.Filter.Eq(f => f.UserId, userId);
            var result = await _context.FavoriteCities.Find(filter).ToListAsync();
            return result.Select(r => r.City).ToList();
        }
        public async Task<bool> IsCityAlreadyFavoriteAsync(string userId, string city)
        {
            var filter = Builders<FavoriteCity>.Filter.And(
                Builders<FavoriteCity>.Filter.Eq(f => f.UserId, userId),
                Builders<FavoriteCity>.Filter.Eq(f => f.City, city)
            );

            var count = await _context.FavoriteCities.CountDocumentsAsync(filter);
            return count > 0;
        }

        public async Task DeleteFavoriteAsync(string userId, string city)
        {
            var filter = Builders<FavoriteCity>.Filter.And(
                Builders<FavoriteCity>.Filter.Eq(f => f.UserId, userId),
                Builders<FavoriteCity>.Filter.Eq(f => f.City, city)
            );

            await _context.FavoriteCities.DeleteOneAsync(filter);
        }

    }
}
