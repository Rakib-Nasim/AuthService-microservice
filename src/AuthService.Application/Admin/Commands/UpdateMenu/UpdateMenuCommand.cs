using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Commands.UpdateMenu;

public record UpdateMenuCommand(Guid Id, string Name, string Path, string? Icon, string? Description, int Order, Guid? ParentId, string CurrentUserId) : IRequest<bool>;

public class UpdateMenuCommandHandler : IRequestHandler<UpdateMenuCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateMenuCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await _context.Menus
            .FirstOrDefaultAsync(m => m.Id == request.Id && m.RowStatus != false, cancellationToken);

        if (menu == null)
        {
            return false;
        }

        menu.Name = request.Name;
        menu.Path = request.Path;
        menu.Icon = request.Icon;
        menu.Description = request.Description;
        menu.Order = request.Order;
        menu.ParentId = request.ParentId;
        menu.UpdatedBy = request.CurrentUserId;
        menu.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
