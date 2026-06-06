using EhkiHealth.BusinessLayer.DTO.Doctor;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class DoctorRegistrationRequestRepository : IDoctorRegistrationRequestRepository
    {
        private readonly string _connectionString;

        public DoctorRegistrationRequestRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("DefaultConnection is missing.");
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT COUNT(*)
                FROM
                (
                    SELECT email
                    FROM doctors
                    WHERE LOWER(email) = LOWER(@Email)

                    UNION ALL

                    SELECT email
                    FROM doctor_registration_requests
                    WHERE LOWER(email) = LOWER(@Email)
                      AND request_status IN ('Pending', 'Approved')
                ) AS ExistingEmails
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);

            await connection.OpenAsync();

            int count = Convert.ToInt32(await command.ExecuteScalarAsync());

            return count > 0;
        }

        public async Task<(int RequestId, string VerificationCode)> CreateRequestAsync(
            CreateDoctorRegistrationRequestDTO dto,
            string? profileImagePath)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string verificationCode =
                new Random().Next(100000, 999999).ToString();

            Console.WriteLine("VERIFICATION CODE: " + verificationCode);
            System.Diagnostics.Debug.WriteLine("VERIFICATION CODE: " + verificationCode);

            string query = @"
        INSERT INTO doctor_registration_requests
        (
            specialty,
            study_place,
            full_name_ar,
            full_name_en,
            national_id,
            email,
            phone_number,
            password_hash,
            profile_image,
            years_of_experience,
            certificates,
            request_status,
            created_at,
            email_verification_code,
            email_verification_expires_at,
            is_email_verified
        )
        VALUES
        (
            @Specialty,
            @StudyPlace,
            @FullNameAr,
            @FullNameEn,
            @NationalId,
            @Email,
            @PhoneNumber,
            @Password,
            @ProfileImage,
            @YearsOfExperience,
            @Certificates,
            'EmailVerificationPending',
            GETDATE(),
            @VerificationCode,
            DATEADD(MINUTE, 10, GETDATE()),
            0
        );

        SELECT SCOPE_IDENTITY();
    ";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Specialty", dto.Specialty);
            command.Parameters.AddWithValue("@StudyPlace", dto.StudyPlace);
            command.Parameters.AddWithValue("@FullNameAr", dto.FullNameAr);
            command.Parameters.AddWithValue("@FullNameEn", dto.FullNameEn);
            command.Parameters.AddWithValue("@NationalId", dto.NationalId);
            command.Parameters.AddWithValue("@Email", dto.Email.Trim().ToLower());
            command.Parameters.AddWithValue("@PhoneNumber", dto.PhoneNumber);

            string hashedPassword =
                BCrypt.Net.BCrypt.HashPassword(dto.Password);

            command.Parameters.AddWithValue("@Password", hashedPassword);

            command.Parameters.AddWithValue(
                "@ProfileImage",
                (object?)profileImagePath ?? DBNull.Value
            );

            command.Parameters.AddWithValue(
                "@YearsOfExperience",
                dto.YearsOfExperience
            );

            command.Parameters.AddWithValue(
                "@Certificates",
                string.IsNullOrWhiteSpace(dto.Certificates)
                    ? DBNull.Value
                    : dto.Certificates
            );

            command.Parameters.AddWithValue(
                "@VerificationCode",
                verificationCode
            );

            await connection.OpenAsync();

            object? result = await command.ExecuteScalarAsync();

            int requestId = Convert.ToInt32(result);

            return (requestId, verificationCode);
        }

        public async Task<bool> AddRequestFilesAsync(
            int requestId,
            List<CreateDoctorRequestFileDTO> files)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            foreach (var file in files)
            {
                string query = @"
                    INSERT INTO doctor_request_files
                    (
                        request_id,
                        file_name,
                        file_path,
                        file_type,
                        file_format
                    )
                    VALUES
                    (
                        @RequestId,
                        @FileName,
                        @FilePath,
                        @FileType,
                        @FileFormat
                    )
                ";

                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@RequestId", requestId);
                command.Parameters.AddWithValue("@FileName", file.FileName);
                command.Parameters.AddWithValue("@FilePath", file.FilePath);
                command.Parameters.AddWithValue("@FileType", file.FileType);
                command.Parameters.AddWithValue(
                    "@FileFormat",
                    Path.GetExtension(file.FileName)
                );

                await command.ExecuteNonQueryAsync();
            }

            return true;
        }

        public async Task<IEnumerable<DoctorRegistrationRequestListDTO>> GetPendingRequestsAsync()
        {
            List<DoctorRegistrationRequestListDTO> list = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    request_id,
                    full_name_ar,
                    full_name_en,
                    email,
                    specialty,
                    request_status,
                    created_at
                FROM doctor_registration_requests
                WHERE request_status = 'Pending'
                AND is_email_verified = 1
                ORDER BY created_at DESC
            ";

            using SqlCommand command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new DoctorRegistrationRequestListDTO
                {
                    RequestId = Convert.ToInt32(reader["request_id"]),
                    FullNameAr = reader["full_name_ar"].ToString() ?? "",
                    FullNameEn = reader["full_name_en"].ToString() ?? "",
                    Email = reader["email"].ToString() ?? "",
                    SpecialtyName = reader["specialty"].ToString() ?? "",
                    Status = reader["request_status"].ToString() ?? "",
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return list;
        }

        public async Task<IEnumerable<DoctorRegistrationRequestListDTO>> GetByStatusAsync(string status)
        {
            List<DoctorRegistrationRequestListDTO> list = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    request_id,
                    full_name_ar,
                    full_name_en,
                    email,
                    specialty,
                    request_status,
                    created_at
                FROM doctor_registration_requests
                WHERE request_status = @Status
                ORDER BY created_at DESC
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Status", status);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new DoctorRegistrationRequestListDTO
                {
                    RequestId = Convert.ToInt32(reader["request_id"]),
                    FullNameAr = reader["full_name_ar"].ToString() ?? "",
                    FullNameEn = reader["full_name_en"].ToString() ?? "",
                    Email = reader["email"].ToString() ?? "",
                    SpecialtyName = reader["specialty"].ToString() ?? "",
                    Status = reader["request_status"].ToString() ?? "",
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return list;
        }

        public async Task<DoctorRegistrationRequestDetailsDTO?> GetByIdAsync(int requestId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    request_id,
                    specialty,
                    full_name_ar,
                    full_name_en,
                    email,
                    phone_number,
                    national_id,
                    study_place,
                    profile_image,
                    request_status,
                    password_hash,
                    years_of_experience,
                    certificates,
                    created_at
                FROM doctor_registration_requests
                WHERE request_id = @RequestId
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RequestId", requestId);

            await connection.OpenAsync();

            DoctorRegistrationRequestDetailsDTO? dto = null;

            using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    dto = new DoctorRegistrationRequestDetailsDTO
                    {
                        RequestId = Convert.ToInt32(reader["request_id"]),
                        Specialty = reader["specialty"].ToString() ?? "",
                        SpecialtyName = reader["specialty"].ToString() ?? "",
                        FullNameAr = reader["full_name_ar"].ToString() ?? "",
                        FullNameEn = reader["full_name_en"].ToString() ?? "",
                        Email = reader["email"].ToString() ?? "",
                        PhoneNumber = reader["phone_number"].ToString() ?? "",
                        NationalId = reader["national_id"].ToString() ?? "",
                        StudyPlace = reader["study_place"].ToString() ?? "",
                        Status = reader["request_status"].ToString() ?? "",
                        Password = reader["password_hash"].ToString() ?? "",
                        YearsOfExperience =
                            reader["years_of_experience"] == DBNull.Value
                                ? null
                                : Convert.ToInt32(reader["years_of_experience"]),
                        Certificates =
                            reader["certificates"] == DBNull.Value
                                ? ""
                                : reader["certificates"].ToString() ?? "",
                        CreatedAt = Convert.ToDateTime(reader["created_at"]),
                        ProfileImage =
                            reader["profile_image"] == DBNull.Value
                                ? null
                                : reader["profile_image"].ToString(),
                        Files = new List<DoctorRequestFileDTO>()
                    };
                }
            }

            if (dto == null)
                return null;

            string filesQuery = @"
                SELECT 
                    file_name,
                    file_path,
                    file_type
                FROM doctor_request_files
                WHERE request_id = @RequestId
            ";

            using SqlCommand filesCommand = new SqlCommand(filesQuery, connection);
            filesCommand.Parameters.AddWithValue("@RequestId", requestId);

            using SqlDataReader filesReader = await filesCommand.ExecuteReaderAsync();

            while (await filesReader.ReadAsync())
            {
                dto.Files.Add(new DoctorRequestFileDTO
                {
                    FileName = filesReader["file_name"].ToString() ?? "",
                    FilePath = filesReader["file_path"].ToString() ?? "",
                    FileType = filesReader["file_type"].ToString() ?? ""
                });
            }

            return dto;
        }

        public async Task<bool> ApproveRequestAsync(int requestId, int adminId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            using SqlTransaction transaction =
                (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                string getRequestQuery = @"
                    SELECT
                        specialty,
                        study_place,
                        full_name_ar,
                        full_name_en,
                        national_id,
                        email,
                        phone_number,
                        password_hash,
                        profile_image,
                        years_of_experience,
                        certificates
                    FROM doctor_registration_requests
                    WHERE request_id = @RequestId
                      AND request_status = 'Pending'
                ";

                using SqlCommand getCommand =
                    new SqlCommand(getRequestQuery, connection, transaction);

                getCommand.Parameters.AddWithValue("@RequestId", requestId);

                using SqlDataReader reader = await getCommand.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    await reader.CloseAsync();
                    await transaction.RollbackAsync();
                    return false;
                }

                string specialty = reader["specialty"].ToString() ?? "";
                string studyPlace = reader["study_place"].ToString() ?? "";
                string fullNameAr = reader["full_name_ar"].ToString() ?? "";
                string fullNameEn = reader["full_name_en"].ToString() ?? "";
                string nationalId = reader["national_id"].ToString() ?? "";
                string email = reader["email"].ToString() ?? "";
                string phoneNumber = reader["phone_number"].ToString() ?? "";
                string passwordHash = reader["password_hash"].ToString() ?? "";

                string? profileImage =
                    reader["profile_image"] == DBNull.Value
                        ? null
                        : reader["profile_image"].ToString();

                int? yearsOfExperience =
                    reader["years_of_experience"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["years_of_experience"]);

                string certificates =
                    reader["certificates"] == DBNull.Value
                        ? ""
                        : reader["certificates"].ToString() ?? "";

                await reader.CloseAsync();

                string insertDoctorQuery = @"
                    INSERT INTO doctors
                    (
                        request_id,
                        full_name_ar,
                        full_name_en,
                        email,
                        phone_number,
                        password_hash,
                        account_status,
                        specialty,
                        study_place,
                        profile_image,
                        years_of_experience,
                        certificates,
                        created_at
                    )
                    VALUES
                    (
                        @RequestId,
                        @FullNameAr,
                        @FullNameEn,
                        @Email,
                        @PhoneNumber,
                        @PasswordHash,
                        'Active',
                        @Specialty,
                        @StudyPlace,
                        @ProfileImage,
                        @YearsOfExperience,
                        @Certificates,
                        GETDATE()
                    )
                ";

                using SqlCommand insertCommand =
                    new SqlCommand(insertDoctorQuery, connection, transaction);

                insertCommand.Parameters.AddWithValue("@RequestId", requestId);
                insertCommand.Parameters.AddWithValue("@FullNameAr", fullNameAr);
                insertCommand.Parameters.AddWithValue("@FullNameEn", fullNameEn);
                insertCommand.Parameters.AddWithValue("@Email", email);
                insertCommand.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                insertCommand.Parameters.AddWithValue("@PasswordHash", passwordHash);
                insertCommand.Parameters.AddWithValue("@Specialty", specialty);
                insertCommand.Parameters.AddWithValue("@StudyPlace", studyPlace);

                insertCommand.Parameters.AddWithValue(
                    "@ProfileImage",
                    (object?)profileImage ?? DBNull.Value
                );

                insertCommand.Parameters.AddWithValue(
                    "@YearsOfExperience",
                    (object?)yearsOfExperience ?? DBNull.Value
                );

                insertCommand.Parameters.AddWithValue(
                    "@Certificates",
                    string.IsNullOrWhiteSpace(certificates)
                        ? DBNull.Value
                        : certificates
                );

                await insertCommand.ExecuteNonQueryAsync();

                string updateRequestQuery = @"
                    UPDATE doctor_registration_requests
                    SET request_status = 'Approved'
                    WHERE request_id = @RequestId
                ";

                using SqlCommand updateCommand =
                    new SqlCommand(updateRequestQuery, connection, transaction);

                updateCommand.Parameters.AddWithValue("@RequestId", requestId);

                await updateCommand.ExecuteNonQueryAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> RejectRequestAsync(
            int requestId,
            int adminId,
            string reason)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                UPDATE doctor_registration_requests
                SET request_status = 'Rejected'
                WHERE request_id = @RequestId
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RequestId", requestId);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<bool> VerifyEmailCodeAsync(string email, string code)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
        UPDATE doctor_registration_requests
        SET
            is_email_verified = 1,
            request_status = 'Pending',
            email_verification_code = NULL,
            email_verification_expires_at = NULL
        WHERE LOWER(email) = LOWER(@Email)
          AND email_verification_code = @Code
          AND is_email_verified = 0
          AND request_status = 'EmailVerificationPending'
          AND email_verification_expires_at > GETDATE()
    ";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", email.Trim().ToLower());
            command.Parameters.AddWithValue("@Code", code.Trim());

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }
}