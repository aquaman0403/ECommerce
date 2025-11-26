using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.AttributeValues.Shared;
using MediatR;

namespace ECommerce.Application.Features.AttributeValues.Commands.CreateAttributeValue;

public class CreateAttributeValueCommand : CreateUpdateAttributeValueRequest, IRequest<AttributeValueDto>
{
    public Guid AttributeId { get; set; } // ID cha lấy từ URL
}