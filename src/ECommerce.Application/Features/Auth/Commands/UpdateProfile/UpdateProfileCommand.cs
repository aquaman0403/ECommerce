using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.UpdateProfile;

public class UpdateProfileCommand : IRequest<UserDto>
{
    [MaxLength(150, ErrorMessage = "Họ không được vượt quá 150 ký tự")]
    public string? FirstName { get; set; }

    [MaxLength(150, ErrorMessage = "Tên không được vượt quá 150 ký tự")]
    public string? LastName { get; set; }

    [MaxLength(255)] public string? Avatar { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }

    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    public string? PhoneNumber { get; set; }
}
