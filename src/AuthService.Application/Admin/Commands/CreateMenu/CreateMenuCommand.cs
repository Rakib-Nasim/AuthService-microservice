using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using MediatR;

namespace AuthService.Application.Admin.Commands.CreateMenu;

public record CreateMenuCommand(string Name, string Path, string CurrentUserId) : IRequest<Guid>;

public class CreateMenuCommandHandler : IRequestHandler<CreateMenuCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateMenuCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = new Menu
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Path = request.Path,
            CreatedBy = request.CurrentUserId,
            CreatedAt = DateTime.UtcNow,
            RowStatus = true,
            Status = true
        };

        _context.Menus.Add(menu);
        await _context.SaveChangesAsync(cancellationToken);

        return menu.Id;
    }
}
