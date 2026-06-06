using EhkiHealth.BusinessLayer.DTO.Sessions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface ISessionRepository
    {
        Task<string> CreateIndividualSessionAsync(CreateIndividualSessionDTO dto);      

        Task<SessionResponseDTO?> GetSessionByCodeAsync(string sessionCode);

        Task<SessionResponseDTO?> GetSessionByIdAsync(string sessionId);

        Task<int> StartSessionAsync(string sessionId);

        Task<int> EndSessionAsync(string sessionId, string reason);



        Task<JoinVoiceSessionResponseDTO?> JoinVoiceSessionAsync(JoinVoiceSessionDTO dto);
        Task<List<SessionResponseDTO>> GetSessionsByPatientIdAsync(int patientId);

    }
}
