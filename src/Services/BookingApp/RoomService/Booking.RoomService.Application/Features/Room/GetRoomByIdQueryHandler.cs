using Booking.BuildingBlocks.Core.CQRS;
using Booking.RoomService.Application.Dtos;
using BookingRoomService.Infrastructure.Persistence;
using MapsterMapper;

namespace Booking.RoomService.Application.Features.Room
{
    public record GetRoomByIdQuery(Guid Id) : IQuery<RoomDto>;
    public class GetRoomByIdQueryHandler(RoomServiceDbContext _context, IMapper _mapper) : IQueryHandler<GetRoomByIdQuery, RoomDto>
    {
        public async  Task<RoomDto> Handle(GetRoomByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _context.Rooms.FindAsync(new object[] { request.Id }, cancellationToken);
            if (entity == null)
            {
                throw new ArgumentException("Room not found.");
            }

            return _mapper.Map<RoomDto>(entity);
        }
    }
}
