using TaskManagerWeb.Data;
using TaskManagerWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TaskManagerWeb.API_Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorieenController : ControllerBase
    {
        private readonly TaskManagerDbContext _context;

        public CategorieenController(TaskManagerDbContext context)
        {
            _context = context;
        }


        // GET: api/<CategorieenController>
        [HttpGet]
        public async Task<IEnumerable<Categorie>> Get()
        {
            var categorieen = await _context.Categorieen.Where(c => c.IsDeleted > DateTime.Now).ToListAsync();
            return categorieen;
        }
                                   


        // GET api/<CategorieenController>/5T
        [HttpGet("{id}")]
        public async Task<Categorie> Get(int id)
        {
            return await _context.Categorieen.FirstOrDefaultAsync(c => c.Id == id);
        }

        // POST api/<CategorieenController>
        [HttpPost]
        public void Post([FromBody][Bind("Naam")] Categorie categorie)
        {
            _context.Categorieen.Add(categorie);
            _context.SaveChanges();
        }

        // PUT api/<CategorieenController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] [Bind("Id,Naam")] Categorie categorie)
        {
            _context.Update(categorie);
            _context.SaveChanges();
        }

        // DELETE api/<CategorieenController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            Categorie categorie = _context.Categorieen.FirstOrDefault(c => c.Id == id);
            categorie.IsDeleted = DateTime.Now;
            _context.SaveChanges();
        }
    }
}
