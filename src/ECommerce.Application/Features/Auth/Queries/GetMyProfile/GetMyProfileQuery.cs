using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Auth.Queries.GetMyProfile;

public class GetMyProfileQuery : IRequest<UserDto>
{
}