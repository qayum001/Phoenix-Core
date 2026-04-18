using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;

namespace Phoenix.Core.Domain.Users;

public class User : BaseEntity
{
    public Email Email { get; init; }
    public TextValue Password { get; private set; }
    public TextValue Login { get; private set; }
    public TextValue Name { get; private set; }
    public TextValue Surname { get; private set; }
    public TextValue Role { get; private set; }
    public PhoneNumber Phone { get; private set; }
    public bool IsDutyCertified { get; private set; }
    
    private User(Guid id) : base(id) {}
    public User(Guid id, string email, string password, string login, string name,
        string surname, string role, string phone, bool isDutyCertified) : base(id)
    {
        Email = new (email);
        Password = new(password);
        Login = new(login);
        Name = new(name);
        Surname = new(surname);
        Role = new(role);
        Phone = new(phone);
        IsDutyCertified = isDutyCertified;
    }
}