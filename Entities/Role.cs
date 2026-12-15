using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Role
{
    public const int CandidateId = 1;
    public const int AdminId = 2;
    public const string Admin = "Admin";

    public int RoleId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
}
