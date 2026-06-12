using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using EhkiHealth.BusinessLayer.DTO.DoctorSubmissionRequest;
using EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest;
using EhkiHealth.DataAccessLayer.Interfaces;

namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class DoctorTreatmentPlanRequestRepository : IDoctorTreatmentPlanRequestRepository
    {
        private readonly string _connectionString;
        private readonly IDoctorSubmissionRequestRepository _submissionRepository;

        public DoctorTreatmentPlanRequestRepository(
            IConfiguration configuration,
            IDoctorSubmissionRequestRepository submissionRepository)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("DefaultConnection is missing.");

            _submissionRepository = submissionRepository;
        }
        public async Task<int> CreateTreatmentPlanRequestAsync(CreateDoctorTreatmentPlanRequestDTO dto)
        {
            int requestId = await _submissionRepository.CreateSubmissionRequestAsync(
                new CreateDoctorSubmissionRequestDTO
                {
                    DoctorId = dto.DoctorId,
                    RequestType = "treatment_plan"
                });

            using SqlConnection connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            SqlTransaction transaction =
                (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                string planQuery = @"
                    INSERT INTO doctor_treatment_plan_requests
                    (
                        request_id,
                        title,
                        description,
                        image_path,
                        goals_text,
                        price,
                        created_at,
                        doctor_agreement_accepted,
                        doctor_agreement_text,
                        doctor_agreement_accepted_at
                    )
                    VALUES
                    (
                        @RequestId,
                        @Title,
                        @Description,
                        @ImagePath,
                        @GoalsText,
                        @Price,
                        GETDATE(),
                        @DoctorAgreementAccepted,
                        @DoctorAgreementText,
                        GETDATE()
                    );

                    SELECT SCOPE_IDENTITY();
                ";

                using SqlCommand planCommand =
                    new SqlCommand(planQuery, connection, transaction);

                planCommand.Parameters.AddWithValue("@RequestId", requestId);
                planCommand.Parameters.AddWithValue("@Title", dto.Title);
                planCommand.Parameters.AddWithValue("@Description", (object?)dto.Description ?? DBNull.Value);
                planCommand.Parameters.AddWithValue("@ImagePath", (object?)dto.ImagePath ?? DBNull.Value);
                planCommand.Parameters.AddWithValue("@GoalsText", (object?)dto.GoalsText ?? DBNull.Value);
                planCommand.Parameters.AddWithValue("@Price", (object?)dto.Price ?? DBNull.Value);
                planCommand.Parameters.AddWithValue("@DoctorAgreementAccepted", dto.DoctorAgreementAccepted);
                planCommand.Parameters.AddWithValue("@DoctorAgreementText", (object?)dto.DoctorAgreementText ?? DBNull.Value);

                object? planResult = await planCommand.ExecuteScalarAsync();
                int planRequestId = Convert.ToInt32(planResult);

                foreach (var stage in dto.Stages)
                {
                    string stageQuery = @"
                        INSERT INTO doctor_treatment_plan_request_stages
                        (
                            plan_request_id,
                            stage_number,
                            stage_title,
                            stage_description,
                            individual_sessions_count,
                            
                            activities_count,
                            videos_count,
                            is_unlocked_by_default
                        )
                        VALUES
                        (
                            @PlanRequestId,
                            @StageNumber,
                            @StageTitle,
                            @StageDescription,
                            @IndividualSessionsCount,
                            
                            @ActivitiesCount,
                            @VideosCount,
                            @IsUnlockedByDefault
                        );

                        SELECT SCOPE_IDENTITY();
                    ";

                    using SqlCommand stageCommand =
                        new SqlCommand(stageQuery, connection, transaction);

                    stageCommand.Parameters.AddWithValue("@PlanRequestId", planRequestId);
                    stageCommand.Parameters.AddWithValue("@StageNumber", stage.StageNumber);
                    stageCommand.Parameters.AddWithValue("@StageTitle", (object?)stage.StageTitle ?? DBNull.Value);
                    stageCommand.Parameters.AddWithValue("@StageDescription", (object?)stage.ExpectedGoal ?? DBNull.Value);
                    stageCommand.Parameters.AddWithValue("@IndividualSessionsCount", stage.IndividualSessionsCount);
                    
                    stageCommand.Parameters.AddWithValue("@ActivitiesCount", stage.ActivitiesCount);
                    stageCommand.Parameters.AddWithValue("@VideosCount", stage.VideosCount);
                    stageCommand.Parameters.AddWithValue("@IsUnlockedByDefault", stage.StageNumber == 1);

                    object? stageResult = await stageCommand.ExecuteScalarAsync();
                    int stageId = Convert.ToInt32(stageResult);

                    await InsertItems(connection, transaction, stageId, "individual_session", stage.IndividualSessions, stage.StageNumber == 1);
                    
                    await InsertItems(connection, transaction, stageId, "video", stage.Videos, stage.StageNumber == 1);
                    await InsertItems(connection, transaction, stageId, "activity", stage.Activities, stage.StageNumber == 1);
                }

                await transaction.CommitAsync();
                return planRequestId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<DoctorTreatmentPlanRequestDTO?> GetByIdAsync(int planRequestId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
    SELECT 
        pr.plan_request_id,
        pr.request_id,
        pr.title,
        pr.description,
        pr.image_path,
        pr.goals_text,
        pr.price,
        pr.created_at,
        pr.doctor_agreement_accepted,
        pr.doctor_agreement_text,
        pr.doctor_agreement_accepted_at,

        sr.status,
        sr.doctor_id,

        d.full_name_ar AS doctor_name,
        d.specialty AS doctor_specialty,
        d.profile_image AS doctor_profile_image

    FROM doctor_treatment_plan_requests pr

    INNER JOIN doctor_submission_requests sr
        ON pr.request_id = sr.request_id

    INNER JOIN doctors d
        ON sr.doctor_id = d.doctor_id

    WHERE pr.plan_request_id = @PlanRequestId
";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PlanRequestId", planRequestId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var plan = MapTreatmentPlan(reader);

            await reader.CloseAsync();

            plan.Stages = await GetStagesByPlanRequestIdAsync(planRequestId);

            return plan;
        }

        public async Task<List<DoctorTreatmentPlanRequestDTO>> GetAllAsync()
        {
            List<DoctorTreatmentPlanRequestDTO> plans = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
    SELECT 
        pr.plan_request_id,
        pr.request_id,
        pr.title,
        pr.description,
        pr.image_path,
        pr.goals_text,
        pr.price,
        pr.created_at,
        pr.doctor_agreement_accepted,
        pr.doctor_agreement_text,
        pr.doctor_agreement_accepted_at,

        sr.status,
        sr.doctor_id,

        d.full_name_ar AS doctor_name,
        d.specialty AS doctor_specialty,
        d.profile_image AS doctor_profile_image

    FROM doctor_treatment_plan_requests pr

    INNER JOIN doctor_submission_requests sr
        ON pr.request_id = sr.request_id

    INNER JOIN doctors d
        ON sr.doctor_id = d.doctor_id

    ORDER BY pr.created_at DESC
";

            using SqlCommand command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                plans.Add(MapTreatmentPlan(reader));
            }

            await reader.CloseAsync();

            foreach (var plan in plans)
            {
                plan.Stages = await GetStagesByPlanRequestIdAsync(plan.PlanRequestId);
            }

            return plans;
        }

        public async Task<List<DoctorTreatmentPlanRequestDTO>> GetByDoctorIdAsync(int doctorId)
        {
            List<DoctorTreatmentPlanRequestDTO> plans = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
    SELECT 
        pr.plan_request_id,
        pr.request_id,
        pr.title,
        pr.description,
        pr.image_path,
        pr.goals_text,
        pr.price,
        pr.created_at,
        pr.doctor_agreement_accepted,
        pr.doctor_agreement_text,
        pr.doctor_agreement_accepted_at,

        sr.status,
        sr.doctor_id,

        d.full_name_ar AS doctor_name,
        d.specialty AS doctor_specialty,
        d.profile_image AS doctor_profile_image

    FROM doctor_treatment_plan_requests pr

    INNER JOIN doctor_submission_requests sr
        ON pr.request_id = sr.request_id

    INNER JOIN doctors d
        ON sr.doctor_id = d.doctor_id

    WHERE sr.doctor_id = @DoctorId

    ORDER BY pr.created_at DESC
";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                plans.Add(MapTreatmentPlan(reader));
            }

            await reader.CloseAsync();

            foreach (var plan in plans)
            {
                plan.Stages = await GetStagesByPlanRequestIdAsync(plan.PlanRequestId);
            }

            return plans;
        }

        private DoctorTreatmentPlanRequestDTO MapTreatmentPlan(SqlDataReader reader)
        {
            return new DoctorTreatmentPlanRequestDTO
            {
                PlanRequestId = Convert.ToInt32(reader["plan_request_id"]),

                RequestId = Convert.ToInt32(reader["request_id"]),

                DoctorId = Convert.ToInt32(reader["doctor_id"]),

                DoctorName = reader["doctor_name"] == DBNull.Value
                    ? null
                    : reader["doctor_name"].ToString(),

                DoctorSpecialty = reader["doctor_specialty"] == DBNull.Value
                    ? null
                    : reader["doctor_specialty"].ToString(),

                DoctorProfileImage = reader["doctor_profile_image"] == DBNull.Value
                    ? null
                    : reader["doctor_profile_image"].ToString(),

                Title = reader["title"].ToString() ?? "",

                Description = reader["description"] == DBNull.Value
                    ? null
                    : reader["description"].ToString(),

                ImagePath = reader["image_path"] == DBNull.Value
                    ? null
                    : reader["image_path"].ToString(),

                GoalsText = reader["goals_text"] == DBNull.Value
                    ? null
                    : reader["goals_text"].ToString(),

                Price = reader["price"] == DBNull.Value
                    ? null
                    : Convert.ToDecimal(reader["price"]),

                CreatedAt = Convert.ToDateTime(reader["created_at"]),

                Status = reader["status"].ToString() ?? "",

                DoctorAgreementAccepted =
                    Convert.ToBoolean(reader["doctor_agreement_accepted"]),

                DoctorAgreementText =
                    reader["doctor_agreement_text"] == DBNull.Value
                        ? null
                        : reader["doctor_agreement_text"].ToString(),

                DoctorAgreementAcceptedAt =
                    reader["doctor_agreement_accepted_at"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(
                            reader["doctor_agreement_accepted_at"]
                        ),

                Stages = new List<DoctorTreatmentPlanStageDTO>()
            };
        }

        private async Task<List<DoctorTreatmentPlanStageDTO>> GetStagesByPlanRequestIdAsync(int planRequestId)
        {
            List<DoctorTreatmentPlanStageDTO> stages = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    stage_id,
                    stage_number,
                    stage_title,
                    stage_description,
                    individual_sessions_count,
                    
                    activities_count,
                    videos_count,
                    is_unlocked_by_default
                FROM doctor_treatment_plan_request_stages
                WHERE plan_request_id = @PlanRequestId
                ORDER BY stage_number
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PlanRequestId", planRequestId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                stages.Add(new DoctorTreatmentPlanStageDTO
                {
                    StageId = Convert.ToInt32(reader["stage_id"]),
                    StageNumber = Convert.ToInt32(reader["stage_number"]),
                    StageTitle = reader["stage_title"] == DBNull.Value ? null : reader["stage_title"].ToString(),
                    ExpectedGoal = reader["stage_description"] == DBNull.Value ? null : reader["stage_description"].ToString(),
                    IndividualSessionsCount = Convert.ToInt32(reader["individual_sessions_count"]),
                    
                    ActivitiesCount = Convert.ToInt32(reader["activities_count"]),
                    VideosCount = Convert.ToInt32(reader["videos_count"]),
                    IsUnlockedByDefault = Convert.ToBoolean(reader["is_unlocked_by_default"]),
                    IndividualSessions = new List<DoctorTreatmentPlanItemDTO>(),
                    
                    Videos = new List<DoctorTreatmentPlanItemDTO>(),
                    Activities = new List<DoctorTreatmentPlanItemDTO>()
                });
            }

            await reader.CloseAsync();

            foreach (var stage in stages)
            {
                var items = await GetItemsByStageIdAsync(stage.StageId);

                stage.IndividualSessions = items.Where(x => x.ItemType == "individual_session").ToList();
                
                stage.Videos = items.Where(x => x.ItemType == "video").ToList();
                stage.Activities = items.Where(x => x.ItemType == "activity").ToList();
            }

            return stages;
        }

        private async Task<List<DoctorTreatmentPlanItemDTO>> GetItemsByStageIdAsync(int stageId)
        {
            List<DoctorTreatmentPlanItemDTO> items = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    item_id,
                    item_type,
                    item_number,
                    title,
                    content,
                    expected_effect,
                    video_path,
                    session_date,
                    session_time,
                    duration_minutes,
                    activity_instructions,
                    is_completed,
                    is_available
                FROM doctor_treatment_plan_request_items
                WHERE stage_id = @StageId
                ORDER BY item_type, item_number
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StageId", stageId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                items.Add(new DoctorTreatmentPlanItemDTO
                {
                    ItemId = Convert.ToInt32(reader["item_id"]),
                    ItemType = reader["item_type"].ToString() ?? "",
                    ItemNumber = Convert.ToInt32(reader["item_number"]),
                    Title = reader["title"].ToString() ?? "",
                    Content = reader["content"] == DBNull.Value ? null : reader["content"].ToString(),
                    ExpectedEffect = reader["expected_effect"] == DBNull.Value ? null : reader["expected_effect"].ToString(),
                    VideoPath = reader["video_path"] == DBNull.Value ? null : reader["video_path"].ToString(),
                    SessionDate = reader["session_date"] == DBNull.Value ? null : Convert.ToDateTime(reader["session_date"]),
                    SessionTime = reader["session_time"] == DBNull.Value ? null : (TimeSpan?)reader["session_time"],
                    DurationMinutes = reader["duration_minutes"] == DBNull.Value ? null : Convert.ToInt32(reader["duration_minutes"]),
                    ActivityInstructions = reader["activity_instructions"] == DBNull.Value ? null : reader["activity_instructions"].ToString(),
                    IsCompleted = Convert.ToBoolean(reader["is_completed"]),
                    IsAvailable = Convert.ToBoolean(reader["is_available"])
                });
            }

            return items;
        }

        private async Task InsertItems(
            SqlConnection connection,
            SqlTransaction transaction,
            int stageId,
            string itemType,
            List<CreateDoctorTreatmentPlanItemDTO> items,
            bool isFirstStage)
        {
            foreach (var item in items)
            {
                string itemQuery = @"
                    INSERT INTO doctor_treatment_plan_request_items
                    (
                        stage_id,
                        item_type,
                        item_number,
                        title,
                        content,
                        expected_effect,
                        is_available
                    )
                    VALUES
                    (
                        @StageId,
                        @ItemType,
                        @ItemNumber,
                        @Title,
                        @Content,
                        @ExpectedEffect,
                        @IsAvailable
                    )
                ";

                using SqlCommand itemCommand =
                    new SqlCommand(itemQuery, connection, transaction);

                itemCommand.Parameters.AddWithValue("@StageId", stageId);
                itemCommand.Parameters.AddWithValue("@ItemType", itemType);
                itemCommand.Parameters.AddWithValue("@ItemNumber", item.ItemNumber);
                itemCommand.Parameters.AddWithValue("@Title", item.Title);
                itemCommand.Parameters.AddWithValue("@Content", (object?)item.Content ?? DBNull.Value);
                itemCommand.Parameters.AddWithValue(
                    "@ExpectedEffect",
                    (object?)item.ExpectedGoal ??
                    (object?)item.ExpectedEffect ??
                    DBNull.Value
                );
                itemCommand.Parameters.AddWithValue("@IsAvailable", isFirstStage);

                await itemCommand.ExecuteNonQueryAsync();
            }
        }

        public async Task<bool> CompleteItemAsync(
            int itemId,
            UpdateTreatmentPlanItemContentDTO dto)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string? videoPath = null;

            if (dto.VideoFile != null)
            {
                string uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/uploads/treatment-plan-videos"
                );

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string fileName = Guid.NewGuid() + "_" + dto.VideoFile.FileName;
                string filePath = Path.Combine(uploadsFolder, fileName);

                using FileStream stream =
                    new FileStream(filePath, FileMode.Create);

                await dto.VideoFile.CopyToAsync(stream);

                videoPath = "/uploads/treatment-plan-videos/" + fileName;
            }

            string query = @"
                UPDATE doctor_treatment_plan_request_items
                SET
                    video_path = ISNULL(@VideoPath, video_path),
                    session_date = @SessionDate,
                    session_time = @SessionTime,
                    duration_minutes = @DurationMinutes,
                    activity_instructions = @ActivityInstructions,
                    is_completed = 1
                WHERE item_id = @ItemId
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ItemId", itemId);
            command.Parameters.AddWithValue("@VideoPath", (object?)videoPath ?? DBNull.Value);
            command.Parameters.AddWithValue("@SessionDate", (object?)dto.SessionDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@SessionTime", (object?)dto.SessionTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@DurationMinutes", (object?)dto.DurationMinutes ?? DBNull.Value);
            command.Parameters.AddWithValue("@ActivityInstructions", (object?)dto.ActivityInstructions ?? DBNull.Value);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<bool> PublishAsync(int planRequestId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
                UPDATE sr
                SET sr.status = 'published',
                    sr.reviewed_at = GETDATE()
                FROM doctor_submission_requests sr
                INNER JOIN doctor_treatment_plan_requests pr
                    ON sr.request_id = pr.request_id
                WHERE pr.plan_request_id = @PlanRequestId
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlanRequestId", planRequestId);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<bool> PublishPlanAsync(int planId, int doctorId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                UPDATE sr
                SET sr.status = 'Published'
                FROM doctor_submission_requests sr
                INNER JOIN doctor_treatment_plan_requests pr
                    ON sr.request_id = pr.request_id
                WHERE pr.plan_request_id = @PlanId
                  AND sr.doctor_id = @DoctorId
                  AND sr.status = 'Approved'
            ";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlanId", planId);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> UpdatePlanImageAsync(int planRequestId, string imagePath)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                UPDATE doctor_treatment_plan_requests
                SET image_path = @ImagePath
                WHERE plan_request_id = @PlanRequestId
            ";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlanRequestId", planRequestId);
            command.Parameters.AddWithValue("@ImagePath", imagePath);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }
        public async Task<bool> UnlockItemAsync(int itemId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
        UPDATE doctor_treatment_plan_request_items
        SET is_available = 1
        WHERE item_id = @ItemId
    ";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ItemId", itemId);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }
        public async Task<bool> UnlockItemForPatientAsync(
    int subscriptionId,
    int itemId,
    int doctorId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string checkQuery = @"
        SELECT COUNT(*)
        FROM treatment_plan_progress
        WHERE subscription_id = @SubscriptionId
          AND item_id = @ItemId
    ";

            using SqlCommand checkCommand =
                new SqlCommand(checkQuery, connection);

            checkCommand.Parameters.AddWithValue(
                "@SubscriptionId",
                subscriptionId
            );

            checkCommand.Parameters.AddWithValue(
                "@ItemId",
                itemId
            );

            int exists =
                Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            if (exists > 0)
            {
                string updateQuery = @"
            UPDATE treatment_plan_progress
            SET
                is_unlocked = 1,
                unlocked_by_doctor_id = @DoctorId,
                unlocked_at = GETDATE()
            WHERE subscription_id = @SubscriptionId
              AND item_id = @ItemId
        ";

                using SqlCommand updateCommand =
                    new SqlCommand(updateQuery, connection);

                updateCommand.Parameters.AddWithValue(
                    "@DoctorId",
                    doctorId
                );

                updateCommand.Parameters.AddWithValue(
                    "@SubscriptionId",
                    subscriptionId
                );

                updateCommand.Parameters.AddWithValue(
                    "@ItemId",
                    itemId
                );

                int updated =
                    await updateCommand.ExecuteNonQueryAsync();

                return updated > 0;
            }

            string insertQuery = @"
        INSERT INTO treatment_plan_progress
        (
            subscription_id,
            item_id,
            is_unlocked,
            is_completed,
            unlocked_by_doctor_id,
            unlocked_at
        )
        VALUES
        (
            @SubscriptionId,
            @ItemId,
            1,
            0,
            @DoctorId,
            GETDATE()
        )
    ";

            using SqlCommand insertCommand =
                new SqlCommand(insertQuery, connection);

            insertCommand.Parameters.AddWithValue(
                "@SubscriptionId",
                subscriptionId
            );

            insertCommand.Parameters.AddWithValue(
                "@ItemId",
                itemId
            );

            insertCommand.Parameters.AddWithValue(
                "@DoctorId",
                doctorId
            );

            int rows =
                await insertCommand.ExecuteNonQueryAsync();

            return rows > 0;
        }


        public async Task<bool> UnlockStageForPatientAsync(
    int subscriptionId,
    int stageId,
    int doctorId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string query = @"
        MERGE treatment_plan_progress AS target
        USING
        (
            SELECT item_id
            FROM doctor_treatment_plan_request_items
            WHERE stage_id = @StageId
        ) AS source
        ON target.subscription_id = @SubscriptionId
           AND target.item_id = source.item_id

       WHEN MATCHED THEN
    UPDATE SET
        stage_id = @StageId,
        is_unlocked = 1,
        unlocked_by_doctor_id = @DoctorId,
        unlocked_at = GETDATE()

        WHEN NOT MATCHED THEN
            INSERT
            (
                subscription_id,
                stage_id,
                item_id,
                is_unlocked,
                is_completed,
                unlocked_by_doctor_id,
                unlocked_at
            )
            VALUES
            (
                @SubscriptionId,
                @StageId,
                source.item_id,
                1,
                0,
                @DoctorId,
                GETDATE()
            );
    ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubscriptionId", subscriptionId);
            command.Parameters.AddWithValue("@StageId", stageId);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<List<TreatmentPlanPatientDTO>> GetPatientsByPlanIdAsync(
    int planId,
    int doctorId)
        {
            List<TreatmentPlanPatientDTO> patients = new();

            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
        SELECT
            s.subscription_id,
            s.patient_id,
            p.nickname AS patient_name,
            s.subscribed_at,
            s.status,
            s.current_stage_number,
            s.progress_percentage
        FROM treatment_plan_subscriptions s
        INNER JOIN doctor_treatment_plan_requests pr
            ON s.plan_id = pr.plan_request_id
        INNER JOIN doctor_submission_requests sr
            ON pr.request_id = sr.request_id
        INNER JOIN patients p
            ON s.patient_id = p.patient_id
        WHERE s.plan_id = @PlanId
          AND sr.doctor_id = @DoctorId
        ORDER BY s.subscribed_at DESC
    ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlanId", planId);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(new TreatmentPlanPatientDTO
                {
                    SubscriptionId = Convert.ToInt32(reader["subscription_id"]),
                    PatientId = Convert.ToInt32(reader["patient_id"]),
                    PatientName = reader["patient_name"] == DBNull.Value
                        ? "مريض"
                        : reader["patient_name"].ToString(),
                    SubscribedAt = Convert.ToDateTime(reader["subscribed_at"]),
                    Status = reader["status"].ToString() ?? "",
                    CurrentStageNumber =
                        Convert.ToInt32(reader["current_stage_number"]),
                    ProgressPercentage =
                        Convert.ToInt32(reader["progress_percentage"])
                });
            }

            return patients;
        }

        public async Task<PatientTreatmentPlanProgressDTO?> GetPatientProgressAsync(
    int planId,
    int patientId,
    int doctorId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string subscriptionQuery = @"
    SELECT
        s.subscription_id,
        s.plan_id,
        pr.title AS plan_title,
        s.patient_id,
        p.nickname AS patient_name
    FROM treatment_plan_subscriptions s
    INNER JOIN doctor_treatment_plan_requests pr
        ON s.plan_id = pr.plan_request_id
    INNER JOIN doctor_submission_requests sr
        ON pr.request_id = sr.request_id
    INNER JOIN patients p
        ON s.patient_id = p.patient_id
    WHERE s.plan_id = @PlanId
      AND s.patient_id = @PatientId
      AND sr.doctor_id = @DoctorId
";

            using SqlCommand subscriptionCommand =
                new SqlCommand(subscriptionQuery, connection);

            subscriptionCommand.Parameters.AddWithValue("@PlanId", planId);
            subscriptionCommand.Parameters.AddWithValue("@PatientId", patientId);
            subscriptionCommand.Parameters.AddWithValue("@DoctorId", doctorId);

            using SqlDataReader subscriptionReader =
                await subscriptionCommand.ExecuteReaderAsync();

            if (!await subscriptionReader.ReadAsync())
                return null;

            var result = new PatientTreatmentPlanProgressDTO
            {
                SubscriptionId = Convert.ToInt32(subscriptionReader["subscription_id"]),
                PlanRequestId = Convert.ToInt32(subscriptionReader["plan_id"]),
                PlanTitle = subscriptionReader["plan_title"].ToString() ?? "",
                PatientId = Convert.ToInt32(subscriptionReader["patient_id"]),
                PatientName = subscriptionReader["patient_name"] == DBNull.Value
                    ? "مريض"
                    : subscriptionReader["patient_name"].ToString() ?? "مريض",
                Stages = new List<PatientTreatmentPlanStageProgressDTO>()
            };

            subscriptionReader.Close();

            string stagesQuery = @"
        SELECT
            st.stage_id,
            st.stage_number,
            st.stage_title,
            st.stage_description,
            CASE
    WHEN EXISTS
    (
        SELECT 1
        FROM treatment_plan_progress pg
        WHERE pg.subscription_id = @SubscriptionId
          AND pg.is_unlocked = 1
          AND (
                pg.stage_id = st.stage_id
                OR pg.item_id IN
                (
                    SELECT item_id
                    FROM doctor_treatment_plan_request_items
                    WHERE stage_id = st.stage_id
                )
              )
    )
    THEN 1

    WHEN st.is_unlocked_by_default = 1
    THEN 1

    ELSE 0
END AS is_unlocked
        FROM doctor_treatment_plan_request_stages st
        WHERE st.plan_request_id = @PlanId
        ORDER BY st.stage_number
    ";

            using SqlCommand stagesCommand =
                new SqlCommand(stagesQuery, connection);

            stagesCommand.Parameters.AddWithValue("@SubscriptionId", result.SubscriptionId);
            stagesCommand.Parameters.AddWithValue("@PlanId", planId);

            using SqlDataReader stagesReader =
                await stagesCommand.ExecuteReaderAsync();

            while (await stagesReader.ReadAsync())
            {
                result.Stages.Add(new PatientTreatmentPlanStageProgressDTO
                {
                    StageId = Convert.ToInt32(stagesReader["stage_id"]),
                    StageNumber = Convert.ToInt32(stagesReader["stage_number"]),
                    StageTitle = stagesReader["stage_title"] == DBNull.Value
                        ? null
                        : stagesReader["stage_title"].ToString(),
                    ExpectedGoal = stagesReader["stage_description"] == DBNull.Value
                        ? null
                        : stagesReader["stage_description"].ToString(),
                    IsUnlocked = Convert.ToBoolean(stagesReader["is_unlocked"]),
                    Items = new List<PatientTreatmentPlanItemProgressDTO>()
                });
            }

            stagesReader.Close();

            foreach (var stage in result.Stages)
            {
                string itemsQuery = @"
            SELECT
                it.item_id,
                it.item_type,
                it.item_number,
                it.title,
                it.content,
                it.expected_effect,
                ISNULL(pg.is_unlocked, 0) AS progress_unlocked,
                ISNULL(pg.is_completed, 0) AS progress_completed,
                it.is_available
            FROM doctor_treatment_plan_request_items it
            LEFT JOIN treatment_plan_progress pg
                ON pg.item_id = it.item_id
               AND pg.subscription_id = @SubscriptionId
            WHERE it.stage_id = @StageId
            ORDER BY it.item_type, it.item_number
        ";

                using SqlCommand itemsCommand =
                    new SqlCommand(itemsQuery, connection);

                itemsCommand.Parameters.AddWithValue("@SubscriptionId", result.SubscriptionId);
                itemsCommand.Parameters.AddWithValue("@StageId", stage.StageId);

                using SqlDataReader itemsReader =
                    await itemsCommand.ExecuteReaderAsync();

                while (await itemsReader.ReadAsync())
                {
                    bool itemProgressUnlocked =
                        Convert.ToBoolean(itemsReader["progress_unlocked"]);

                    bool itemAvailable =
                        Convert.ToBoolean(itemsReader["is_available"]);

                    stage.Items.Add(new PatientTreatmentPlanItemProgressDTO
                    {
                        ItemId = Convert.ToInt32(itemsReader["item_id"]),
                        ItemType = itemsReader["item_type"].ToString() ?? "",
                        ItemNumber = Convert.ToInt32(itemsReader["item_number"]),
                        Title = itemsReader["title"].ToString() ?? "",
                        Content = itemsReader["content"] == DBNull.Value
                            ? null
                            : itemsReader["content"].ToString(),
                        ExpectedEffect = itemsReader["expected_effect"] == DBNull.Value
                            ? null
                            : itemsReader["expected_effect"].ToString(),
                        IsUnlocked =
                            itemProgressUnlocked ||
                            itemAvailable ||
                            stage.IsUnlocked,
                        IsCompleted =
                            Convert.ToBoolean(itemsReader["progress_completed"])
                    });
                }

                await itemsReader.CloseAsync();
            }

            return result;
        }

        public async Task<PatientTreatmentPlanProgressDTO?> GetPatientProgressForPatientAsync(
    int planId,
    int patientId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string subscriptionQuery = @"
        SELECT
            s.subscription_id,
            s.plan_id,
            pr.title AS plan_title,
            s.patient_id,
            p.nickname AS patient_name
        FROM treatment_plan_subscriptions s
        INNER JOIN doctor_treatment_plan_requests pr
            ON s.plan_id = pr.plan_request_id
        INNER JOIN patients p
            ON s.patient_id = p.patient_id
        WHERE s.plan_id = @PlanId
          AND s.patient_id = @PatientId
    ";

            using SqlCommand subscriptionCommand =
                new SqlCommand(subscriptionQuery, connection);

            subscriptionCommand.Parameters.AddWithValue("@PlanId", planId);
            subscriptionCommand.Parameters.AddWithValue("@PatientId", patientId);

            using SqlDataReader subscriptionReader =
                await subscriptionCommand.ExecuteReaderAsync();

            if (!await subscriptionReader.ReadAsync())
                return null;

            var result = new PatientTreatmentPlanProgressDTO
            {
                SubscriptionId = Convert.ToInt32(subscriptionReader["subscription_id"]),
                PlanRequestId = Convert.ToInt32(subscriptionReader["plan_id"]),
                PlanTitle = subscriptionReader["plan_title"].ToString() ?? "",
                PatientId = Convert.ToInt32(subscriptionReader["patient_id"]),
                PatientName = subscriptionReader["patient_name"] == DBNull.Value
                    ? "مريض"
                    : subscriptionReader["patient_name"].ToString() ?? "مريض",
                Stages = new List<PatientTreatmentPlanStageProgressDTO>()
            };

            subscriptionReader.Close();

            string stagesQuery = @"
        SELECT
            st.stage_id,
            st.stage_number,
            st.stage_title,
            st.stage_description,
            CASE
                WHEN EXISTS
                (
                    SELECT 1
                    FROM treatment_plan_progress pg
                    WHERE pg.subscription_id = @SubscriptionId
                      AND pg.is_unlocked = 1
                      AND (
                            pg.stage_id = st.stage_id
                            OR pg.item_id IN
                            (
                                SELECT item_id
                                FROM doctor_treatment_plan_request_items
                                WHERE stage_id = st.stage_id
                            )
                          )
                )
                THEN 1

                WHEN st.is_unlocked_by_default = 1
                THEN 1

                ELSE 0
            END AS is_unlocked
        FROM doctor_treatment_plan_request_stages st
        WHERE st.plan_request_id = @PlanId
        ORDER BY st.stage_number
    ";

            using SqlCommand stagesCommand =
                new SqlCommand(stagesQuery, connection);

            stagesCommand.Parameters.AddWithValue("@SubscriptionId", result.SubscriptionId);
            stagesCommand.Parameters.AddWithValue("@PlanId", planId);

            using SqlDataReader stagesReader =
                await stagesCommand.ExecuteReaderAsync();

            while (await stagesReader.ReadAsync())
            {
                result.Stages.Add(new PatientTreatmentPlanStageProgressDTO
                {
                    StageId = Convert.ToInt32(stagesReader["stage_id"]),
                    StageNumber = Convert.ToInt32(stagesReader["stage_number"]),
                    StageTitle = stagesReader["stage_title"] == DBNull.Value
                        ? null
                        : stagesReader["stage_title"].ToString(),
                    ExpectedGoal = stagesReader["stage_description"] == DBNull.Value
                        ? null
                        : stagesReader["stage_description"].ToString(),
                    IsUnlocked = Convert.ToBoolean(stagesReader["is_unlocked"]),
                    Items = new List<PatientTreatmentPlanItemProgressDTO>()
                });
            }

            stagesReader.Close();

            foreach (var stage in result.Stages)
            {
                string itemsQuery = @"
            SELECT
                it.item_id,
                it.item_type,
                it.item_number,
                it.title,
                it.content,
                it.expected_effect,
                it.video_path,
                it.session_date,
                it.session_time,
                it.duration_minutes,
                it.activity_instructions,
                ISNULL(pg.is_unlocked, 0) AS progress_unlocked,
                ISNULL(pg.is_completed, 0) AS progress_completed,
                it.is_available
            FROM doctor_treatment_plan_request_items it
            LEFT JOIN treatment_plan_progress pg
                ON pg.item_id = it.item_id
               AND pg.subscription_id = @SubscriptionId
            WHERE it.stage_id = @StageId
            ORDER BY it.item_type, it.item_number
        ";

                using SqlCommand itemsCommand =
                    new SqlCommand(itemsQuery, connection);

                itemsCommand.Parameters.AddWithValue("@SubscriptionId", result.SubscriptionId);
                itemsCommand.Parameters.AddWithValue("@StageId", stage.StageId);

                using SqlDataReader itemsReader =
                    await itemsCommand.ExecuteReaderAsync();

                while (await itemsReader.ReadAsync())
                {
                    bool itemProgressUnlocked =
                        Convert.ToBoolean(itemsReader["progress_unlocked"]);

                    bool itemAvailable =
                        Convert.ToBoolean(itemsReader["is_available"]);

                    stage.Items.Add(new PatientTreatmentPlanItemProgressDTO
                    {
                        ItemId = Convert.ToInt32(itemsReader["item_id"]),
                        ItemType = itemsReader["item_type"].ToString() ?? "",
                        ItemNumber = Convert.ToInt32(itemsReader["item_number"]),
                        Title = itemsReader["title"].ToString() ?? "",

                        Content = itemsReader["content"] == DBNull.Value
                            ? null
                            : itemsReader["content"].ToString(),

                        ExpectedEffect = itemsReader["expected_effect"] == DBNull.Value
                            ? null
                            : itemsReader["expected_effect"].ToString(),

                        VideoPath = itemsReader["video_path"] == DBNull.Value
                            ? null
                            : itemsReader["video_path"].ToString(),

                        

                        IsUnlocked =
                            itemProgressUnlocked ||
                            itemAvailable ||
                            stage.IsUnlocked,

                        IsCompleted =
                            Convert.ToBoolean(itemsReader["progress_completed"])
                    });
                }

                itemsReader.Close();
            }

            return result;
        }

        public async Task<bool> CompleteItemForPatientAsync(int planId,int patientId,int itemId)
        {
            using SqlConnection connection =new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string subscriptionQuery = @"
        SELECT TOP 1 subscription_id
        FROM treatment_plan_subscriptions
        WHERE plan_id = @PlanId
          AND patient_id = @PatientId
    ";

            using SqlCommand subscriptionCommand =
                new SqlCommand(subscriptionQuery, connection);

            subscriptionCommand.Parameters.AddWithValue("@PlanId", planId);
            subscriptionCommand.Parameters.AddWithValue("@PatientId", patientId);

            object? subscriptionResult =
                await subscriptionCommand.ExecuteScalarAsync();

            if (subscriptionResult == null)
                return false;

            int subscriptionId = Convert.ToInt32(subscriptionResult);

            string query = @"
        MERGE treatment_plan_progress AS target
        USING
        (
            SELECT
                item_id,
                stage_id
            FROM doctor_treatment_plan_request_items
            WHERE item_id = @ItemId
        ) AS source
        ON target.subscription_id = @SubscriptionId
           AND target.item_id = source.item_id

        WHEN MATCHED THEN
            UPDATE SET
                is_completed = 1,
                completed_at = GETDATE()

        WHEN NOT MATCHED THEN
            INSERT
            (
                subscription_id,
                stage_id,
                item_id,
                is_unlocked,
                is_completed,
                completed_at
            )
            VALUES
            (
                @SubscriptionId,
                source.stage_id,
                source.item_id,
                1,
                1,
                GETDATE()
            );
    ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubscriptionId", subscriptionId);
            command.Parameters.AddWithValue("@ItemId", itemId);

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }
        public async Task<bool> UnlockNextItemForPatientAsync(
    int planId,
    int patientId,
    int itemId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string subscriptionQuery = @"
        SELECT TOP 1 subscription_id
        FROM treatment_plan_subscriptions
        WHERE plan_id = @PlanId
          AND patient_id = @PatientId
    ";

            using SqlCommand subscriptionCommand =
                new SqlCommand(subscriptionQuery, connection);

            subscriptionCommand.Parameters.AddWithValue("@PlanId", planId);
            subscriptionCommand.Parameters.AddWithValue("@PatientId", patientId);

            object? subscriptionResult =
                await subscriptionCommand.ExecuteScalarAsync();

            if (subscriptionResult == null)
                return false;

            int subscriptionId = Convert.ToInt32(subscriptionResult);

            string currentItemQuery = @"
        SELECT
            it.item_id,
            it.stage_id,
            it.item_number,
            it.item_type,
            st.stage_number
        FROM doctor_treatment_plan_request_items it
        INNER JOIN doctor_treatment_plan_request_stages st
            ON it.stage_id = st.stage_id
        WHERE it.item_id = @ItemId
          AND st.plan_request_id = @PlanId
    ";

            using SqlCommand currentItemCommand =
                new SqlCommand(currentItemQuery, connection);

            currentItemCommand.Parameters.AddWithValue("@ItemId", itemId);
            currentItemCommand.Parameters.AddWithValue("@PlanId", planId);

            using SqlDataReader reader =
                await currentItemCommand.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return false;

            int currentStageId = Convert.ToInt32(reader["stage_id"]);
            int currentItemNumber = Convert.ToInt32(reader["item_number"]);
            int currentStageNumber = Convert.ToInt32(reader["stage_number"]);
            string currentItemType = reader["item_type"].ToString() ?? "";

            reader.Close();

            string nextItemQuery = @"
        SELECT TOP 1
            it.item_id,
            it.stage_id
        FROM doctor_treatment_plan_request_items it
        INNER JOIN doctor_treatment_plan_request_stages st
            ON it.stage_id = st.stage_id
        WHERE st.plan_request_id = @PlanId
          AND it.stage_id = @CurrentStageId
          AND it.item_type = @CurrentItemType
          AND it.item_number > @CurrentItemNumber
        ORDER BY it.item_number
    ";

            using SqlCommand nextItemCommand =
                new SqlCommand(nextItemQuery, connection);

            nextItemCommand.Parameters.AddWithValue("@PlanId", planId);
            nextItemCommand.Parameters.AddWithValue("@CurrentStageId", currentStageId);
            nextItemCommand.Parameters.AddWithValue("@CurrentItemType", currentItemType);
            nextItemCommand.Parameters.AddWithValue("@CurrentItemNumber", currentItemNumber);

            int? nextItemId = null;
            int? nextStageId = null;

            using SqlDataReader nextReader =
                await nextItemCommand.ExecuteReaderAsync();

            if (await nextReader.ReadAsync())
            {
                nextItemId = Convert.ToInt32(nextReader["item_id"]);
                nextStageId = Convert.ToInt32(nextReader["stage_id"]);
            }

            nextReader.Close();

            if (nextItemId == null)
            {
                string nextStageFirstItemQuery = @"
            SELECT TOP 1
                it.item_id,
                it.stage_id
            FROM doctor_treatment_plan_request_stages st
            INNER JOIN doctor_treatment_plan_request_items it
                ON st.stage_id = it.stage_id
            WHERE st.plan_request_id = @PlanId
              AND st.stage_number > @CurrentStageNumber
            ORDER BY st.stage_number, it.item_type, it.item_number
        ";

                using SqlCommand nextStageCommand =
                    new SqlCommand(nextStageFirstItemQuery, connection);

                nextStageCommand.Parameters.AddWithValue("@PlanId", planId);
                nextStageCommand.Parameters.AddWithValue("@CurrentStageNumber", currentStageNumber);

                using SqlDataReader nextStageReader =
                    await nextStageCommand.ExecuteReaderAsync();

                if (await nextStageReader.ReadAsync())
                {
                    nextItemId = Convert.ToInt32(nextStageReader["item_id"]);
                    nextStageId = Convert.ToInt32(nextStageReader["stage_id"]);
                }

                nextStageReader.Close();
            }

            if (nextItemId == null || nextStageId == null)
                return true;

            string unlockQuery = @"
        MERGE treatment_plan_progress AS target
        USING
        (
            SELECT
                @SubscriptionId AS subscription_id,
                @StageId AS stage_id,
                @ItemId AS item_id
        ) AS source
        ON target.subscription_id = source.subscription_id
           AND target.item_id = source.item_id

        WHEN MATCHED THEN
            UPDATE SET
                is_unlocked = 1,
                unlocked_at = ISNULL(target.unlocked_at, GETDATE())

        WHEN NOT MATCHED THEN
            INSERT
            (
                subscription_id,
                stage_id,
                item_id,
                is_unlocked,
                is_completed,
                unlocked_at
            )
            VALUES
            (
                source.subscription_id,
                source.stage_id,
                source.item_id,
                1,
                0,
                GETDATE()
            );
    ";

            using SqlCommand unlockCommand =
                new SqlCommand(unlockQuery, connection);

            unlockCommand.Parameters.AddWithValue("@SubscriptionId", subscriptionId);
            unlockCommand.Parameters.AddWithValue("@StageId", nextStageId.Value);
            unlockCommand.Parameters.AddWithValue("@ItemId", nextItemId.Value);

            await unlockCommand.ExecuteNonQueryAsync();

            return true;
        }
        public async Task UpdatePatientProgressAsync(
    int planId,
    int patientId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string subscriptionQuery = @"
        SELECT TOP 1 subscription_id
        FROM treatment_plan_subscriptions
        WHERE plan_id = @PlanId
          AND patient_id = @PatientId
    ";

            using SqlCommand subscriptionCommand =
                new SqlCommand(subscriptionQuery, connection);

            subscriptionCommand.Parameters.AddWithValue("@PlanId", planId);
            subscriptionCommand.Parameters.AddWithValue("@PatientId", patientId);

            object? subscriptionResult =
                await subscriptionCommand.ExecuteScalarAsync();

            if (subscriptionResult == null)
                return;

            int subscriptionId = Convert.ToInt32(subscriptionResult);

            string stagesQuery = @"
        SELECT
            st.stage_id,
            COUNT(it.item_id) AS total_items,
            SUM(
                CASE
                    WHEN pg.is_completed = 1
                    THEN 1
                    ELSE 0
                END
            ) AS completed_items
        FROM doctor_treatment_plan_request_stages st
        INNER JOIN doctor_treatment_plan_request_items it
            ON st.stage_id = it.stage_id
        LEFT JOIN treatment_plan_progress pg
            ON pg.item_id = it.item_id
           AND pg.subscription_id = @SubscriptionId
        WHERE st.plan_request_id = @PlanId
        GROUP BY st.stage_id, st.stage_number
        ORDER BY st.stage_number
    ";

            using SqlCommand stagesCommand =
                new SqlCommand(stagesQuery, connection);

            stagesCommand.Parameters.AddWithValue("@SubscriptionId", subscriptionId);
            stagesCommand.Parameters.AddWithValue("@PlanId", planId);

            using SqlDataReader reader =
                await stagesCommand.ExecuteReaderAsync();

            int currentStageNumber = 1;

            List<(int total, int completed)> progress =
                new();

            while (await reader.ReadAsync())
            {
                int total =
                    Convert.ToInt32(reader["total_items"]);

                int completed =
                    reader["completed_items"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(reader["completed_items"]);

                progress.Add((total, completed));

                if (total > 0 && completed >= total)
                {
                    currentStageNumber++;
                }
            }

            reader.Close();

            int totalItems =
                progress.Sum(x => x.total);

            int completedItems =
                progress.Sum(x => x.completed);

            int progressPercentage =
                totalItems == 0
                    ? 0
                    : (int)Math.Round(
                        (double)completedItems / totalItems * 100
                      );

            string updateQuery = @"
        UPDATE treatment_plan_subscriptions
        SET
            current_stage_number = @CurrentStageNumber,
            progress_percentage = @ProgressPercentage
        WHERE subscription_id = @SubscriptionId
    ";

            using SqlCommand updateCommand =
                new SqlCommand(updateQuery, connection);

            updateCommand.Parameters.AddWithValue(
                "@CurrentStageNumber",
                currentStageNumber
            );

            updateCommand.Parameters.AddWithValue(
                "@ProgressPercentage",
                progressPercentage
            );

            updateCommand.Parameters.AddWithValue(
                "@SubscriptionId",
                subscriptionId
            );

            await updateCommand.ExecuteNonQueryAsync();
        }

    }
}