using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Commands.DeleteMenu;

public record DeleteMenuCommand(Guid Id, string CurrentUserId) : IRequest<bool>;

public class DeleteMenuCommandHandler : IRequestHandler<DeleteMenuCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteMenuCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await _context.Menus
            .FirstOrDefaultAsync(m => m.Id == request.Id && m.RowStatus != false, cancellationToken);

        if (menu == null)
        {
            return false;
        }

        menu.RowStatus = false; // Soft Delete
        menu.UpdatedBy = request.CurrentUserId;
        menu.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
