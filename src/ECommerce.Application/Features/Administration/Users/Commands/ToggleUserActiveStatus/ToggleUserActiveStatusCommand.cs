using MediatR;

namespace ECommerce.Application.Features.Administration.Users.Commands.ToggleUserActiveStatus;

public class ToggleUserActiveStatusCommand : IRequest<bool>
{
    public Guid UserId { get; set; }
}