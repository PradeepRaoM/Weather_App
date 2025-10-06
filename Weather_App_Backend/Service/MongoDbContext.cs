using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Weather_App_Backend.Models;

namespace Weather_App_Backend.Services
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration["MongoDB:ConnectionString"]);
            _database = client.GetDatabase(configuration["MongoDB:DatabaseName"]);
        }

        public IMongoCollection<FavoriteCity> FavoriteCities => _database.GetCollection<FavoriteCity>("FavoriteCities");
        public IMongoCollection<RecentCity> RecentCities => _database.GetCollection<RecentCity>("RecentCities");
    }
}
