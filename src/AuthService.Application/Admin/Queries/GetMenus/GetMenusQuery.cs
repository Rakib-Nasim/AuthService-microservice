using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Queries.GetMenus;

public record GetMenusQuery : IRequest<List<Menu>>;

public class GetMenusQueryHandler : IRequestHandler<GetMenusQuery, List<Menu>>
{
    private readonly IApplicationDbContext _context;

    public GetMenusQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Menu>> Handle(GetMenusQuery request, CancellationToken cancellationToken)
    {
        return await _context.Menus
            .Where(m => m.RowStatus != false)
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);
    }
}
