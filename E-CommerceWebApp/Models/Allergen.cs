namespace E_CommerceWebApp.Models
{
    public class Allergen
    {
        public int AllergenID { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        // nav prop
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
