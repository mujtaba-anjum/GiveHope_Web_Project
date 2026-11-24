using Dapper;
using GiveHope.Data;
using GiveHope.Models;

namespace GiveHope.Repositories
{
    public class CampaignRepository : ICampaignRepository
    {
        private readonly DapperContext _context;

        public CampaignRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Campaign>> GetAllAsync(string term = null)
        {
            var sql = @"SELECT c.*, n.Name AS NgoName
                        FROM Campaigns c
                        JOIN Ngos n ON n.Id = c.NgoId
                        WHERE @Term IS NULL
                           OR c.Title LIKE '%' + @Term + '%'
                           OR c.Category LIKE '%' + @Term + '%'
                        ORDER BY c.CreatedAt DESC";

            var searchText = string.IsNullOrWhiteSpace(term) ? null : term.Trim();

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Campaign>(sql, new { Term = searchText });
            }
        }

        public async Task<Campaign> GetByIdAsync(int id)
        {
            var sql = @"SELECT c.*, n.Name AS NgoName
                        FROM Campaigns c
                        JOIN Ngos n ON n.Id = c.NgoId
                        WHERE c.Id = @Id";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<Campaign>(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<Campaign>> GetByNgoAsync(int ngoId)
        {
            var sql = @"SELECT c.*, n.Name AS NgoName
                        FROM Campaigns c
                        JOIN Ngos n ON n.Id = c.NgoId
                        WHERE c.NgoId = @NgoId
                        ORDER BY c.CreatedAt DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Campaign>(sql, new { NgoId = ngoId });
            }
        }

        public async Task<int> AddAsync(Campaign campaign)
        {
            var sql = @"INSERT INTO Campaigns (NgoId, Title, Description, Category, TargetAmount, RaisedAmount, Deadline)
                        VALUES (@NgoId, @Title, @Description, @Category, @TargetAmount, @RaisedAmount, @Deadline);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(sql, campaign);
            }
        }
    }
}
