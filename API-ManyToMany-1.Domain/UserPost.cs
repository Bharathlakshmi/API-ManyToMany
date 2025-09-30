using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_ManyToMany_1.Domain
{
     public class UserPost
    {
        public int UserId { get; set; }

        public User user { get; set; }

        public int PostId { get; set; }

        public Post post {  get; set; }

        public bool IsAuther {  get; set; }
    }
}
