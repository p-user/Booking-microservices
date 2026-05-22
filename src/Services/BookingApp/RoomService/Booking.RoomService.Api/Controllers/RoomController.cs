using Booking.RoomService.Application.Dtos;
using Booking.RoomService.Application.Features.Maintenance;
using Booking.RoomService.Application.Features.Room;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Booking.RoomService.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Tags("Room")]
    public class RoomController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] CreateRoomDto roomDto, ISender sender)
        {
            var command = new CreateRoomCommand(roomDto);
            var result = await sender.Send(command);
            return CreatedAtAction(nameof(GetRoom), new { id = result }, null);

        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom([FromRoute] Guid id, [FromBody] UpdateRoomDto roomDto, ISender sender)
        {
            var command = new UpdateRoomCommand(id, roomDto);
            var result = await sender.Send(command);
            return NoContent();

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoom(Guid id, ISender sender)
        {
            var query = new GetRoomByIdQuery(id);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(Guid id, ISender sender)
        {
            var command = new DeleteRoomCommand(id);
            await sender.Send(command);
            return NoContent();
        }


        [HttpPost("{id}/schedule-cleaning")]
        public async Task<IActionResult> ScheduleCleaning(Guid id, [FromBody] CleaningRequestDto req, ISender sender)
        {
            req.RoomId = id;
            var command = new ScheduleCleaningCommand(req);
            var result = await sender.Send(command);
            return CreatedAtAction(nameof(RetriveMaintenaceLogs), new { id = req.RoomId }, null);
        }


        [HttpPost("{id}/schedule-repair")]
        public async Task<IActionResult> ScheduleRepair(Guid id, [FromBody] RepairRequestDto req, ISender sender)
        {
            req.RoomId = id;
            var command = new ScheduleRepairCommand(req);
            var result = await sender.Send(command);
            return CreatedAtAction(nameof(RetriveMaintenaceLogs), new { id = req.RoomId }, null);
        }


        [HttpPost("{id}/schedule-deepcleaning")]
        public async Task<IActionResult> ScheduleDeepCleaning(Guid id, [FromBody] DeepCleaningRequestDto req, ISender sender)
        {
            req.RoomId = id;
            var command = new ScheduleDeepCleaningCommand(req);
            var result = await sender.Send(command);
            return CreatedAtAction(nameof(RetriveMaintenaceLogs), new { id = req.RoomId }, null);
        }


        [HttpGet("{id}/maintenance-logs")]
        public async Task<IActionResult> RetriveMaintenaceLogs(Guid id, ISender sender)
        {
            var query = new GetMaintenanceLogsByRoomIdQuery(id);
            var result = await sender.Send(query);
            return Ok(result);
        }



        [HttpPost("{id}/maintenance-logs/{logId}")]
        public async Task<IActionResult> UpdateMaintenanceStatus(Guid id, Guid logId, [FromBody] UpdateMaintenanceStatusDto req, ISender sender)
        {
            req.logId = logId;
            var command = new UpdateMaintenanceStatusCommand(req);
            var result = await sender.Send(command);
            return CreatedAtAction(nameof(RetriveMaintenaceLogs), new { id = req.logId }, null);
        }



    }
}
