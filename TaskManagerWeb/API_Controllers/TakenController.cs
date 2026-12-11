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
    public class TakenController : ControllerBase
    {
        private readonly TaskManagerDbContext _context;

        public TakenController(TaskManagerDbContext context)
        {
            _context = context;
        }


        // GET: api/<TakenController>
        [HttpGet]
        public async Task<IEnumerable<API_Taak>> Get(bool isFinished = false)
        {

            return await _context.Taken
                                .Where(t => t.IsDeleted > DateTime.Now
                                            && (isFinished || t.IsBeeindigd))
                                .Include(t=> t.Categorie)
                                .OrderBy(t => t.Prioriteit)
                                .Select(t => new API_Taak
                                {
                                    Id = t.Id,
                                    Titel = t.Titel,
                                    Omschrijving = t.Omschrijving,
                                    Prioriteit = (int) t.Prioriteit,
                                    Categorie = t.Categorie.Naam,
                                    IsBeeindigd = t.IsBeeindigd
                                })
                                .ToArrayAsync();
        }


        // GET api/<TakenController>/5T
        [HttpGet("{id}")]
        public async Task<Taak> Get(int id)
        {
            Taak taak = await _context.Taken.FirstOrDefaultAsync(t => t.Id == id);
            taak.Categorie = await _context.Categorieen.FirstOrDefaultAsync(c => c.Id == taak.CategorieId);
            return taak;
        }

        // POST api/<TakenController>
        [HttpPost]
        public void Post([FromBody][Bind("Titel,Omschrijving,Prioriteit,CategorieId")] API_Taak taak)
        {
            Taak temp = new Taak
            {
                Titel = taak.Titel,
                Omschrijving = taak.Omschrijving,
                Prioriteit = (Prioriteit)taak.Prioriteit,
                CategorieId = _context.Categorieen.FirstOrDefault(c => c.Naam == taak.Categorie).Id
            };
            _context.Taken.Add(temp);
            _context.SaveChanges();
        }

        // PUT api/<TakenController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] [Bind("Id,Titel,Omschrijving,Prioriteit,CategorieId")] Taak taak)
        {

            _context.Update(taak);
            _context.SaveChanges();
        }

        // DELETE api/<TakenController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            Taak taak = _context.Taken.FirstOrDefault(t => t.Id == id);
            taak.IsDeleted = DateTime.Now;
            _context.SaveChanges();
        }
    }

    public class API_Taak
    {
        public int Id { get; set; }
        public string Titel { get; set; }
        public string Omschrijving { get; set; }
        public int Prioriteit { get; set; }
        public string Categorie { get; set; }
        public bool IsBeeindigd { get; set; }
    }
}
