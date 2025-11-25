using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Categories.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommand : CreateUpdateCategoryRequest, IRequest<CategoryDto>
{
    public Guid Id { get; set; }
}