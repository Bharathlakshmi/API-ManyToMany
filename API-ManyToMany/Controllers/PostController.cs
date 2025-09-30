using API_ManyToMany_1.Domain;
using ClassLibrary1API_ManyToMany_1.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ManyToMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly PostService _service;
        public PostController(PostService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Post>>> GetAll()
        {
            return Ok(await _service.GetAllPost());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Post?>> GetById(int id)
        {
            return Ok(await _service.GetPostById(id));
        }
        [HttpPost]
        public async Task<ActionResult<Post?>> AddPost(Post entity)
        {
            return Ok(await _service.AddPost(entity));
        }
        [HttpPut]
        public async Task<ActionResult> UpdatePost(int id, Post entity)
        {
            await _service.UpdatePost(id, entity);
            return NoContent();
        }
    }
}
