using AutoMapper;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Administration.Users.Queries.GetUsersWithPagination;

public class GetUsersWithPaginationQueryHandler(UserManager<AppUser> userManager, IMapper mapper)
    : IRequestHandler<GetUsersWithPaginationQuery, PagedResult<UserDto>>
{
    public async Task<PagedResult<UserDto>> Handle(GetUsersWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        var query = userManager.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var upperKeyword = request.Keyword.ToUpper();
            query = query.Where(u =>
                (u.FirstName.ToUpper().Contains(upperKeyword)) ||
                (u.LastName.ToUpper().Contains(upperKeyword)) ||
                (u.Email != null && u.Email.ToUpper().Contains(upperKeyword)) ||
                (u.UserName != null && u.UserName.ToUpper().Contains(upperKeyword)));
        }

        var totalItems = await query.CountAsync(cancellationToken);

        List<AppUser> usersOnPage;
        if (request.PageSize.HasValue)
        {
            usersOnPage = await query
                .OrderBy(u => u.FirstName)
                .Skip((request.PageNumber - 1) * request.PageSize.Value)
                .Take(request.PageSize.Value)
                .ToListAsync(cancellationToken);
        }
        else
        {
            usersOnPage = await query.OrderBy(u => u.FirstName).ToListAsync(cancellationToken);
        }

        var userDtoList = new List<UserDto>();
        foreach (var user in usersOnPage)
        {
            var userDto = mapper.Map<UserDto>(user);
            userDto.Roles = (await userManager.GetRolesAsync(user)).ToList();
            userDtoList.Add(userDto);
        }
        
        return new PagedResult<UserDto>(userDtoList, totalItems, request.PageNumber, request.PageSize);
    }
}