using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoryBySlug;

public class GetCategoryBySlugQuery : IRequest<CategoryDto>
{
    public string Slug { get; set; } = string.Empty;
}