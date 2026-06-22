using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using YemFabrikWeb.Models;

namespace YemFabrikWeb.Services
{
    public interface IYemFabrikRepository
    {
        Task<IReadOnlyList<AnbarRecord>> GetAnbarRecordsAsync(AnbarFilter filter);
        Task<AnbarSummary> GetAnbarSummaryAsync(AnbarFilter filter);
        Task<DateTime> GetMaxRecordDateAsync();
    }

    public sealed class YemFabrikRepository : IYemFabrikRepository
    {
        private readonly string _connectionString;

        public YemFabrikRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("YemFabrik")
                ?? throw new InvalidOperationException("Connection string 'YemFabrik' is missing.");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<DateTime> GetMaxRecordDateAsync()
        {
            using var db = CreateConnection();
            var maxDate = await db.ExecuteScalarAsync<DateTime?>("SELECT MAX(a14) FROM Anbar");
            return maxDate ?? DateTime.Today;
        }

        public async Task<IReadOnlyList<AnbarRecord>> GetAnbarRecordsAsync(AnbarFilter filter)
        {
            using var db = CreateConnection();

            var (sql, parameters) = BuildFilterQuery(
                @"SELECT 
                    ID as Id,
                    a1 as IlkCekiTarixi,
                    ISNULL(TRY_CAST(a2 AS DECIMAL(18,2)), 0) as Brutto,
                    a3 as IlkCekiVaxti,
                    ISNULL(TRY_CAST(a4 AS DECIMAL(18,2)), 0) as Tara,
                    ISNULL(TRY_CAST(a5 AS DECIMAL(18,2)), 0) as Netto,
                    a6 as MalinAdi,
                    a7 as IkinciCekiTarixi,
                    a8 as SaheSirket,
                    a9 as IkinciCekiVaxti,
                    a10 as MashinNomresi,
                    a11 as Operator1,
                    a12 as Operator2,
                    a13 as AnbarName,
                    a14 as Tarix,
                    a15 as Qeyd
                  FROM Anbar", 
                filter
            );

            sql += " ORDER BY a14 DESC";

            var records = await db.QueryAsync<AnbarRecord>(sql, parameters);
            return records.ToList().AsReadOnly();
        }

        public async Task<AnbarSummary> GetAnbarSummaryAsync(AnbarFilter filter)
        {
            using var db = CreateConnection();

            var (sql, parameters) = BuildFilterQuery(
                @"SELECT 
                    ISNULL(SUM(TRY_CAST(a2 AS DECIMAL(18,2))), 0) as TotalBrutto,
                    ISNULL(SUM(TRY_CAST(a4 AS DECIMAL(18,2))), 0) as TotalTara,
                    ISNULL(SUM(TRY_CAST(a5 AS DECIMAL(18,2))), 0) as TotalNetto,
                    COUNT(CASE WHEN a4 IS NULL OR a4 = 0 THEN 1 END) as ActiveWeighings
                  FROM Anbar", 
                filter
            );

            var summary = await db.QuerySingleOrDefaultAsync<AnbarSummary>(sql, parameters);
            return summary ?? new AnbarSummary();
        }

        private (string Sql, DynamicParameters Parameters) BuildFilterQuery(string selectClause, AnbarFilter filter)
        {
            var sql = selectClause;
            var conditions = new List<string>();
            var parameters = new DynamicParameters();

            // Date Range (a14 is Tarix)
            conditions.Add("CAST(a14 AS DATE) >= @StartDate");
            parameters.Add("StartDate", filter.StartDate, DbType.Date);

            conditions.Add("CAST(a14 AS DATE) <= @EndDate");
            parameters.Add("EndDate", filter.EndDate, DbType.Date);

            // Vehicle plate filter (a10)
            if (!string.IsNullOrWhiteSpace(filter.VehicleNumber))
            {
                conditions.Add("a10 LIKE @VehicleNumber");
                parameters.Add("VehicleNumber", $"%{filter.VehicleNumber.Trim()}%");
            }

            // Product name filter (a6)
            if (!string.IsNullOrWhiteSpace(filter.ProductName))
            {
                conditions.Add("a6 LIKE @ProductName");
                parameters.Add("ProductName", $"%{filter.ProductName.Trim()}%");
            }

            if (conditions.Any())
            {
                sql += " WHERE " + string.Join(" AND ", conditions);
            }

            return (sql, parameters);
        }
    }
}
