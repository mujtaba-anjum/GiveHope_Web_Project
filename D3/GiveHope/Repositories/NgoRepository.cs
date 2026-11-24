using Dapper;
using GiveHope.Data;
using GiveHope.Models;

namespace GiveHope.Repositories
{
    public class NgoRepository : INgoRepository
    {
        private readonly DapperContext _context;

        public NgoRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(Ngo ngo)
        {
            var sql = @"INSERT INTO Ngos (UserId, Name, RegistrationNumber, City, Status)
                        VALUES (@UserId, @Name, @RegistrationNumber, @City, @Status);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(sql, ngo);
            }
        }

        public async Task<Ngo> GetByUserIdAsync(string userId)
        {
            var sql = "SELECT * FROM Ngos WHERE UserId = @UserId";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<Ngo>(sql, new { UserId = userId });
            }
        }

        public async Task<IEnumerable<Ngo>> GetByStatusAsync(string status)
        {
            var sql = "SELECT * FROM Ngos WHERE Status = @Status ORDER BY CreatedAt DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Ngo>(sql, new { Status = status });
            }
        }

        public async Task<int> SetStatusAsync(int id, string status)
        {
            var sql = "UPDATE Ngos SET Status = @Status WHERE Id = @Id";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(sql, new { Id = id, Status = status });
            }
        }
    }
}
