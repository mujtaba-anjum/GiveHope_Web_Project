using Dapper;
using GiveHope.Data;
using GiveHope.Models;

namespace GiveHope.Repositories
{
    public class DonationRepository : IDonationRepository
    {
        private readonly DapperContext _context;

        public DonationRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<decimal> AddAsync(Donation donation)
        {
            var insertSql = @"INSERT INTO Donations (CampaignId, DonorId, Amount, PaymentMethod, IsAnonymous)
                              VALUES (@CampaignId, @DonorId, @Amount, @PaymentMethod, @IsAnonymous)";

            var updateSql = @"UPDATE Campaigns
                              SET RaisedAmount = RaisedAmount + @Amount,
                                  Status = CASE WHEN RaisedAmount + @Amount >= TargetAmount THEN 'Completed' ELSE Status END
                              WHERE Id = @CampaignId;
                              SELECT RaisedAmount FROM Campaigns WHERE Id = @CampaignId;";

            using (var connection = _context.CreateConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    await connection.ExecuteAsync(insertSql, donation, transaction);

                    var newRaised = await connection.ExecuteScalarAsync<decimal>(
                        updateSql,
                        new { donation.Amount, donation.CampaignId },
                        transaction);

                    transaction.Commit();
                    return newRaised;
                }
            }
        }

        public async Task<IEnumerable<Donation>> GetByDonorAsync(string donorId)
        {
            var sql = @"SELECT d.*, c.Title AS CampaignTitle, n.Name AS NgoName
                        FROM Donations d
                        JOIN Campaigns c ON c.Id = d.CampaignId
                        JOIN Ngos n ON n.Id = c.NgoId
                        WHERE d.DonorId = @DonorId
                        ORDER BY d.CreatedAt DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Donation>(sql, new { DonorId = donorId });
            }
        }

        public async Task<IEnumerable<Donation>> GetByNgoAsync(int ngoId)
        {
            var sql = @"SELECT d.*, c.Title AS CampaignTitle,
                               CASE WHEN d.IsAnonymous = 1 THEN 'Anonymous' ELSE ISNULL(u.FullName, 'Donor') END AS DonorName
                        FROM Donations d
                        JOIN Campaigns c ON c.Id = d.CampaignId
                        LEFT JOIN AspNetUsers u ON u.Id = d.DonorId
                        WHERE c.NgoId = @NgoId
                        ORDER BY d.CreatedAt DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Donation>(sql, new { NgoId = ngoId });
            }
        }
    }
}
