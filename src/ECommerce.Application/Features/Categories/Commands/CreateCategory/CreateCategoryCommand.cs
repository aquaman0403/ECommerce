using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Features.Categories.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryCommand : CreateUpdateCategoryRequest, IRequest<CategoryDto>;
