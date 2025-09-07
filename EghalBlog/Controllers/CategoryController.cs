using EghalBlog.DTO.Response;
using EghalBlog.Repository.unitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EghalBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public CategoryController(IUnitOfWork _unitOfWork)
        {
            unitOfWork = _unitOfWork;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = unitOfWork.Categories.GetAll().ToList();

            return Ok(new GeneralResponse(true, categories));
        }
    }
}
