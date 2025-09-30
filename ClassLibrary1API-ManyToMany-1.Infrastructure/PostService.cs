using API_ManyToMany_1.Application;
using API_ManyToMany_1.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1API_ManyToMany_1.Infrastructure
{
    public class PostService
    {
        private readonly IUserPost<Post, int> _postrepo;

        public PostService(IUserPost<Post, int> postrepo)
        {
            _postrepo = postrepo;
        }

        public async Task<IEnumerable<Post>> GetAllPost()
        {
            return await _postrepo.GetAll();
        }
        public async Task<Post?> GetPostById(int id)
        {
            return await _postrepo.GetById(id);
        }
        public async Task<Post?> AddPost(Post post)
        {
            return await _postrepo.Add(post);
        }
        public async Task UpdatePost(int id, Post post)
        {
            await _postrepo.Update(id, post);
        }


    }
}
