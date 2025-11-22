using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dashboard.API.DataAccess.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE_ROLE}")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private IRepository<Category> _categoryRepository;//= new Repository<Category>();

        public CategoriesController(IRepository<Category> categoriesRepository)
        {
            _categoryRepository = categoriesRepository;
        }
        
        [HttpGet("Get")]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return Ok(category.AsEnumerable());
        }

        [HttpGet("GetOne")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);
            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }
        
        
        [HttpPost("Create")]
        public async Task<IActionResult> Create(Category category, CancellationToken cancellationToken)
        {

           
            await _categoryRepository.CreateAsync(category, cancellationToken);
            await _categoryRepository.CommitAsync(cancellationToken);

            //Response.Cookies.Append("success-notification", "Add Category Successfully");

            //return CreatedAtAction(nameof(Index), new
            //{
            //    success_notification="Add Category Successfully"
            //});
            return CreatedAtAction(nameof(GetOne), new { category.Id }, new
            {
                success_notification = "Add Category Successfully"
            });
        }


        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id,Category category, CancellationToken cancellationToken)
        {
            var categoryInDb = await _categoryRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);
            if (category == null)
            {
                return NotFound();
            }


            // category.Id= id;
            // _categoryRepository.Update(category);

            categoryInDb!.Name=category.Name;

            _categoryRepository.Update(categoryInDb);
            await _categoryRepository.CommitAsync(cancellationToken);

            return NoContent();

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);
            if (category == null)
            {
                return NotFound();
            }

            _categoryRepository.Delete(category);
            await _categoryRepository.CommitAsync(cancellationToken);

            return NoContent();
        }


    }
}
