using Dashboard.API.DataAccess.DTOs.Request;
using Dashboard.API.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Dashboard.API.DataAccess.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE_ROLE}")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class CinemaController : ControllerBase
    {
        private IRepository<Cinema> _cinemaRepository;//= new Repository<Cinema>();

        public CinemaController(IRepository<Cinema> cinemaRepository)
        {
            _cinemaRepository = cinemaRepository;
        }
        
        
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var category = await _cinemaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return Ok(category.AsEnumerable());
        }


        [HttpGet("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var Cinema = await _cinemaRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);//_context.Cinemas.Find(id);

            if (Cinema == null)
            {
                return NotFound();
            }

            return Ok(Cinema);
        }
        
        
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromForm] CinemaCreateRequest cinemaCreateRequest, CancellationToken cancellationToken)
        {
            var cinema = cinemaCreateRequest.Adapt<Cinema>();

            if (cinemaCreateRequest.File is not null && cinemaCreateRequest.File.Length > 0)
            {
                var imgName = Guid.NewGuid().ToString() + Path.GetExtension(cinemaCreateRequest.File.FileName);
                var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//assets//TaskImages", imgName);


                using (var stream = System.IO.File.Create(imgPath))
                {
                    cinemaCreateRequest.File.CopyTo(stream);

                }

                cinema.MainImg = imgName;
            }


            //_context.Cinemas.Add(Cinema);
            //_context.SaveChanges();
            await _cinemaRepository.CreateAsync(cinema, cancellationToken);
            await _cinemaRepository.CommitAsync(cancellationToken);

            return CreatedAtAction(nameof(GetOne), new { cinema.Id }, new
            {
                success_notification = "Add Cinema Successfully"
            });
        }


        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id, [FromForm] CinemaUpdateRequest cinemaUpdateRequest, CancellationToken cancellationToken)
        {
            var cinemaInDB = await _cinemaRepository.GetOneAsync(e => e.Id == id, tracked: false, cancellationToken: cancellationToken);//_context.Cinemas.AsNoTracking().FirstOrDefault(e=>e.Id==Cinema.Id);
            
            if (cinemaInDB is null)
                return NotFound();

            if (cinemaUpdateRequest.File is not null)
            {
                if (cinemaUpdateRequest.File.Length > 0)
                {
                    var imgName = Guid.NewGuid().ToString() + Path.GetExtension(cinemaUpdateRequest.File.FileName);
                    var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//assets//TaskImages", imgName);

                    var oldImgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\brand_images", cinemaInDB.MainImg);

                    if (System.IO.File.Exists(oldImgPath))
                    {
                        System.IO.File.Delete(oldImgPath);
                    }

                    using (var stream = System.IO.File.Create(imgPath))
                    {
                        cinemaUpdateRequest.File.CopyTo(stream);

                    }

                    cinemaInDB.MainImg = imgName;
                }

            }

            cinemaInDB.Name = cinemaUpdateRequest.Name;

            _cinemaRepository.Update(cinemaInDB);
            await _cinemaRepository.CommitAsync(cancellationToken);

            return NoContent();
        }

        
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var cinema = await _cinemaRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);
            if (cinema is null)
            {
                return NotFound();
            }

            _cinemaRepository.Delete(cinema);
            await _cinemaRepository.CommitAsync(cancellationToken);
            var oldImgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", cinema.MainImg);

            if (System.IO.File.Exists(oldImgPath))
            {
                System.IO.File.Delete(oldImgPath);
            }

            return NoContent();
        }

    }
}
