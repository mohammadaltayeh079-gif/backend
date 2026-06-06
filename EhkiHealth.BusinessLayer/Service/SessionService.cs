using EhkiHealth.BusinessLayer.DTO.Sessions;
using EhkiHealth.BusinessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;

        public SessionService(ISessionRepository sessionRepository)
        {
            _sessionRepository = sessionRepository;
        }


        public async Task<string> CreateIndividualSessionAsync(CreateIndividualSessionDTO dto)
        {
            ValidateIndividualSession(dto);

            return await _sessionRepository.CreateIndividualSessionAsync(dto);
        }


        

        


        public async Task<SessionResponseDTO?> GetSessionByCodeAsync(string sessionCode)
        {
            if (string.IsNullOrWhiteSpace(sessionCode))
                throw new ArgumentException("Session code is required");

            return await _sessionRepository.GetSessionByCodeAsync(sessionCode);
        }


        public async Task<int> StartSessionAsync(string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                throw new ArgumentException("SessionId is required");

            return await _sessionRepository.StartSessionAsync(sessionId);
        }

 
        public async Task<int> EndSessionAsync(string sessionId, string reason)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                throw new ArgumentException("SessionId is required");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Reason is required");

            return await _sessionRepository.EndSessionAsync(sessionId, reason);
        }




        private void ValidateIndividualSession(CreateIndividualSessionDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.DoctorId <= 0)
                throw new ArgumentException("Invalid doctor id");

            if (dto.PatientId <= 0)
                throw new ArgumentException("Invalid patient id");
        }

        

        public async Task<SessionResponseDTO?> GetSessionByIdAsync(string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                throw new ArgumentException("Invalid Session Id");

            return await _sessionRepository.GetSessionByIdAsync(sessionId);
        }

        public async Task<JoinVoiceSessionResponseDTO?> JoinVoiceSessionAsync(JoinVoiceSessionDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.SessionId))
                throw new ArgumentException("SessionId is required");

            if (dto.PatientId <= 0)
                throw new ArgumentException("Invalid PatientId");

            return await _sessionRepository.JoinVoiceSessionAsync(dto);
        }
        public async Task<List<SessionResponseDTO>> GetSessionsByPatientIdAsync(int patientId)
        {
            if (patientId <= 0)
                throw new ArgumentException("Invalid patient id");

            return await _sessionRepository.GetSessionsByPatientIdAsync(patientId);
        }
    }
}