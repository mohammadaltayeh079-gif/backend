using EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest;

namespace EhkiHealth.DataAccessLayer.Interfaces
{
    public interface IDoctorTreatmentPlanRequestRepository
    {
        Task<int> CreateTreatmentPlanRequestAsync(
            CreateDoctorTreatmentPlanRequestDTO dto
        );

        Task<DoctorTreatmentPlanRequestDTO?> GetByIdAsync(
            int planRequestId
        );
        Task<bool> PublishPlanAsync(int planId, int doctorId);

        Task<List<DoctorTreatmentPlanRequestDTO>> GetAllAsync();
        Task<bool> PublishAsync(int planRequestId);
        Task<List<DoctorTreatmentPlanRequestDTO>> GetByDoctorIdAsync(
            int doctorId
        );
        Task<bool> CompleteItemAsync(
            int itemId,
            UpdateTreatmentPlanItemContentDTO dto
            );
        Task<bool> UpdatePlanImageAsync(int planRequestId, string imagePath);
        Task<bool> UnlockItemAsync(int itemId);
        Task<bool> UnlockItemForPatientAsync(int subscriptionId, int itemId, int doctorId);
        Task<bool> UnlockStageForPatientAsync(int subscriptionId, int stageId, int doctorId);
        Task<List<TreatmentPlanPatientDTO>> GetPatientsByPlanIdAsync(int planId,int doctorId);
        Task<PatientTreatmentPlanProgressDTO?> GetPatientProgressAsync(int planId,int patientId,int doctorId);

        Task<PatientTreatmentPlanProgressDTO?> GetPatientProgressForPatientAsync(int planId,int patientId);
        Task<bool> CompleteItemForPatientAsync(int planId,int patientId,int itemId);
        Task UpdatePatientProgressAsync(int planId,int patientId);
        Task<bool> UnlockNextItemForPatientAsync(int planId, int patientId, int itemId);

    }

}