using EhkiHealth.BusinessLayer.DTO.Notification;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly string _connectionString;

        public NotificationRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<int> CreateAsync(CreateNotificationDTO dto)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            INSERT INTO notifications
            (user_id, user_type, notification_type, title, message, is_read, created_at)
            VALUES
            (@UserId, @UserType, @NotificationType, @Title, @Message, 0, GETDATE());

            SELECT SCOPE_IDENTITY();
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", dto.UserId);
                    command.Parameters.AddWithValue("@UserType", dto.UserType);
                    command.Parameters.AddWithValue("@NotificationType", dto.NotificationType);
                    command.Parameters.AddWithValue("@Title", dto.Title);
                    command.Parameters.AddWithValue("@Message", dto.Message);


                    await connection.OpenAsync();

                    var result = await command.ExecuteScalarAsync();

                    return Convert.ToInt32(result);
                }
            }
        }




        public async Task<IEnumerable<NotificationDTO>> GetByUserAsync(string userId, string userType)
        {
            List<NotificationDTO> list = new();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT notification_id, user_id, user_type, notification_type, title, message, is_read, created_at
            FROM notifications
            WHERE user_id = @UserId AND user_type = @UserType
            ORDER BY created_at DESC
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@UserType", userType);

                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            list.Add(new NotificationDTO
                            {
                                NotificationId = Convert.ToInt32(reader["notification_id"]),
                                UserId = reader["user_id"].ToString(),
                                UserType = reader["user_type"].ToString(),
                                Title = reader["title"].ToString(),
                                Message = reader["message"].ToString(),
                                IsRead = Convert.ToBoolean(reader["is_read"]),
                                CreatedAt = Convert.ToDateTime(reader["created_at"]),
                                NotificationType = reader["notification_type"].ToString() ?? "",
                            });
                        }
                    }
                }
            }

            return list;
        }




        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            UPDATE notifications
            SET is_read = 1
            WHERE notification_id = @NotificationId
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NotificationId", notificationId);

                    await connection.OpenAsync();

                    int rows = await command.ExecuteNonQueryAsync();

                    return rows > 0;
                }
            }
        }



        public async Task<bool> MarkAllAsReadAsync(string userId, string userType)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            UPDATE notifications
            SET is_read = 1
            WHERE user_id = @UserId AND user_type = @UserType
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@UserType", userType);

                    await connection.OpenAsync();

                    int rows = await command.ExecuteNonQueryAsync();

                    return rows > 0;
                }
            }
        }




        public async Task<bool> DeleteAsync(int notificationId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            DELETE FROM notifications
            WHERE notification_id = @NotificationId
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NotificationId", notificationId);

                    await connection.OpenAsync();

                    int rows = await command.ExecuteNonQueryAsync();

                    return rows > 0;
                }
            }
        }



    }
}