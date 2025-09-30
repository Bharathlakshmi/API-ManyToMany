using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_ManyToMany_1.Domain
{
    public class Post
    {
        public int PostId { get; set; }
        public string Title { get; set; }

        public string Content { get; set; }

        public DateTime PostedOn { get; set; }= DateTime.Now;

        public ICollection<UserPost>? Userposts { get; set; }
    }
}
