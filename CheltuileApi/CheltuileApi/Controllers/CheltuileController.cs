using CheltuieliApi.Models;
using CheltuileApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CheltuieliApi.Controllers
{
    [ApiController]
    [Route("api/cheltuieli")]
    public class CheltuieliController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheltuieliController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cheltuieli = new List<CheltuialaResponse>();

            using var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();

            var query = @"
                SELECT c.Id, c.Denumire, c.Suma, c.Data, c.Descriere, c.CategorieId, cat.Denumire AS CategorieNume
                FROM Cheltuiala c
                JOIN Categorie cat ON c.CategorieId = cat.Id";

            using var cmd = new SqlCommand(query, con);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                cheltuieli.Add(new CheltuialaResponse
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Denumire = reader["Denumire"].ToString(),
                    Suma = (decimal)reader["Suma"],
                    Data = reader["Data"] == DBNull.Value ? null : Convert.ToDateTime(reader["Data"]),
                    Descriere = reader["Descriere"].ToString(),
                    CategorieId = Convert.ToInt32(reader["CategorieId"]),
                    CategorieNume = reader["CategorieNume"].ToString()
                });
            }

            return Ok(cheltuieli);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var query = @"SELECT c.Id, c.Denumire, c.Suma, c.Data, c.Descriere, c.CategorieId,
                         cat.Denumire AS CategorieNume
                  FROM Cheltuiala c
                  JOIN Categorie cat ON c.CategorieId = cat.Id
                  WHERE c.Id = @id";

            using var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();

            using var cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var cheltuiala = new CheltuialaResponse
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Denumire = reader["Denumire"].ToString(),
                    Suma = (decimal)reader["Suma"],
                    Data = reader["Data"] == DBNull.Value ? null : Convert.ToDateTime(reader["Data"]),
                    Descriere = reader["Descriere"].ToString(),
                    CategorieId = Convert.ToInt32(reader["CategorieId"]),
                    CategorieNume = reader["CategorieNume"]?.ToString() ?? ""
                };

                return Ok(cheltuiala); 
            }

            return NotFound("Kayıt bulunamadı.");
        }




        // CREATE
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] InsertCheltuialaRequest c)
        {
            if (c == null) return BadRequest("Date invalide!");

            using var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();

            var checkCategorie = new SqlCommand("SELECT COUNT(1) FROM Categorie WHERE Id = @CategorieId", con);
            checkCategorie.Parameters.AddWithValue("@CategorieId", c.CategorieId);
            var exista = (int)await checkCategorie.ExecuteScalarAsync();

            if (exista == 0)
                return BadRequest("CategorieId invalid!");

            var query = @"INSERT INTO Cheltuiala (CategorieId, Denumire, Suma, Data, Descriere)
                          VALUES (@CategorieId, @Denumire, @Suma, @Data, @Descriere)";
            using var cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CategorieId", c.CategorieId);
            cmd.Parameters.AddWithValue("@Denumire", string.IsNullOrEmpty(c.Denumire) ? "" : c.Denumire);
            cmd.Parameters.AddWithValue("@Suma", c.Suma);
            cmd.Parameters.AddWithValue("@Data", c.Data == default ? DateTime.Now : c.Data);
            cmd.Parameters.AddWithValue("@Descriere", string.IsNullOrEmpty(c.Descriere) ? "" : c.Descriere);

            await cmd.ExecuteNonQueryAsync();
            return Ok("Cheltuiala a fost adaugata!");
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UpdateCheltuialaRequest c)
        {
            if (id != c.Id)
                return BadRequest("Id-ul nu se potriveste.");

            using var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();

            var query = @"UPDATE Cheltuiala SET 
                            Denumire = @Denumire,
                            Suma = @Suma,
                            Data = @Data,
                            Descriere = @Descriere,
                            CategorieId = @CategorieId
                          WHERE Id = @Id";

            using var cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Denumire", string.IsNullOrEmpty(c.Denumire) ? "" : c.Denumire);
            cmd.Parameters.AddWithValue("@Suma", c.Suma);
            cmd.Parameters.AddWithValue("@Data", c.Data);
            cmd.Parameters.AddWithValue("@Descriere", string.IsNullOrEmpty(c.Descriere) ? "" : c.Descriere);
            cmd.Parameters.AddWithValue("@CategorieId", c.CategorieId);

            var result = await cmd.ExecuteNonQueryAsync();

            if (result == 0)
                return NotFound("Cheltuiala nu a fost gasita.");

            return Ok("Actualizare reusita");
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            using var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();

            var query = "DELETE FROM Cheltuiala WHERE Id = @Id";
            using var cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            var result = await cmd.ExecuteNonQueryAsync();

            if (result == 0)
                return NotFound("Cheltuiala nu a fost gasita.");

            return Ok("Cheltuiala a fost stearsa.");
        }
    }
}
