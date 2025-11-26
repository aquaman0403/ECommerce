using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Attributes.Shared;
using MediatR;

namespace ECommerce.Application.Features.Attributes.Commands.UpdateAttribute;

public class UpdateAttributeCommand : CreateUpdateAttributeRequest, IRequest<AttributeDto>
{
    public Guid Id { get; set; } // ID lấy từ URL
}