using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetSubCategories;

public class GetSubCategoriesQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper
) : IRequestHandler<GetSubCategoriesQuery, List<CategoryDto>>
{
    public async Task<List<CategoryDto>> Handle(GetSubCategoriesQuery request, CancellationToken cancellationToken)
    {
        var subcategories = await unitOfWork.Categories.GetSubCategoriesAsync(request.ParentId);
        return mapper.Map<List<CategoryDto>>(subcategories);
    }
}