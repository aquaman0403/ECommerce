using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Logout;

public record LogoutCommand : IRequest<Unit>;
