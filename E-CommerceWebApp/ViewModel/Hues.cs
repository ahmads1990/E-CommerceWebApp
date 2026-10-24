namespace E_CommerceWebApp.ViewModel
{
    // Maps catalogue things to the design system's compartment hues (css: .hue-*)
    public static class Hues
    {
        private static readonly string[] Cycle = { "beni", "matcha", "shiso", "sora", "sakura", "kinako", "ume" };

        private static readonly Dictionary<string, string> ByCategory = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Chips & Savory Snacks"] = "beni",
            ["Sweets & Chocolates"] = "sakura",
            ["Tea & Coffee"] = "matcha",
            ["Gummies & Candies"] = "shiso",
            ["Cookies & Biscuits"] = "kinako",
        };

        public static string ForCategory(Category? category) =>
            "hue-" + (category != null && ByCategory.TryGetValue(category.CategoryName, out var hue)
                ? hue
                : Cycle[Math.Abs(category?.CategoryID ?? 0) % Cycle.Length]);

        public static string ForIndex(int index) => "hue-" + Cycle[index % Cycle.Length];
    }
}
