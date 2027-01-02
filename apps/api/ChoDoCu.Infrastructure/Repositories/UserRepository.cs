using ChoDoCu.Application.Interfaces.Repositories;
using ChoDoCu.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DomainUser = ChoDoCu.Domain.Entities.User;
using PersistenceUser = ChoDoCu.Infrastructure.Persistence.Entities.User;

namespace ChoDoCu.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    private DomainUser? _pendingDomainUser;
    private PersistenceUser? _pendingPersistenceUser;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DomainUser?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
        return user is null ? null : MapToDomain(user);
    }

    public async Task AddAsync(DomainUser user, CancellationToken ct = default)
    {
        var persistenceUser = new PersistenceUser
        {
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            PasswordHash = user.PasswordHash,
            AvatarUrl = user.AvatarUrl,
            Role = user.Role,
            Status = user.Status,
            CreatedAt = user.CreatedAt
        };

        await _db.Users.AddAsync(persistenceUser, ct);
        _pendingDomainUser = user;
        _pendingPersistenceUser = persistenceUser;
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _db.SaveChangesAsync(ct);

        if (_pendingDomainUser is not null && _pendingPersistenceUser is not null)
        {
            _pendingDomainUser.Id = _pendingPersistenceUser.Id;
            _pendingDomainUser = null;
            _pendingPersistenceUser = null;
        }
    }

    private static DomainUser MapToDomain(PersistenceUser user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Phone = user.Phone,
        PasswordHash = user.PasswordHash,
        AvatarUrl = user.AvatarUrl,
        Role = user.Role,
        Status = user.Status,
        CreatedAt = user.CreatedAt
    };
}

