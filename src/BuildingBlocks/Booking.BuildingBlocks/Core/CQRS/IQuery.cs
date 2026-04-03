using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.BuildingBlocks.Core.CQRS
{
    public interface IQuery<TResponse> : ICommand<TResponse>
    {
    }
}
