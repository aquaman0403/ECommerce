using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetRootCategories;

public class GetRootCategoriesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetRootCategoriesQuery, List<CategoryDto>>
{
    public async Task<List<CategoryDto>> Handle(GetRootCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await unitOfWork.Categories.GetRootCategoriesAsync();
        return mapper.Map<List<CategoryDto>>(categories);
    }
}