using MongoDB.Driver;
using Weather_App_Backend.Models;

namespace Weather_App_Backend.Services
{
    public class RecentCityService
    {
        private readonly MongoDbContext _context;

        public RecentCityService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task AddRecentAsync(string userId, string city)
        {
            var recent = new RecentCity { UserId = userId, City = city };
            await _context.RecentCities.InsertOneAsync(recent);
        }

        public async Task<List<string>> GetRecentsAsync(string userId)
        {
            var filter = Builders<RecentCity>.Filter.Eq(r => r.UserId, userId);
            var result = await _context.RecentCities.Find(filter)
                                .SortByDescending(r => r.Timestamp)
                                .Limit(5)
                                .ToListAsync();
            return result.Select(r => r.City).ToList();
        }

        // ✅ New method to delete a recent city
        public async Task DeleteRecentAsync(string userId, string city)
        {
            var filter = Builders<RecentCity>.Filter.And(
                Builders<RecentCity>.Filter.Eq(r => r.UserId, userId),
                Builders<RecentCity>.Filter.Eq(r => r.City, city)
            );

            await _context.RecentCities.DeleteManyAsync(filter);
        }
    }
}
