using System.Text.Json;
using Tutorial10.Models;

namespace Tutorial10.Data;

public class JsonUserRepository : IUserRepository
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public JsonUserRepository(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "App_Data", "user-panel.json");
    }

    public async Task<IReadOnlyList<AppUser>> GetUsersAsync()
    {
        await _semaphore.WaitAsync();

        try
        {
            var store = await LoadAsync();
            return store.Users
                .OrderBy(user => user.Email)
                .ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<AppUser?> GetUserByEmailAsync(string email)
    {
        await _semaphore.WaitAsync();

        try
        {
            var store = await LoadAsync();
            return store.Users.FirstOrDefault(user => string.Equals(user.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<AppUser?> GetUserByIdAsync(Guid id)
    {
        await _semaphore.WaitAsync();

        try
        {
            var store = await LoadAsync();
            return store.Users.FirstOrDefault(user => user.Id == id);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<bool> CreateUserAsync(AppUser user)
    {
        await _semaphore.WaitAsync();

        try
        {
            var store = await LoadAsync();

            if (store.Users.Any(existing => string.Equals(existing.Email, user.Email.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            user.Email = user.Email.Trim();
            user.CreatedAt = user.CreatedAt == default ? DateTimeOffset.UtcNow : user.CreatedAt;
            user.Id = user.Id == Guid.Empty ? Guid.NewGuid() : user.Id;
            store.Users.Add(user);

            await SaveAsync(store);
            return true;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<IReadOnlyList<UserNote>> GetNotesForUserAsync(Guid appUserId)
    {
        await _semaphore.WaitAsync();

        try
        {
            var store = await LoadAsync();
            return store.Notes
                .Where(note => note.AppUserId == appUserId)
                .OrderByDescending(note => note.CreatedAt)
                .ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task AddNoteAsync(UserNote note)
    {
        await _semaphore.WaitAsync();

        try
        {
            var store = await LoadAsync();
            note.Id = note.Id == Guid.Empty ? Guid.NewGuid() : note.Id;
            note.CreatedAt = note.CreatedAt == default ? DateTimeOffset.UtcNow : note.CreatedAt;
            store.Notes.Add(note);
            await SaveAsync(store);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task<UserPanelStore> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new UserPanelStore();
        }

        var json = await File.ReadAllTextAsync(_filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new UserPanelStore();
        }

        return JsonSerializer.Deserialize<UserPanelStore>(json, _jsonOptions) ?? new UserPanelStore();
    }

    private async Task SaveAsync(UserPanelStore store)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(store, _jsonOptions));
    }

    private class UserPanelStore
    {
        public List<AppUser> Users { get; set; } = [];

        public List<UserNote> Notes { get; set; } = [];
    }
}
