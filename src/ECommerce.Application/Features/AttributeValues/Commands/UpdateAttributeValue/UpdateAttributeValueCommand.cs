using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.AttributeValues.Shared;
using MediatR;

namespace ECommerce.Application.Features.AttributeValues.Commands.UpdateAttributeValue;

public class UpdateAttributeValueCommand : CreateUpdateAttributeValueRequest, IRequest<AttributeValueDto>
{
    public Guid Id { get; set; } // ID lấy từ URL
}