using ECommerce.Application.Common.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Brands.Queries.GetBrandBySlug;

public class GetBrandBySlugQuery : IRequest<BrandDto>
{
    public string Slug { get; set; } = string.Empty;
}
