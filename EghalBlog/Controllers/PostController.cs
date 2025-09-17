using AutoMapper;
using EghalBlog.DTO.PostDTOs;
using EghalBlog.DTO.Response;
using EghalBlog.Models;
using EghalBlog.Repository.unitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EghalBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly UserManager<User> userManager;

        public PostController(IUnitOfWork _unitOfWork, IMapper _mapper,
            UserManager<User> _userManager)
        {
            unitOfWork = _unitOfWork;
            mapper = _mapper;
            userManager = _userManager;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var posts = unitOfWork.Posts.GetAll();
            var postResponse = mapper.Map<List<PostResponseDTO>>(posts);

            return Ok(new GeneralResponse(true, postResponse));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var post = unitOfWork.Posts.GetById(id);

            if (post == null)
                return NotFound(new GeneralResponse(false, "Not Found"));

            var postResponse = mapper.Map<PostResponseDTO>(post);
            return Ok(new GeneralResponse(true, postResponse));
        }

        [HttpGet("search/{title}")]
        public IActionResult SearchByTitle(string title)
        {
            var posts = unitOfWork.Posts.GetByTitle(title);

            if (posts.Count == 0)
                return NotFound(new GeneralResponse(false, "Not Found"));

            var postResponse = mapper.Map<List<PostResponseDTO>>(posts);
            return Ok(new GeneralResponse(true, postResponse));
        }

        [HttpGet("category/{catId}")]
        public IActionResult GetByCategory(int catId)
        {
            var posts = unitOfWork.Posts.GetByCategory(catId);

            if (posts.Count == 0)
                return NotFound(new GeneralResponse(false, "No Posts in this category"));

            var postResponse = mapper.Map<List<PostResponseDTO>>(posts);
            return Ok(new GeneralResponse(true, postResponse));
        }

        [Authorize]
        [HttpPost]
        public IActionResult Add(PostDTO postDTO)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                    return Unauthorized(new GeneralResponse(false, "Login to start creating posts"));

                var post = mapper.Map<Post>(postDTO);
                post.UserId = userId;

                unitOfWork.Posts.Add(post);
                unitOfWork.Save();

                var postResponse = mapper.Map<PostResponseDTO>(post);
                return CreatedAtAction(nameof(GetById), new { id = post.Id },
                    new GeneralResponse(true, postResponse));
            }

            return BadRequest(ModelState);
        }

        [Authorize]
        [HttpPut("edit/{postId}")]
        public async Task<IActionResult> Edit(int postId, PostDTO postDTO)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.GetUserAsync(User);
                if (user == null)
                    return Unauthorized(new GeneralResponse(false, "UnAuthorized"));

                var postFromDB = unitOfWork.Posts.GetById(postId);
                if (postFromDB == null)
                    return NotFound(new GeneralResponse(false, "Post Not Found"));

                if (postFromDB.UserId != user.Id)
                    return Unauthorized(new GeneralResponse(false, "Can't edit other users posts"));

                mapper.Map(postDTO, postFromDB);
                unitOfWork.Posts.Update(postFromDB);
                unitOfWork.Save();

                var postResponse = mapper.Map<PostResponseDTO>(postFromDB);
                return Ok(new GeneralResponse(true, postResponse));
            }

            return BadRequest(ModelState);
        }

        [Authorize]
        [HttpDelete("delete/{postId}")]
        public async Task<IActionResult> Delete(int postId)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized(new GeneralResponse(false, "UnAuthorized"));

            var postFromDB = unitOfWork.Posts.GetById(postId);
            if (postFromDB == null)
                return NotFound(new GeneralResponse(false, "Post Not Found"));

            if (postFromDB.UserId != user.Id)
                return Unauthorized(new GeneralResponse(false, "Can't edit other users posts"));

            unitOfWork.Posts.Delete(postFromDB);
            unitOfWork.Save();
            return Ok(new GeneralResponse(true, "Post deleted successfully"));
        }
    }
}
