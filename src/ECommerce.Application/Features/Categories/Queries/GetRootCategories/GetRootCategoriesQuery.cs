using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetRootCategories;

public class GetRootCategoriesQuery : IRequest<List<CategoryDto>>
{
    
}