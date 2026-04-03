using Booking.RoomService.Application.Dtos;
using Booking.RoomService.Application.Features.Room;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Booking.RoomService.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoomController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] CreateRoomDto roomDto, ISender sender)
        {
            var command = new CreateRoomCommand(roomDto);
            var result = await sender.Send(command);
            return CreatedAtAction(nameof(GetRoom), new { id = result }, null);

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoom(Guid id, ISender sender)
        {
            throw new NotImplementedException();
        }
    }
}
