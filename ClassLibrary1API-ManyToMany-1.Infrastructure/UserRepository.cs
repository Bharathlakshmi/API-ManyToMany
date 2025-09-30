using API_ManyToMany_1.Application;
using API_ManyToMany_1.Data;
using API_ManyToMany_1.Domain;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary1API_ManyToMany_1.Infrastructure
{

    //Interface - Repository  - Service - Controller (Reverse of it during execution)
    public class UserRepository : IUserPost<User, int>, IUser
    {
        private readonly UserPostContext _cont;

        public UserRepository(UserPostContext cont)
            { _cont = cont; }
        public async Task<IEnumerable<User>> GetAll()
        {
            return await _cont.Users.Include(up => up.userposts!).ThenInclude(u=>u.post).ToListAsync();
        }

        public async Task<User?> GetById(int id)
        {
           return await _cont.Users.FirstOrDefaultAsync(x=>x.UserId==id) ?? throw new KeyNotFoundException();   
        }

        public async Task<User?> Add(User entity)
        {
            await _cont.Users.AddAsync(entity);
            await _cont.SaveChangesAsync();
            return entity;
        }

        public async Task Update(int id, User entity)
        {

            if(id != entity.UserId) throw new ArgumentException("Id mismatch");

            _cont.Users.Update(entity);
            await _cont.SaveChangesAsync();
        }

        public async Task<IEnumerable<Post>> GetPostbyuser(string uname)
        {
            var query = from u in _cont.Users
                        where u.UserName == uname
                        join up in _cont.UserPosts on u.UserId equals up.UserId
                        join p in _cont.Posts on up.PostId equals p.PostId
                        select p;

            return await query.Include(p => p.Userposts).ToListAsync();
        }

        public async Task<UserPost> AddUserPosts(int userid, int postid, bool isauthor)
        {
            var userExists = await _cont.Users.AnyAsync(u => u.UserId == userid);
            var postExists = await _cont.Posts.AnyAsync(p => p.PostId == postid);

            if (!userExists || !postExists)
                throw new KeyNotFoundException("User or Post not found");

            var existing = await _cont.UserPosts.FindAsync(userid, postid);
            if (existing is not null)
            {
                existing.IsAuther = isauthor;
                await _cont.SaveChangesAsync();
                return existing;
            }
            var link = new UserPost
            {
                UserId = userid,
                PostId = postid,
                IsAuther = isauthor
            };
            _cont.UserPosts.Add(link);
            await _cont.SaveChangesAsync();
            return link;
        }
        public async Task<IEnumerable<Post>> GetPostbyTitle(string title)
        {
            return await _cont.Posts.Where(x => x.Title.ToLower().Contains(title.ToLower())).ToListAsync();
        }
        public async Task<Post> Addpostwithuser(Post post, string username)
        {
            User user = await _cont.Users.FirstOrDefaultAsync(u => u.UserName == username) ?? throw new KeyNotFoundException("Username doesnot exist");
            UserPost up = new UserPost()
            {
                UserId = user.UserId,
                PostId = post.PostId,
                IsAuther = true
            };
            _cont.Posts.Add(post);
            _cont.SaveChanges();
            return post;
        }


    }
}
