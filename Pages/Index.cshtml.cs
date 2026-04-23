

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using BarangayService.Models;

namespace BarangayService.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public index

        public List<BarangayService> Residents { get; set; } = new List<Resident>();

        private string connectionString = "server=localhost;database=BarangayDB;uid=root;pwd=;";

        public IndexModel(ILogger<IndexModel> logger)
        {
            this.logger = logger;
        }

   
        public void OnGet()
        {
            Residents.Clear();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "select * from residents";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Residents.Add(new Resident
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Name = reader["name"].ToString(),
                                PurokAddress = reader["purok_address"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError("Error loading residents: " + ex.Message);
            }
        }

    
        public IActionResult OnPostDelete(int id)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "delete from residents where id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                logger.LogError("Error deleting resident: " + ex.Message);
            }

            return RedirectToPage();
        }
    }
}