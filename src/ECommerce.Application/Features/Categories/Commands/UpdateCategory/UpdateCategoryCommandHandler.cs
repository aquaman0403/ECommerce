using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Common;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.Utils;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateCategoryCommand, CategoryDto>
{
    public async Task<CategoryDto> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await unitOfWork.Categories.GetByIdAsync(request.Id);
        if (category == null)
        {
            throw new NotFoundException(nameof(CategoryDto), request.Id);
        }

        if (!await unitOfWork.Categories.IsNameUniqueAsync(request.Name, request.Id))
        {
            throw new BadRequestException($"Danh mục với tên '{request.Name}' đã tồn tại.", ErrorCodes.BadRequest); 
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
        
        mapper.Map(request, category);
        category.Slug = finalSlug;
        
        unitOfWork.Categories.Update(category);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<CategoryDto>(category);
    }
}