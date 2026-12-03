using Dapper;
using GiveHope.Data;
using GiveHope.Models;

namespace GiveHope.Repositories
{
    public class NgoRepository : Repository<Ngo>, INgoRepository
    {
        public NgoRepository(DapperContext context) : base(context)
        {
        }

        public async Task<Ngo> GetByUserIdAsync(string userId)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<Ngo>(
                    "SELECT * FROM Ngos WHERE UserId = @UserId", new { UserId = userId });
            }
        }

        public async Task<IEnumerable<Ngo>> GetByStatusAsync(string status)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryAsync<Ngo>(
                    "SELECT * FROM Ngos WHERE Status = @Status ORDER BY CreatedAt DESC", new { Status = status });
            }
        }

        public async Task<int> SetStatusAsync(int id, string status)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.ExecuteAsync(
                    "UPDATE Ngos SET Status = @Status WHERE Id = @Id", new { Id = id, Status = status });
            }
        }
    }
}
