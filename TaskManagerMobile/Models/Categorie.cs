using System.Collections.ObjectModel;

namespace TaskManagerMobile.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Naam { get; set; }
        public DateTime IsDeleted { get; set; } = DateTime.MaxValue;

        public static List<Categorie> Categorieen = new();

    }
}
