using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.Utils;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        if (!await unitOfWork.Categories.IsNameUniqueAsync(request.Name))
        {
            throw new BadRequestException($"Danh mục với tên '{request.Name}' đã tồn tại", ErrorCodes.BadRequest);
        }

        var baseSlug = UrlSlugger.GenerateSlug(request.Name);
        var finalSlug = baseSlug;
        var cnt = 1;
        while (await unitOfWork.Categories.GetQueryable()
                   .AnyAsync(c => c.Slug == finalSlug, cancellationToken: cancellationToken))
        {
            finalSlug = $"{baseSlug}-{cnt}";
            cnt++;
        }

        var category = mapper.Map<Category>(request);
        category.Slug = finalSlug;
        await unitOfWork.Categories.AddAsync(category);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<CategoryDto>(category);
    }
}