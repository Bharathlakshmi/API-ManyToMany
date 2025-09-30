using API_ManyToMany_1.Application;
using API_ManyToMany_1.Data;
using API_ManyToMany_1.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1API_ManyToMany_1.Infrastructure
{
    public class PostRepository : IUserPost<Post, int> 
    {
        private readonly UserPostContext _context;

        public PostRepository(UserPostContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Post>> GetAll()
        {
            return await _context.Posts.ToListAsync();
        }

        public async Task<Post> GetById(int id)
        {
            return await _context.Posts.FirstOrDefaultAsync(u=>u.PostId==id) ?? throw new KeyNotFoundException();
        }
        public async Task<Post> Add(Post post)
        {
            await _context.Posts.AddAsync(post);
            await _context.SaveChangesAsync();
            return post;
        }

        public async Task Update(int id, Post post)
        {
           if(id!= post.PostId) throw new ArgumentException("Id mismatch");
            _context.Posts.Update(post);
            await _context.SaveChangesAsync();
        }


    }
}
