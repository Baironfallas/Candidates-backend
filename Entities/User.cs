using static System.Net.Mime.MediaTypeNames;

namespace Entities;

public class User
{
    public int UserId { get; set; }
    public string Name { get; set; } 

    public string Surname { get; set; }
    public string Email { get; set; }

    public string Password { get; set; }

    //relaciones

    public int RoleId { get; set; }

    public Role Role { get; set; }


    public virtual ICollection<UserHability> UserHabilities { get; set; } = new List<UserHability>();
    public virtual ICollection<UserJobOffer> UserJobOffers { get; set; } = new List<UserJobOffer>();
}
