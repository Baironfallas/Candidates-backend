

namespace Entities;

public class Role
{
    public int RoleId { get; set; }

    public string Name { get; set; }

    //rekaciones

    public ICollection<User> users { get; set; }
}
