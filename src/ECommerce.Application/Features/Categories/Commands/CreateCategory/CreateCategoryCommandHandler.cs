using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using MediatR;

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

        var category = mapper.Map<Category>(request);
        await unitOfWork.Categories.AddAsync(category);
        await unitOfWork.CompleteAsync(cancellationToken);

        return mapper.Map<CategoryDto>(category);
    }
}