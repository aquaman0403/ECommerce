using MediatR;

namespace ECommerce.Application.Features.Administration.Users.Commands.DeleteUser;

public class DeleteUserCommand : IRequest
{
    public Guid UserId { get; set; }
}