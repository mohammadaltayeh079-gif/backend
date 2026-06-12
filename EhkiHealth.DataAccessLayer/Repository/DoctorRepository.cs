using EhkiHealth.BusinessLayer.DTO.ChangePassword;
using EhkiHealth.BusinessLayer.DTO.Doctor;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connectionString;

        //public DoctorRepository(IConfiguration configuration)
        //{
        //    _connectionString =
        //        configuration.GetConnectionString("DefaultConnection")
        //        ?? throw new Exception("Connection string not found.");
        //}

        public DoctorRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Connection string not found.");

            Console.WriteLine("DB CONNECTION STRING = " + _connectionString);
        }
        public async Task<int> CreateAsync(CreateDoctorDTO dto)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
        INSERT INTO doctors
        (
            specialty,
            full_name_ar,
            full_name_en,
            email,
            phone_number,
            password_hash,
            study_place,
            request_id,
            account_status
        )
        VALUES
        (
            @Specialty,
            @FullNameAr,
            @FullNameEn,
            @Email,
            @PhoneNumber,
            @Password,
            @StudyPlace,
            @RequestId,
            'Active'
        );

        SELECT SCOPE_IDENTITY();
    ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Specialty",
                dto.Specialty);

            command.Parameters.AddWithValue(
                "@FullNameAr",
                dto.FullNameAr);

            command.Parameters.AddWithValue(
                "@FullNameEn",
                dto.FullNameEn);

            command.Parameters.AddWithValue(
                "@Email",
                dto.Email);

            command.Parameters.AddWithValue(
                "@PhoneNumber",
                dto.PhoneNumber);

            string hashedPassword =
                BCrypt.Net.BCrypt.HashPassword(dto.Password);

            command.Parameters.AddWithValue(
                "@Password",
                hashedPassword);

            command.Parameters.AddWithValue(
                "@StudyPlace",
                (object?)dto.StudyPlace ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@RequestId",
                dto.RequestId);

            await connection.OpenAsync();

            object? result =
                await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<DoctorDTO?> GetByIdAsync(int doctorId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
    SELECT
        doctor_id,
        specialty,
        full_name_ar,
        full_name_en,
        email,
        phone_number,
        account_status,
        profile_image,
        intro_video_path,
        years_of_experience,
        certificates
    FROM doctors
    WHERE doctor_id = @DoctorId
";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@DoctorId",
                doctorId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new DoctorDTO
                {
                    DoctorId =
                        Convert.ToInt32(reader["doctor_id"]),

                    Specialty =
                        reader["specialty"].ToString() ?? "",

                    FullNameAr =
                        reader["full_name_ar"].ToString() ?? "",

                    FullNameEn =
                        reader["full_name_en"].ToString() ?? "",

                    Email =
                        reader["email"].ToString() ?? "",

                    PhoneNumber =
                        reader["phone_number"].ToString() ?? "",

                    IsActive =
                        reader["account_status"].ToString() == "Active",
                    ProfileImage = reader["profile_image"] == DBNull.Value ? null
                    : reader["profile_image"].ToString(),

                    IntroVideoPath =
    reader["intro_video_path"] == DBNull.Value
        ? null
        : reader["intro_video_path"].ToString(),

                    YearsOfExperience =
    reader["years_of_experience"] == DBNull.Value
        ? 0
        : Convert.ToInt32(reader["years_of_experience"]),

                    Certificates =
    reader["certificates"] == DBNull.Value
        ? ""
        : reader["certificates"].ToString() ?? "",
                };
            }

            return null;
        }

        public async Task<DoctorDTO?> GetByEmailAsync(string email)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
                SELECT
                    doctor_id,
                    specialty,
                    full_name_ar,
                    full_name_en,
                    email,
                    phone_number,
                    account_status
                FROM doctors
                WHERE email = @Email
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Email",
                email);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new DoctorDTO
                {
                    DoctorId =
                        Convert.ToInt32(reader["doctor_id"]),

                    Specialty =
                        reader["specialty"].ToString() ?? "",

                    FullNameAr =
                        reader["full_name_ar"].ToString() ?? "",

                    FullNameEn =
                        reader["full_name_en"].ToString() ?? "",

                    Email =
                        reader["email"].ToString() ?? "",

                    PhoneNumber =
                        reader["phone_number"].ToString() ?? "",

                    IsActive =
                        reader["account_status"].ToString() == "Active"
                };
            }

            return null;
        }

        public async Task<IEnumerable<DoctorListDTO>> GetAllAsync()
        {
            List<DoctorListDTO> list = new();

            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
    SELECT 
        doctor_id,
        full_name_ar,
        specialty,
        profile_image,
        account_status
    FROM doctors
    WHERE account_status = 'Active'
    ORDER BY doctor_id DESC
";

            using SqlCommand command =
                new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new DoctorListDTO
                {
                    DoctorId =
                        Convert.ToInt32(reader["doctor_id"]),

                    FullNameAr =
                        reader["full_name_ar"].ToString() ?? "",

                    SpecialtyName =
                        reader["specialty"].ToString() ?? "",

                    IsActive =
                        reader["account_status"].ToString() == "Active",
                    ProfileImage =
    reader["profile_image"] == DBNull.Value
        ? null
        : reader["profile_image"].ToString(),

                });
            }

            return list;
        }

        public async Task<bool> UpdateAsync(UpdateDoctorDTO dto)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
                UPDATE doctors
                SET
                    full_name_ar = @FullNameAr,
                    full_name_en = @FullNameEn,
                    phone_number = @PhoneNumber,
                    account_status = @AccountStatus
                WHERE doctor_id = @DoctorId
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FullNameAr",
                dto.FullNameAr);

            command.Parameters.AddWithValue(
                "@FullNameEn",
                dto.FullNameEn);

            command.Parameters.AddWithValue(
                "@PhoneNumber",
                dto.PhoneNumber);

            command.Parameters.AddWithValue(
                "@AccountStatus",
                dto.IsActive ? "Active" : "Inactive");

            command.Parameters.AddWithValue(
                "@DoctorId",
                dto.DoctorId);

            await connection.OpenAsync();

            int rows =
                await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<bool> ExistsAsync(int doctorId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
                SELECT 1
                FROM doctors
                WHERE doctor_id = @DoctorId
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@DoctorId",
                doctorId);

            await connection.OpenAsync();

            object? result =
                await command.ExecuteScalarAsync();

            return result != null;
        }

        public async Task<DoctorDTO?> LoginAsync(DoctorLoginDTO dto)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
        SELECT
            doctor_id,
            specialty,
            full_name_ar,
            full_name_en,
            email,
            phone_number,
            password_hash,
            account_status
        FROM doctors
        WHERE email = @Email
    ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Email",
                dto.Email);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                string hashedPassword =
    reader["password_hash"].ToString() ?? "";

                System.Diagnostics.Debug.WriteLine("LOGIN EMAIL: " + dto.Email);
                System.Diagnostics.Debug.WriteLine("PASSWORD ENTERED: " + dto.Password);
                System.Diagnostics.Debug.WriteLine("HASH FROM DB: " + hashedPassword);

                bool isPasswordValid =
                    BCrypt.Net.BCrypt.Verify(
                        dto.Password,
                        hashedPassword
                    );

                System.Diagnostics.Debug.WriteLine("PASSWORD VALID: " + isPasswordValid);

                if (!isPasswordValid)
                    return null;

                return new DoctorDTO
                {
                    DoctorId =
                        Convert.ToInt32(reader["doctor_id"]),

                    Specialty =
                        reader["specialty"].ToString() ?? "",

                    FullNameAr =
                        reader["full_name_ar"].ToString() ?? "",

                    FullNameEn =
                        reader["full_name_en"].ToString() ?? "",

                    Email =
                        reader["email"].ToString() ?? "",

                    PhoneNumber =
                        reader["phone_number"].ToString() ?? "",

                    IsActive =
                        reader["account_status"].ToString() == "Active"
                };
            }

            return null;
        }

        public async Task<List<DoctorPatientDTO>> GetDoctorPatientsAsync(int doctorId)
        {
            var patients = new List<DoctorPatientDTO>();

            using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string query = @"
        SELECT DISTINCT
            p.patient_id AS PatientId,
            p.nickname AS PatientName,
            p.avatar AS Avatar,
            'Treatment Plan' AS ConnectionType,
            pr.title AS ItemTitle,
            s.subscribed_at AS CreatedAt
        FROM treatment_plan_subscriptions s
        INNER JOIN doctor_treatment_plan_requests pr
            ON s.plan_id = pr.plan_request_id
        INNER JOIN doctor_submission_requests dsr
            ON pr.request_id = dsr.request_id
        INNER JOIN patients p
            ON s.patient_id = p.patient_id
        WHERE dsr.doctor_id = @DoctorId

        UNION ALL

        SELECT DISTINCT
            p.patient_id AS PatientId,
            p.nickname AS PatientName,
            p.avatar AS Avatar,
            'Course' AS ConnectionType,
            c.title AS ItemTitle,
            e.enrolled_at AS CreatedAt
        FROM course_enrollments e
        INNER JOIN courses c
            ON e.course_id = c.course_id
        INNER JOIN patients p
            ON e.patient_id = p.patient_id
        WHERE c.doctor_id = @DoctorId

        ORDER BY CreatedAt DESC;
    ";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DoctorId", doctorId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(new DoctorPatientDTO
                {
                    PatientId = Convert.ToInt32(reader["PatientId"]),
                    PatientName = reader["PatientName"] == DBNull.Value
                        ? "مريض"
                        : reader["PatientName"].ToString() ?? "مريض",

                    Avatar = reader["Avatar"] == DBNull.Value
                        ? ""
                        : reader["Avatar"].ToString() ?? "",

                    ConnectionType = reader["ConnectionType"] == DBNull.Value
                        ? ""
                        : reader["ConnectionType"].ToString() ?? "",

                    ItemTitle = reader["ItemTitle"] == DBNull.Value
                        ? ""
                        : reader["ItemTitle"].ToString() ?? "",

                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return patients;
        }
        public async Task<List<DoctorPatientDTO>> GetDoctorCoursePatientsAsync(int doctorId)
        {
            var patients = new List<DoctorPatientDTO>();

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = @"
        SELECT
            p.patient_id AS PatientId,
            p.nickname AS PatientName,
            p.avatar AS Avatar,
            'Course' AS ConnectionType,
            dcr.title AS ItemTitle,
            ce.enrolled_at AS CreatedAt
        FROM course_enrollments ce
        INNER JOIN doctor_course_requests dcr
            ON ce.course_id = dcr.course_request_id
        INNER JOIN doctor_submission_requests dsr
            ON dcr.request_id = dsr.request_id
        INNER JOIN patients p
            ON ce.patient_id = p.patient_id
        WHERE dsr.doctor_id = @DoctorId
        ORDER BY ce.enrolled_at DESC;
    ";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(new DoctorPatientDTO
                {
                    PatientId = Convert.ToInt32(reader["PatientId"]),
                    PatientName = reader["PatientName"] == DBNull.Value ? "مريض" : reader["PatientName"].ToString() ?? "مريض",
                    Avatar = reader["Avatar"] == DBNull.Value ? "" : reader["Avatar"].ToString() ?? "",
                    ConnectionType = reader["ConnectionType"].ToString() ?? "Course",
                    ItemTitle = reader["ItemTitle"] == DBNull.Value ? "" : reader["ItemTitle"].ToString() ?? "",
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return patients;
        }

        public async Task<List<DoctorPatientDTO>> GetDoctorPlanPatientsAsync(int doctorId)
        {
            var patients = new List<DoctorPatientDTO>();

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = @"
        SELECT
            p.patient_id AS PatientId,
            p.nickname AS PatientName,
            p.avatar AS Avatar,
            'Treatment Plan' AS ConnectionType,
            tp.title AS ItemTitle,
            tps.subscribed_at AS CreatedAt
        FROM treatment_plan_subscriptions tps
        INNER JOIN treatment_plans tp
            ON tps.plan_id = tp.plan_id
        INNER JOIN patients p
            ON tps.patient_id = p.patient_id
        WHERE tp.doctor_id = @DoctorId
        ORDER BY tps.subscribed_at DESC;
    ";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(new DoctorPatientDTO
                {
                    PatientId = Convert.ToInt32(reader["PatientId"]),
                    PatientName = reader["PatientName"] == DBNull.Value ? "مريض" : reader["PatientName"].ToString() ?? "مريض",
                    Avatar = reader["Avatar"] == DBNull.Value ? "" : reader["Avatar"].ToString() ?? "",
                    ConnectionType = reader["ConnectionType"].ToString() ?? "Treatment Plan",
                    ItemTitle = reader["ItemTitle"] == DBNull.Value ? "" : reader["ItemTitle"].ToString() ?? "",
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return patients;
        }

        public async Task<List<DoctorPatientDTO>> GetDoctorSessionPatientsAsync(int doctorId)
        {
            var patients = new List<DoctorPatientDTO>();

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = @"
        SELECT
            p.patient_id AS PatientId,
            p.nickname AS PatientName,
            p.avatar AS Avatar,
            'Session' AS ConnectionType,
            s.session_type AS ItemTitle,
            s.created_at AS CreatedAt
        FROM sessions s
        INNER JOIN patients p
            ON s.patient_id = p.patient_id
        WHERE s.doctor_id = @DoctorId
        ORDER BY s.created_at DESC;
    ";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(new DoctorPatientDTO
                {
                    PatientId = Convert.ToInt32(reader["PatientId"]),
                    PatientName = reader["PatientName"] == DBNull.Value ? "مريض" : reader["PatientName"].ToString() ?? "مريض",
                    Avatar = reader["Avatar"] == DBNull.Value ? "" : reader["Avatar"].ToString() ?? "",
                    ConnectionType = reader["ConnectionType"].ToString() ?? "Session",
                    ItemTitle = reader["ItemTitle"] == DBNull.Value ? "" : reader["ItemTitle"].ToString() ?? "",
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return patients;
        }

        public async Task<bool> ChangePasswordAsync(int doctorId, ChangePasswordDTO dto)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string getPasswordQuery = @"
        SELECT password_hash
        FROM doctors
        WHERE doctor_id = @DoctorId
    ";

            using SqlCommand getCommand = new SqlCommand(getPasswordQuery, connection);
            getCommand.Parameters.AddWithValue("@DoctorId", doctorId);

            await connection.OpenAsync();

            object? result = await getCommand.ExecuteScalarAsync();

            if (result == null)
                return false;

            string currentHash = result.ToString() ?? "";

            bool isCurrentPasswordValid =
                BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, currentHash);

            if (!isCurrentPasswordValid)
                return false;

            string newHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            string updateQuery = @"
        UPDATE doctors
        SET password_hash = @NewHash
        WHERE doctor_id = @DoctorId
    ";

            using SqlCommand updateCommand = new SqlCommand(updateQuery, connection);

            updateCommand.Parameters.AddWithValue("@NewHash", newHash);
            updateCommand.Parameters.AddWithValue("@DoctorId", doctorId);

            int rows = await updateCommand.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }


}