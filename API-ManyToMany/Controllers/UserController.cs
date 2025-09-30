using API_ManyToMany_1.Domain;
using ClassLibrary1API_ManyToMany_1.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ManyToMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _service;

        public UserController(UserService service)
        {
            _service = service;
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            return Ok(await _service.GetAllUser());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User?>>GetById(int id)
        {
            return Ok(await _service.GetUserById(id));
        }

        [HttpPost]
        public async Task<ActionResult<User?>> AddUser(User entity)
        {
            return Ok(await _service.AddUser(entity));
        }


        [HttpPut]
        public async Task<ActionResult> UpdateUser(int id, User entity)
        {
            await _service.UpdateUser(id, entity);
            return NoContent();
        }

        [HttpGet("by-name/{title}")]
        public async Task<ActionResult<IEnumerable<Post>>> GetPostsByTitke(string title)
        {
            return Ok(await _service.GetPosttitle(title));
        }

        [HttpGet("by-name/{userName}/posts")]
        public async Task<ActionResult<IEnumerable<Post>>> GetPostsByUserName(string userName)
        {
            var posts = await _service.GetPostbyuser(userName);
            return posts.Any() ? Ok(posts) : NoContent();
        }

        [HttpPost("{userId:int}/posts/{postId:int}")]
        public async Task<ActionResult<UserPost>> AddUserPst(int userId, int postId, [FromQuery] bool isAuthor = false)
        {
            var link = await _service.AddUserPost(userId, postId, isAuthor);
            return Created(string.Empty, link);
        }
        [HttpPost("posts/{username}")]
        public async Task<ActionResult<Post>> Addpostwithuser([FromBody] Post post, [FromRoute] string username)
        {
            await _service.Addpostwthuser(post, username);
            return Ok(post);
        }



    }
}
