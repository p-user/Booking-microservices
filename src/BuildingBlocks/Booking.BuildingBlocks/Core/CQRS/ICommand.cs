using MediatR;

namespace Booking.BuildingBlocks.Core.CQRS
{
    public interface ICommand :IRequest
    {
    }
    public interface ICommand<T> : IRequest<T>
    {
    }


}
