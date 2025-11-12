using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Administration.Users.Queries.GetUserById;

public class GetUserByIdQuery : IRequest<UserDto>
{
    public Guid UserId { get; set; }
}