using Dapper;
using GiveHope.Data;
using GiveHope.Models;

namespace GiveHope.Repositories
{
    public class CampaignRepository : Repository<Campaign>, ICampaignRepository
    {
        private const string SelectWithNgo = @"SELECT c.*, n.Name AS NgoName, n.Status AS NgoStatus
                                               FROM Campaigns c
                                               JOIN Ngos n ON n.Id = c.NgoId";

        public CampaignRepository(DapperContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Campaign>> GetAllAsync()
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryAsync<Campaign>(SelectWithNgo + " ORDER BY c.CreatedAt DESC");
            }
        }

        public override async Task<Campaign> GetByIdAsync(int id)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<Campaign>(
                    SelectWithNgo + " WHERE c.Id = @Id", new { Id = id });
            }
        }

        public async Task<IEnumerable<Campaign>> GetPublicAsync(string term = null)
        {
            var sql = SelectWithNgo + @"
                      WHERE n.Status = 'Approved'
                        AND c.Status <> 'Closed'
                        AND (@Term IS NULL
                             OR c.Title LIKE '%' + @Term + '%'
                             OR c.Category LIKE '%' + @Term + '%')
                      ORDER BY c.CreatedAt DESC";

            var searchText = string.IsNullOrWhiteSpace(term) ? null : term.Trim();

            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryAsync<Campaign>(sql, new { Term = searchText });
            }
        }

        public async Task<IEnumerable<Campaign>> GetByNgoAsync(int ngoId)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryAsync<Campaign>(
                    SelectWithNgo + " WHERE c.NgoId = @NgoId ORDER BY c.CreatedAt DESC", new { NgoId = ngoId });
            }
        }

        public async Task<IEnumerable<Campaign>> GetTopAsync(int count)
        {
            var sql = @"SELECT TOP (@Count) c.*, n.Name AS NgoName, n.Status AS NgoStatus
                        FROM Campaigns c
                        JOIN Ngos n ON n.Id = c.NgoId
                        ORDER BY c.RaisedAmount DESC";

            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryAsync<Campaign>(sql, new { Count = count });
            }
        }

        public async Task<int> SetStatusAsync(int id, string status)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.ExecuteAsync(
                    "UPDATE Campaigns SET Status = @Status WHERE Id = @Id", new { Id = id, Status = status });
            }
        }
    }
}
