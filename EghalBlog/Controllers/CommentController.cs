using AutoMapper;
using EghalBlog.DTO.CommentDTOs;
using EghalBlog.DTO.Response;
using EghalBlog.Models;
using EghalBlog.Repository.unitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EghalBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly UserManager<User> userManager;

        public CommentController(IUnitOfWork _unitOfWork, IMapper _mapper,
            UserManager<User> _userManager)
        {
            unitOfWork = _unitOfWork;
            mapper = _mapper;
            userManager = _userManager;
        }

        [HttpGet("{postId}")]
        public IActionResult GetByPostId(int postId)
        {
            var comments = unitOfWork.Comments.GetByPostId(postId);
            if (comments.Count == 0)
                return NotFound(new GeneralResponse(false, "No Comments Found"));

            var commentsDTO = mapper.Map<List<CommentResponseDTO>>(comments);
            return Ok(new GeneralResponse(true, commentsDTO));
        }

        [Authorize]
        [HttpPost("{postId}")]
        public async Task<IActionResult> Add(int postId, CommentDTO commentDTO)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.GetUserAsync(User);
                if (user == null)
                    return Unauthorized(new GeneralResponse(false, "UnAuthorized"));

                var post = unitOfWork.Posts.GetById(postId);
                if (post == null)
                    return NotFound(new GeneralResponse(false, "Post Not Found"));

                var comment = mapper.Map<Comment>(commentDTO);
                comment.CreatedAt = DateTime.Now;
                comment.UserId = user.Id;
                comment.PostId = postId;

                unitOfWork.Comments.Add(comment);
                unitOfWork.Save();

                var commentResponseDTO = mapper.Map<CommentResponseDTO>(comment);
                return CreatedAtAction(nameof(GetByPostId),
                    new { postId = postId }, new GeneralResponse(true, commentResponseDTO));
            }

            return BadRequest(ModelState);
        }

        [Authorize]
        [HttpPut("{commentId}")]
        public async Task<IActionResult> Edit(int commentId, CommentDTO commentDTO)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.GetUserAsync(User);
                if (user == null)
                    return Unauthorized(new GeneralResponse(false, "UnAuthorized"));

                var comment = unitOfWork.Comments.GetById(commentId);
                if (comment == null)
                    return NotFound(new GeneralResponse(false, "Comment Not Found"));

                if (comment.UserId != user.Id)
                    return Unauthorized(new GeneralResponse(false, "Can't edit other users comments"));

                mapper.Map(commentDTO, comment);
                unitOfWork.Comments.Update(comment);
                unitOfWork.Save();
                return Ok(new GeneralResponse(true, "Comment edited Successfully"));
            }

            return BadRequest(ModelState);
        }

        [Authorize]
        [HttpDelete("{commentId}")]
        public async Task<IActionResult> Delete(int commentId)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized(new GeneralResponse(false, "UnAuthorized"));

            var comment = unitOfWork.Comments.GetById(commentId);
            if (comment == null)
                return NotFound(new GeneralResponse(false, "Comment Not Found"));

            if (comment.UserId != user.Id)
                return Unauthorized(new GeneralResponse(false, "Can't edit other users comments"));

            unitOfWork.Comments.Delete(comment);
            unitOfWork.Save();

            return Ok(new GeneralResponse(true, "Comment Deleted Successfully"));
        }
    }
}
