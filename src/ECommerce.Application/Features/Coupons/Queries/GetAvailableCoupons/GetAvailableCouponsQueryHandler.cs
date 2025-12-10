using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Coupons.Queries.GetAvailableCoupons;

public class GetAvailableCouponsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    : IRequestHandler<GetAvailableCouponsQuery, List<CouponDto>>
{
    public async Task<List<CouponDto>> Handle(GetAvailableCouponsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new UnauthorizedException("Vui lòng đăng nhập!");
        var now = DateTime.UtcNow;

        var query = unitOfWork.Coupons.GetQueryable()
            .Where(c => c.IsActive)
            .Where(c => c.StartDate <= now && now <= c.EndDate)
            .Where(c => c.UsedCount <= c.UsageLimit);

        // Lọc theo MinOrderAmount nếu có
        if (request.OrderAmount.HasValue)
        {
            query = query.Where(c => c.MinOrderAmount <= request.OrderAmount.Value);
        }

        var allCoupons = await query.ToListAsync(cancellationToken);
        var result = new List<Coupon>();

        foreach (var coupon in allCoupons)
        {
            var isEligible = coupon.CouponType switch
            {
                CouponType.Public => true,
                CouponType.UserSpecific => await IsUserSpecificCouponAvailable(coupon.Id, userId, cancellationToken),
                CouponType.FirstTimeBuyer => await IsFirstTimeBuyer(userId, cancellationToken),
                _ => false
            };

            if (isEligible)
            {
                result.Add(coupon);
            }
        }

        return mapper.Map<List<CouponDto>>(result.OrderBy(c => c.Code));
    }

    private async Task<bool> IsUserSpecificCouponAvailable(Guid couponId, Guid? userId, CancellationToken cancellationToken)
    {
        if (!userId.HasValue) return false;
        
        // Kiểm tra user có trong danh sách được gán mã và còn lượt dùng
        return await unitOfWork.Coupons.GetQueryable()
            .Where(c => c.Id == couponId)
            .SelectMany(c => c.UserCoupons)
            .AnyAsync(uc => uc.UserId == userId.Value && (uc.MaxUsagePerUser == null || uc.UsedCount < uc.MaxUsagePerUser), cancellationToken);
    }
    
    private static async Task<bool> IsFirstTimeBuyer(Guid? userId, CancellationToken cancellationToken)
    {
        return userId.HasValue;
    }
}