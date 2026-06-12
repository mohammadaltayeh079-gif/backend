using Dapper;
using EhkiHealth.BusinessLayer.DTO.ChatRoom;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EhkiHealth.DataAccessLayer.Repository
{
    public class ChatRepository : IChatRepository
    {
        private readonly string _connectionString;

        public ChatRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // 🔹 إنشاء غرفة شات
        public async Task<int> CreateRoomAsync(CreateChatRoomDTO createChatRoomDTO)
        {
            using var conn = new SqlConnection(_connectionString);

            var checkSql = @"
    SELECT TOP 1 room_id
    FROM chat_rooms
    WHERE patient_id = @PatientId
      AND doctor_id = @DoctorId
      AND status = 'Active'
    ORDER BY created_at DESC;
    ";

            var existingRoomId = await conn.QueryFirstOrDefaultAsync<int?>(
                checkSql,
                createChatRoomDTO
            );

            if (existingRoomId.HasValue)
                return existingRoomId.Value;

            var insertSql = @"
    INSERT INTO chat_rooms (patient_id, doctor_id, status, created_at, last_message_at)
    VALUES (@PatientId, @DoctorId, 'Active', GETDATE(), GETDATE());

    SELECT CAST(SCOPE_IDENTITY() as int);
    ";

            return await conn.ExecuteScalarAsync<int>(
                insertSql,
                createChatRoomDTO
            );
        }

        // 🔹 إرسال رسالة
        public async Task<int> SendMessageAsync(SendMessageDTO sendMessageDTO)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            INSERT INTO chat_messages (room_id, sender_type, sender_id, message_text, sent_at, is_read)
            VALUES (@RoomId, @SenderType, @SenderId, @MessageText, GETDATE(), 0);

            UPDATE chat_rooms
            SET last_message_at = GETDATE()
            WHERE room_id = @RoomId;

            SELECT CAST(SCOPE_IDENTITY() as int);
            ";

            var messageId = await conn.ExecuteScalarAsync<int>(sql, sendMessageDTO);
            return messageId;
        }

        // 🔹 جلب الرسائل
        public async Task<IEnumerable<ChatMessageResponseDTO>> GetMessagesAsync(int roomId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT 
                message_id AS MessageId,
                sender_type AS SenderType,
                sender_id AS SenderId,
                message_text AS MessageText,
                sent_at AS SentAt,
                is_read AS IsRead
            FROM chat_messages
            WHERE room_id = @RoomId
            ORDER BY sent_at ASC
            ";

            var result = await conn.QueryAsync<ChatMessageResponseDTO>(
                sql,
                new { RoomId = roomId }
            );

            return result;
        }

        // 🔹 جلب غرف المستخدم
        public async Task<IEnumerable<ChatRoomResponseDTO>> GetUserRoomsAsync(int userId, string userType)
        {
            using var conn = new SqlConnection(_connectionString);

            string sql;

            if (userType == "Doctor")
            {
                sql = @"
        SELECT 
            cr.room_id AS RoomId,
            cr.patient_id AS PatientId,
            cr.doctor_id AS DoctorId,
            p.nickname AS PatientName,
            NULL AS DoctorName,
            NULL AS Specialty,
            cr.status AS Status,
            cr.last_message_at AS LastMessageAt
        FROM chat_rooms cr
        LEFT JOIN patients p ON cr.patient_id = p.patient_id
        WHERE cr.doctor_id = @UserId
        ORDER BY cr.last_message_at DESC;
        ";
            }
            else
            {
                sql = @"
        SELECT 
            cr.room_id AS RoomId,
            cr.patient_id AS PatientId,
            cr.doctor_id AS DoctorId,
            NULL AS PatientName,
            d.full_name_ar AS DoctorName,
            d.specialty AS Specialty,
            cr.status AS Status,
            cr.last_message_at AS LastMessageAt
        FROM chat_rooms cr
        LEFT JOIN doctors d ON cr.doctor_id = d.doctor_id
        WHERE cr.patient_id = @UserId
        ORDER BY cr.last_message_at DESC;
        ";
            }

            return await conn.QueryAsync<ChatRoomResponseDTO>(
                sql,
                new { UserId = userId }
            );
        }

        // 🔹 تعليم الرسائل كمقروءة
        public async Task<int> MarkMessagesAsReadAsync(int roomId, int userId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            UPDATE chat_messages
            SET is_read = 1
            WHERE room_id = @RoomId
            AND sender_id != @UserId
            AND is_read = 0
            ";

            var rows = await conn.ExecuteAsync(sql, new
            {
                RoomId = roomId,
                UserId = userId
            });

            return rows;
        }
        public async Task<ChatRoomNotifyDTO?> GetRoomNotifyDetailsAsync(int roomId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
    SELECT 
        cr.room_id AS RoomId,
        cr.patient_id AS PatientId,
        cr.doctor_id AS DoctorId,
        p.nickname AS PatientName,
        d.full_name_ar AS DoctorName
    FROM chat_rooms cr
    LEFT JOIN patients p ON cr.patient_id = p.patient_id
    LEFT JOIN doctors d ON cr.doctor_id = d.doctor_id
    WHERE cr.room_id = @RoomId
    ";

            return await conn.QueryFirstOrDefaultAsync<ChatRoomNotifyDTO>(
                sql,
                new { RoomId = roomId }
            );
        }
    }
}