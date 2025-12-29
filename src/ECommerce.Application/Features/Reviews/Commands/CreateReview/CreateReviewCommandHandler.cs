using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands.CreateReview;

public class CreateReviewCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IMapper mapper)
    : IRequestHandler<CreateReviewCommand, ReviewDto>
{
    public async Task<ReviewDto> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new UnauthorizedException("Vui lòng đăng nhập.");

        // Check product exists
        var product = await unitOfWork.Products.GetByIdAsync(request.ProductId)
            ?? throw new NotFoundException(nameof(Product), request.ProductId);

        // Check user hasn't reviewed this product yet
        var hasReviewed = await unitOfWork.Reviews.HasUserReviewedAsync(userId, request.ProductId);
        if (hasReviewed)
        {
            throw new ConflictException("Bạn đã đánh giá sản phẩm này rồi.");
        }

        // REQUIRED: Check user has purchased and received this product
        var orders = await unitOfWork.Orders.GetOrdersByUserIdAsync(userId);
        var purchasedOrder = orders.FirstOrDefault(o =>
            o.Status == OrderStatus.Delivered &&
            o.OrderItems.Any(oi => oi.Sku.ProductId == request.ProductId));

        if (purchasedOrder == null)
        {
            throw new ValidationException(new[] { "Bạn cần mua và nhận sản phẩm này trước khi đánh giá." });
        }

        var review = new Review
        {
            UserId = userId,
            ProductId = request.ProductId,
            OrderId = purchasedOrder.Id,
            Rating = request.Rating,
            Title = request.Title,
            Content = request.Content,
            ImageUrls = request.ImageUrls != null && request.ImageUrls.Count > 0
                ? string.Join("|", request.ImageUrls)
                : null
        };

        await unitOfWork.Reviews.AddAsync(review);
        await unitOfWork.CompleteAsync(cancellationToken);

        // Reload with includes for mapping
        var savedReview = await unitOfWork.Reviews.GetByUserAndProductAsync(userId, request.ProductId);
        return mapper.Map<ReviewDto>(savedReview);
    }
}
