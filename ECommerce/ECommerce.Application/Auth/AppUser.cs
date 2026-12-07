using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace ECommerce.Application.Auth;

public record AppUser(int Id, string Email, string Password, string FullName, DateOnly BirthDate, string[] Roles);

public class AppRoles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";

}

public class InMemoryUsers
{
    private readonly ConcurrentDictionary<string, AppUser> _users = new();

    public int LastId { get => _users.Max(u=>u.Value.Id); }
    public InMemoryUsers()
    {
        Add(new AppUser(1,"admin@shop.local","Pass123!","Yönetici",new DateOnly(1980,1,1), [AppRoles.Admin]));
        Add(new AppUser(2,"filiz@shop.local","Pass123!","Filiz Ercan",new DateOnly(1990,1,1), [AppRoles.Customer]));
        Add(new AppUser(3,"can@shop.local","Pass123!","Can Demir",new DateOnly(2010,1,1), [AppRoles.Customer]));

    
    }

    public AppUser? FindByEmail(string email) => _users.TryGetValue(email.Trim(),out var user) ? user : null;

    public void Add(AppUser appUser)
    {
        if (!_users.TryAdd(appUser.Email.Trim(), appUser))
        {
            throw new ArgumentException("Bu kullanıcı zaten var");          
        }

    }
}