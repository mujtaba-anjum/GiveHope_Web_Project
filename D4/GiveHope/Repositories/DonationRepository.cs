using Dapper;
using GiveHope.Data;
using GiveHope.Models;
using GiveHope.ViewModels;

namespace GiveHope.Repositories
{
    public class DonationRepository : Repository<Donation>, IDonationRepository
    {
        public DonationRepository(DapperContext context) : base(context)
        {
        }

        public async Task<decimal> DonateAsync(Donation donation)
        {
            var insertSql = @"INSERT INTO Donations (CampaignId, DonorId, Amount, PaymentMethod, IsAnonymous)
                              VALUES (@CampaignId, @DonorId, @Amount, @PaymentMethod, @IsAnonymous)";

            var updateSql = @"UPDATE Campaigns
                              SET RaisedAmount = RaisedAmount + @Amount,
                                  Status = CASE WHEN RaisedAmount + @Amount >= TargetAmount THEN 'Completed' ELSE Status END
                              WHERE Id = @CampaignId;
                              SELECT RaisedAmount FROM Campaigns WHERE Id = @CampaignId;";

            using (var connection = Context.CreateConnection())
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

            using (var connection = Context.CreateConnection())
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

            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryAsync<Donation>(sql, new { NgoId = ngoId });
            }
        }

        public async Task<IEnumerable<Donation>> SearchAsync(DonationFilter filter)
        {
            var sql = @"SELECT TOP 200 d.*, c.Title AS CampaignTitle, n.Name AS NgoName,
                               ISNULL(u.FullName, 'Donor') AS DonorName
                        FROM Donations d
                        JOIN Campaigns c ON c.Id = d.CampaignId
                        JOIN Ngos n ON n.Id = c.NgoId
                        LEFT JOIN AspNetUsers u ON u.Id = d.DonorId
                        WHERE (@CampaignId IS NULL OR d.CampaignId = @CampaignId)
                          AND (@PaymentMethod IS NULL OR d.PaymentMethod = @PaymentMethod)
                          AND (@From IS NULL OR d.CreatedAt >= @From)
                          AND (@To IS NULL OR d.CreatedAt < DATEADD(day, 1, @To))
                        ORDER BY d.CreatedAt DESC";

            var parameters = new
            {
                filter.CampaignId,
                PaymentMethod = string.IsNullOrWhiteSpace(filter.PaymentMethod) ? null : filter.PaymentMethod,
                filter.From,
                filter.To
            };

            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryAsync<Donation>(sql, parameters);
            }
        }

        public async Task<bool> HasDonationsAsync(int campaignId)
        {
            using (var connection = Context.CreateConnection())
            {
                var count = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM Donations WHERE CampaignId = @CampaignId", new { CampaignId = campaignId });
                return count > 0;
            }
        }
    }
}
