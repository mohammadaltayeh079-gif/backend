using EhkiHealth.BusinessLayer.DTO.TreatmentPlan;
using EhkiHealth.BusinessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class TreatmentPlanService : ITreatmentPlanService
    {
        private readonly ITreatmentPlanRepository _treatmentPlanRepository;

        public TreatmentPlanService(ITreatmentPlanRepository treatmentPlanRepository)
        {
            _treatmentPlanRepository = treatmentPlanRepository;
        }

        public async Task<int> CreateTreatmentPlanAsync(CreateTreatmentPlanDTO createTreatmentPlanDTO)
        {
            Validate(createTreatmentPlanDTO);
            return await _treatmentPlanRepository.CreateTreatmentPlanAsync(createTreatmentPlanDTO);
        }

        public async Task<IEnumerable<TreatmentPlanResponseDTO>> GetAllTreatmentPlansAsync()
        {
            return await _treatmentPlanRepository.GetAllTreatmentPlansAsync();
        }

        public async Task<TreatmentPlanDetailsDTO?> GetTreatmentPlanByIdAsync(int planId)
        {
            return await _treatmentPlanRepository.GetTreatmentPlanByIdAsync(planId);
        }

        public async Task<int> SubscribeToPlanAsync(SubscribeTreatmentPlanDTO subscribeTreatmentPlanDTO)
        {
            return await _treatmentPlanRepository.SubscribeToPlanAsync(subscribeTreatmentPlanDTO);
        }

        public async Task<IEnumerable<TreatmentPlanSubscriptionResponseDTO>> GetPatientSubscriptionsAsync(int patientId)
        {
            return await _treatmentPlanRepository.GetPatientSubscriptionsAsync(patientId);
        }

        private void Validate(CreateTreatmentPlanDTO dto)
        {
            if (dto.DoctorId <= 0)
                throw new ArgumentException("Invalid Doctor Id");
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Title is required");
            if (dto.Price < 0)
                throw new ArgumentException("Price cannot be negative");
            if (dto.PhasesCount < 0 || dto.SessionsCount < 0)
                throw new ArgumentException("Counts cannot be negative");
        }
    }
}