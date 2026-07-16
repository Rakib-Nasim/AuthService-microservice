using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Queries.GetMenus;

public record GetMenusQuery : IRequest<List<MenuDto>>;

public class GetMenusQueryHandler : IRequestHandler<GetMenusQuery, List<MenuDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMenusQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MenuDto>> Handle(GetMenusQuery request, CancellationToken cancellationToken)
    {
        var allMenus = await _context.Menus
            .AsNoTracking()
            .Where(m => m.RowStatus != false)
            .OrderBy(m => m.Order)
            .ThenBy(m => m.Name)
            .ToListAsync(cancellationToken);

        var menuDtos = allMenus.Select(m => new MenuDto
        {
            Id = m.Id,
            Name = m.Name,
            Path = m.Path,
            Icon = m.Icon,
            Description = m.Description,
            Order = m.Order,
            ParentId = m.ParentId
        }).ToList();

        // Build the tree
        var menuDictionary = menuDtos.ToDictionary(m => m.Id);
        var rootMenus = new List<MenuDto>();

        foreach (var menu in menuDtos)
        {
            if (menu.ParentId.HasValue && menuDictionary.TryGetValue(menu.ParentId.Value, out var parent))
            {
                parent.Children.Add(menu);
            }
            else
            {
                rootMenus.Add(menu);
            }
        }

        return rootMenus;
    }
}
