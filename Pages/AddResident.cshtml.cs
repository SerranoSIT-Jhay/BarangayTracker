using GymTracker.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace GymTracker.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public List<Gym> CustomerList = new List<Gym>();
        string connectionString = "server=localhost;port=1108;database=GymDB;user=root;password=;";
        public void OnGet()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM customers";
                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Gym customer = new Gym();
                            Id = reader.GetInt32("id");
                            FullName = reader.GetString("PurokAddress");
                            ContactNumber = reader.GetString("ContactNumber");
                            Phone = reader.GetString("DateRegistered");

                        }
                    }
                }
            }
        }
    }