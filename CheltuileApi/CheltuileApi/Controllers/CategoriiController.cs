using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CheltuieliApi.Models;

namespace CheltuieliApi.Controllers
{
    [ApiController]
    [Route("api/categorii")]
    public class CategoriiController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CategoriiController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategorii()
        {
            var categorii = new List<Categorie>();
            using var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();

            var query = "SELECT Id, Denumire FROM Categorie";
            using var cmd = new SqlCommand(query, con);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                categorii.Add(new Categorie
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Denumire = reader["Denumire"].ToString()
                });
            }

            return Ok(categorii);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategorie([FromBody] Categorie categorie)
        {
            using var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();

            var query = "INSERT INTO Categorie (Denumire) VALUES (@Denumire)";
            using var cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Denumire", categorie.Denumire);

            var result = await cmd.ExecuteNonQueryAsync();
            if (result > 0)
                return Ok(new { message = "Categorie adaugata cu succes." });

            return BadRequest("Eroare la salvare.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategorie(int id)
        {
            using var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();

            var cmd = new SqlCommand("DELETE FROM Categorie WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", id);

            var result = await cmd.ExecuteNonQueryAsync();
            if (result > 0)
                return Ok(new { mesaj = "Stergere cu succes." });

            return NotFound();
        }

    }
}


