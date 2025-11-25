using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetSubCategories;

public class GetSubCategoriesQuery : IRequest<List<CategoryDto>>
{
    public Guid ParentId { get; set; }
}