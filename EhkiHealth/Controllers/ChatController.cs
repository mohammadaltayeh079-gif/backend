using EhkiHealth.BusinessLayer.DTO.ChatRoom;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EhkiHealth.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost("open")]
        public async Task<IActionResult> OpenChat([FromBody] CreateChatRoomDTO dto)
        {
            var roomId = await _chatService.CreateRoomAsync(dto);

            return Ok(new
            {
                roomId = roomId
            });
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult> GetDoctorChats(int doctorId)
        {
            var result = await _chatService.GetUserRoomsAsync(doctorId, "Doctor");
            return Ok(result);
        }

        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetPatientChats(int patientId)
        {
            var result = await _chatService.GetUserRoomsAsync(patientId, "Patient");
            return Ok(result);
        }

        [HttpPost("{roomId}/messages")]
        public async Task<IActionResult> SendMessage(
            int roomId,
            [FromBody] SendMessageDTO dto)
        {
            dto.RoomId = roomId;

            var result = await _chatService.SendMessageAsync(dto);
            return Ok(result);
        }

        [HttpGet("{roomId}/messages")]
        public async Task<IActionResult> GetMessages(int roomId)
        {
            var result = await _chatService.GetMessagesAsync(roomId);
            return Ok(result);
        }

        [HttpGet("user-rooms")]
        public async Task<IActionResult> GetUserRooms(int userId, string userType)
        {
            var result = await _chatService.GetUserRoomsAsync(userId, userType);
            return Ok(result);
        }
    }
}