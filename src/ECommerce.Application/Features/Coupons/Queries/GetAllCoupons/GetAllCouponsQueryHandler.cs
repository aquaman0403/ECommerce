using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Coupons.Queries.GetAllCoupons;

public class GetAllCouponsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetAllCouponsQuery, List<CouponDto>>
{
    public async Task<List<CouponDto>> Handle(GetAllCouponsQuery request, CancellationToken cancellationToken)
    {
        var query = unitOfWork.Coupons.GetQueryable();

        if (request.OnlyActive == true)
        {
            query = query.Where(c => c.IsActive);
        }

        var coupons = await query.OrderBy(c => c.Code).ToListAsync(cancellationToken);

        return mapper.Map<List<CouponDto>>(coupons);
    }
}