using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Booking.BuildingBlocks.Core.CQRS
{
    public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, TResponse> where TQuery : IQuery<TResponse>
    {
    }
}
