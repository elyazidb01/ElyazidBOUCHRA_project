using Microsoft.AspNetCore.Identity;

namespace ElyazidBOUCHRA_MVC.entities
{
    public class User : IdentityUser
    {
        //public int Id { get; set; }
        public string NomComplet { get; set; } = "";
        public string? Adresse { get; set; } = "";
        public string? Telephone { get; set; } = "";
        /**
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";**/
    }
}
