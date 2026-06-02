using Tutorial10.Models;

namespace Tutorial10.Data;

public interface IUserRepository
{
    Task<IReadOnlyList<AppUser>> GetUsersAsync();

    Task<AppUser?> GetUserByEmailAsync(string email);

    Task<AppUser?> GetUserByIdAsync(Guid id);

    Task<bool> CreateUserAsync(AppUser user);

    Task<IReadOnlyList<UserNote>> GetNotesForUserAsync(Guid appUserId);

    Task AddNoteAsync(UserNote note);
}
