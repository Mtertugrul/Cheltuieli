using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace CheltuieliApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RaportCategorieController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public RaportCategorieController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("TotalByDateRange")] 
        public async Task<IActionResult> GetTotalByCategorieDateRange(
            [FromQuery] int categorieId,
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            var result = new
            {
                categorieName = "",
                totalAmount = 0m
            };

            string query = @"
                SELECT cat.Denumire AS CategorieName, SUM(c.Suma) AS TotalAmount
                FROM Cheltuiala c
                LEFT JOIN Categorie cat ON c.CategorieId = cat.Id
                WHERE c.CategorieId = @categorieId
                  AND CAST(c.Data AS DATE) >= @startDate
                  AND CAST(c.Data AS DATE) <= @endDate
                GROUP BY cat.Denumire";

            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@categorieId", categorieId);
                cmd.Parameters.AddWithValue("@startDate", startDate.Date);
                cmd.Parameters.AddWithValue("@endDate", endDate.Date);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        result = new
                        {
                            categorieName = reader["CategorieName"].ToString(),
                            totalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount"))
                        };
                    }
                }
            }

            return Ok(result);
        }
    }
}
