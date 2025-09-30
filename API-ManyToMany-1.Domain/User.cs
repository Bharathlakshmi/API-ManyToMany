using System.ComponentModel.DataAnnotations;

namespace API_ManyToMany_1.Domain
{
    public class User
    {
        public int UserId {  get; set; }
        public string UserName { get; set; }
        [EmailAddress]
        public string Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now; 

        public ICollection<UserPost>? userposts { get; set; }

    }
}
