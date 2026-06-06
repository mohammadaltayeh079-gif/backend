using EhkiHealth.BusinessLayer.DTO.TreatmentPlan;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface ITreatmentPlanService
    {
        Task<int> CreateTreatmentPlanAsync(CreateTreatmentPlanDTO createTreatmentPlanDTO);

        Task<IEnumerable<TreatmentPlanResponseDTO>> GetAllTreatmentPlansAsync();

        Task<TreatmentPlanDetailsDTO?> GetTreatmentPlanByIdAsync(int planId);

        Task<int> SubscribeToPlanAsync(SubscribeTreatmentPlanDTO subscribeTreatmentPlanDTO);

        Task<IEnumerable<TreatmentPlanSubscriptionResponseDTO>> GetPatientSubscriptionsAsync(int patientId);
    }
}