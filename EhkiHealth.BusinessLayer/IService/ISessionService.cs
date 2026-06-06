using EhkiHealth.BusinessLayer.DTO.Sessions;

public interface ISessionService
{
    Task<string> CreateIndividualSessionAsync(CreateIndividualSessionDTO createIndividualSessionDTO);

    

    

    Task<SessionResponseDTO?> GetSessionByCodeAsync(string sessionCode);

    Task<SessionResponseDTO?> GetSessionByIdAsync(string sessionId);

    Task<int> StartSessionAsync(string sessionId);

    Task<int> EndSessionAsync(string sessionId, string reason);

    Task<JoinVoiceSessionResponseDTO?> JoinVoiceSessionAsync(JoinVoiceSessionDTO dto);
    Task<List<SessionResponseDTO>> GetSessionsByPatientIdAsync(int patientId);
}