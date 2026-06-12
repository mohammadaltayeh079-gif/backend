using EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest;
using EhkiHealth.DataAccessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class DoctorTreatmentPlanRequestService
    {
        private readonly IDoctorTreatmentPlanRequestRepository _repository;

        public DoctorTreatmentPlanRequestService(IDoctorTreatmentPlanRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateTreatmentPlanRequestAsync(CreateDoctorTreatmentPlanRequestDTO dto)
        {
            if (dto.DoctorId <= 0)
                throw new ArgumentException("DoctorId is required.");

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Title is required.");

            if (dto.Stages == null || dto.Stages.Count == 0)
                throw new ArgumentException("At least one stage is required.");

            foreach (var stage in dto.Stages)
            {
                if (stage.StageNumber <= 0)
                    throw new ArgumentException("StageNumber is required.");

                if (
                    stage.IndividualSessionsCount < 0 ||
                    
                    stage.VideosCount < 0 ||
                    stage.ActivitiesCount < 0
                    )
                {
                    throw new ArgumentException("Counts cannot be negative.");
                }

                ValidateItems(stage.IndividualSessions);
                
                ValidateItems(stage.Videos);
                ValidateItems(stage.Activities);
            }

            return await _repository.CreateTreatmentPlanRequestAsync(dto);
        }

        public async Task<DoctorTreatmentPlanRequestDTO?> GetByIdAsync(int planRequestId)
        {
            return await _repository.GetByIdAsync(planRequestId);
        }

        public async Task<List<DoctorTreatmentPlanRequestDTO>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<DoctorTreatmentPlanRequestDTO>> GetByDoctorIdAsync(int doctorId)
        {
            return await _repository.GetByDoctorIdAsync(doctorId);
        }

        private void ValidateItems(
            List<CreateDoctorTreatmentPlanItemDTO> items)
        {
            foreach (var item in items)
            {
                if (string.IsNullOrWhiteSpace(item.Title))
                {
                    throw new ArgumentException(
                        "Item title is required."
                    );
                }

                if (item.ItemNumber <= 0)
                {
                    throw new ArgumentException(
                        "ItemNumber is required."
                    );
                }
            }
        }

        public async Task<bool> CompleteItemAsync(
            int itemId,
            UpdateTreatmentPlanItemContentDTO dto)
        {
            if (itemId <= 0)
                throw new ArgumentException("ItemId is required.");

            return await _repository.CompleteItemAsync(itemId, dto);
        }

        public async Task<bool> PublishAsync(int planRequestId)
        {
            if (planRequestId <= 0)
                throw new ArgumentException("PlanRequestId is required.");

            return await _repository.PublishAsync(planRequestId);
        }

        public async Task<bool> PublishPlanAsync(int planId, int doctorId)
        {
            if (planId <= 0)
                throw new ArgumentException("PlanId is required.");

            if (doctorId <= 0)
                throw new ArgumentException("DoctorId is required.");

            return await _repository.PublishPlanAsync(planId, doctorId);
        }

        public async Task<bool> UpdatePlanImageAsync(int planRequestId, string imagePath)
        {
            if (planRequestId <= 0)
                throw new ArgumentException("PlanRequestId is required.");

            if (string.IsNullOrWhiteSpace(imagePath))
                throw new ArgumentException("ImagePath is required.");

            return await _repository.UpdatePlanImageAsync(planRequestId, imagePath);
        }
        public async Task<bool> UnlockItemAsync(int itemId)
        {
            if (itemId <= 0)
                throw new ArgumentException("ItemId is required.");

            return await _repository.UnlockItemAsync(itemId);
        }
        public async Task<bool> UnlockItemForPatientAsync(
            int subscriptionId,int itemId,int doctorId)
        {
            if (subscriptionId <= 0)
                throw new ArgumentException("SubscriptionId is required.");

            if (itemId <= 0)
                throw new ArgumentException("ItemId is required.");

            if (doctorId <= 0)
                throw new ArgumentException("DoctorId is required.");

            return await _repository.UnlockItemForPatientAsync(
                subscriptionId,
                itemId,
                doctorId
            );
        }
        public async Task<bool> UnlockStageForPatientAsync(
    int subscriptionId,
    int stageId,
    int doctorId)
        {
            if (subscriptionId <= 0)
                throw new ArgumentException("SubscriptionId is required.");

            if (stageId <= 0)
                throw new ArgumentException("StageId is required.");

            if (doctorId <= 0)
                throw new ArgumentException("DoctorId is required.");

            return await _repository.UnlockStageForPatientAsync(
                subscriptionId,
                stageId,
                doctorId
            );
        }
        public async Task<List<TreatmentPlanPatientDTO>> GetPatientsByPlanIdAsync(
    int planId,
    int doctorId)
        {
            if (planId <= 0)
                throw new ArgumentException("PlanId is required.");

            if (doctorId <= 0)
                throw new ArgumentException("DoctorId is required.");

            return await _repository.GetPatientsByPlanIdAsync(planId, doctorId);
        }

        public async Task<PatientTreatmentPlanProgressDTO?> GetPatientProgressAsync(
    int planId,
    int patientId,
    int doctorId)
        {
            if (planId <= 0)
                throw new ArgumentException("PlanId is required.");

            if (patientId <= 0)
                throw new ArgumentException("PatientId is required.");

            if (doctorId <= 0)
                throw new ArgumentException("DoctorId is required.");

            return await _repository.GetPatientProgressAsync(
                planId,
                patientId,
                doctorId
            );
        }

        public async Task<PatientTreatmentPlanProgressDTO?> GetPatientProgressForPatientAsync(
    int planId,
    int patientId)
        {
            if (planId <= 0)
                throw new ArgumentException("PlanId is required.");

            if (patientId <= 0)
                throw new ArgumentException("PatientId is required.");

            return await _repository.GetPatientProgressForPatientAsync(
                planId,
                patientId
            );
        }

        public async Task<bool> CompleteItemForPatientAsync(int planId,int patientId,int itemId)
        {
            if (planId <= 0)
                throw new ArgumentException("PlanId is required.");

            if (patientId <= 0)
                throw new ArgumentException("PatientId is required.");

            if (itemId <= 0)
                throw new ArgumentException("ItemId is required.");

            bool result =
                await _repository.CompleteItemForPatientAsync(
                    planId,
                    patientId,
                    itemId
                );

            if (result)
            {
                await _repository.UnlockNextItemForPatientAsync(
                    planId,
                    patientId,
                    itemId
                );

                await _repository.UpdatePatientProgressAsync(
                    planId,
                    patientId
                );
            }

            return result;
        }

        public async Task UpdatePatientProgressAsync(
    int planId,
    int patientId)
        {
            if (planId <= 0)
                throw new ArgumentException("PlanId is required.");

            if (patientId <= 0)
                throw new ArgumentException("PatientId is required.");

            await _repository.UpdatePatientProgressAsync(
                planId,
                patientId
            );
        }
    }
}