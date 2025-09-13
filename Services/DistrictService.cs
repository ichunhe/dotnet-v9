using Dapper;
using Npgsql;
using GisApi.Models;
using GisApi.Models.Base;

namespace GisApi.Services
{
    public class DistrictService
    {
        private readonly string _connectionString;

        public DistrictService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<ApiResponse<District>> GetDistrictByPoint(double longitude, double latitude)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            var query = @"
                SELECT id, name, deep, ext_path as ExtPath
                FROM admin_regions 
                WHERE boundary IS NOT NULL
                  AND deep = 2
                  AND ST_Contains(boundary, ST_SetSRID(ST_MakePoint(@Longitude, @Latitude), 4326))
                ORDER BY deep DESC
                LIMIT 1";

            // return await connection.QueryFirstOrDefaultAsync<District>(query, new { Longitude = longitude, Latitude = latitude });
            try
            {
                var district = await connection.QueryFirstOrDefaultAsync<District>(query, new { Longitude = longitude, Latitude = latitude });
                if (district == null)
                {
                    // _logger.LogWarning("No district found for coordinates ({Longitude}, {Latitude})", longitude, latitude);
                    return ApiResponse<District>.SuccessResponse(null, "");
                }
                // _logger.LogInformation("Found district: {District}", district.Name);
                return ApiResponse<District>.SuccessResponse(district, "");
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error executing query for coordinates ({Longitude}, {Latitude})", longitude, latitude);
                return ApiResponse<District>.ErrorResponse($"Database error: {ex.Message}", 500);
            }
        }
    }
}