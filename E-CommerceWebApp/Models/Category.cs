namespace E_CommerceWebApp.Models
{
    public class Category
    {
        // the design system's compartment hues (css: .hue-*)
        public static readonly string[] Colors = { "beni", "sakura", "matcha", "shiso", "kinako", "sora", "ume" };

        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        [MaxLength(20)]
        public string Color { get; set; } = "ume";
        // nav prop
        public IEnumerable<Product> Products { get; set; }
    }
}
