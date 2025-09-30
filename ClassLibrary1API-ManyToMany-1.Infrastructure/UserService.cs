using API_ManyToMany_1.Application;

using API_ManyToMany_1.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1API_ManyToMany_1.Infrastructure
{
    public class UserService 
    {
        private readonly UserRepository  _userrepo;
        public UserService(UserRepository userrepo) 
        {
              _userrepo = userrepo;
        }

        public async Task<IEnumerable<User>> GetAllUser()
        {
            return await _userrepo.GetAll();
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _userrepo.GetById(id);
        }

        public async Task<User?> AddUser(User entity)
        {
            return await _userrepo.Add(entity);
        }

        public async Task UpdateUser(int id, User entity)
        {
            await _userrepo.Update(id, entity);
        }

        public async Task<IEnumerable<Post>> GetPostbyuser(string uname)
        {
            return await _userrepo.GetPostbyuser(uname);
        }
        public async Task<UserPost> AddUserPost(int userid, int postid, bool isauthor)
        {
            return await _userrepo.AddUserPosts(userid, postid, isauthor);
        }
        public async Task<Post> Addpostwthuser(Post post, string username)
        {
            return await _userrepo.Addpostwithuser(post, username);
        }
        public async Task<IEnumerable<Post>> GetPosttitle(string title)
        {
            return await _userrepo.GetPostbyTitle(title);
        }
    }
}
