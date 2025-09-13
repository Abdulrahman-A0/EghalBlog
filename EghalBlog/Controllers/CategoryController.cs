using AutoMapper;
using EghalBlog.DTO.CategoryDTOs;
using EghalBlog.DTO.Response;
using EghalBlog.Models;
using EghalBlog.Repository.unitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EghalBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public CategoryController(IUnitOfWork _unitOfWork, IMapper _mapper)
        {
            unitOfWork = _unitOfWork;
            mapper = _mapper;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = unitOfWork.Categories.GetAll().ToList();

            var catDTO = mapper.Map<List<CategoryResponseDTO>>(categories);
            return Ok(new GeneralResponse(true, catDTO));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = unitOfWork.Categories.GetById(id);
            if (category == null)
                return NotFound(new GeneralResponse(false, "Not Found"));

            var catDTO = mapper.Map<CategoryResponseDTO>(category);
            return Ok(new GeneralResponse(true, catDTO));
        }

        [HttpPost]
        public IActionResult Add(CategoryDTO categoryDTO)
        {
            if (ModelState.IsValid)
            {
                var category = mapper.Map<Category>(categoryDTO);

                unitOfWork.Categories.Add(category);
                unitOfWork.Save();

                var catDTO = mapper.Map<CategoryResponseDTO>(category);
                return CreatedAtAction(nameof(GetById), new { id = category.Id },
                                      new GeneralResponse(true, catDTO));
            }
            return BadRequest(ModelState);
        }

        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Edit(int id, CategoryDTO categoryDTO)
        {
            if (ModelState.IsValid)
            {
                var category = unitOfWork.Categories.GetById(id);
                if (category == null)
                    return NotFound(new GeneralResponse(false, "Not Found"));

                mapper.Map(categoryDTO, category);
                unitOfWork.Categories.Update(category);
                unitOfWork.Save();
                var catDTO = mapper.Map<CategoryResponseDTO>(category);
                return Ok(new GeneralResponse(true, catDTO));
            }
            return BadRequest(ModelState);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var category = unitOfWork.Categories.GetById(id);
            if (category == null)
            {
                return NotFound(new GeneralResponse(false, "Not Found"));
            }
            unitOfWork.Categories.Delete(category);
            unitOfWork.Save();

            return Ok(new GeneralResponse(true, "Deleted"));
        }
    }
}
