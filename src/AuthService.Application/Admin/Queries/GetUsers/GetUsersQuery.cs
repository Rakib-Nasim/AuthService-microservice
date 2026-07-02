using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Queries.GetUsers;

public record GetUsersQuery : IRequest<List<UserDto>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return await _context.Users
            .Where(u => u.RowStatus != false)
            .OrderBy(u => u.Username)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                CreatedBy = u.CreatedBy,
                CreatedAt = u.CreatedAt,
                UpdatedBy = u.UpdatedBy,
                UpdatedAt = u.UpdatedAt,
                Status = u.Status
            })
            .ToListAsync(cancellationToken);
    }
}
