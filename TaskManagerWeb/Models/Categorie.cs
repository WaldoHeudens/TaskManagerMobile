using TaskManagerWeb.Data;

namespace TaskManagerWeb.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Naam { get; set; }
        public DateTime IsDeleted { get; set; } = DateTime.MaxValue;    


        public static async Task Seeder(TaskManagerDbContext context)
        {
            if (!context.Categorieen.Any())
            {
                context.Categorieen.AddRange(new List<Categorie> {
                    new Categorie { Naam = "-" },
                    new Categorie { Naam = "EHB" },
                    new Categorie { Naam = "Thuis" },
                    new Categorie { Naam = "Werk" } });
                await context.SaveChangesAsync();
            }
        }
    }
}
