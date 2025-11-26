using System.ComponentModel.DataAnnotations;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Attributes.Shared;
using MediatR;

namespace ECommerce.Application.Features.Attributes.Commands.CreateAttribute;

public class CreateAttributeCommand : CreateUpdateAttributeRequest, IRequest<AttributeDto>
{
   
}