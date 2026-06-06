using EhkiHealth.BusinessLayer.DTO.Specialty;
using EhkiHealth.BusinessLayer.Interfaces;
//using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;


namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class SpecialtyRepository : ISpecialtyRepository
    {
        private readonly string _connectionString;

        public SpecialtyRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<SpecialtyDTO>> GetAllAsync()
        {
            List<SpecialtyDTO> specialties = new List<SpecialtyDTO>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT specialty_id, specialty_name_ar
                    FROM specialties
                ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            SpecialtyDTO specialty = new SpecialtyDTO
                            {
                                SpecialtyId = Convert.ToInt32(reader["specialty_id"]),
                                SpecialtyName = reader["specialty_name_ar"].ToString()
                            };

                            specialties.Add(specialty);
                        }
                    }
                }
            }

            return specialties;
        }

        public async Task<SpecialtyDTO?> GetByIdAsync(int specialtyId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT specialty_id, specialty_name_ar
                    FROM specialties
                    WHERE specialty_id = @SpecialtyId
                ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SpecialtyId", specialtyId);

                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new SpecialtyDTO
                            {
                                SpecialtyId = Convert.ToInt32(reader["specialty_id"]),
                                SpecialtyName = reader["specialty_name_ar"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}