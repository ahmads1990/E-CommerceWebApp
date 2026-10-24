using System.Text.RegularExpressions;

namespace E_CommerceWebApp.Models
{
    // Parsed view of Product.Details, e.g.
    // "Product of Fukuoka Prefecture#Common Allergens:Milk, Eggs#Also Contains:None#Vegetarian#1 Piece"
    public class ProductDetails
    {
        public static readonly string[] DietLabels = { "Vegetarian", "Vegan", "Gluten-Free" };

        private static readonly Dictionary<string, string> PrefectureKanji = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Hokkaido"] = "北海道", ["Aomori"] = "青森", ["Iwate"] = "岩手", ["Miyagi"] = "宮城", ["Akita"] = "秋田",
            ["Yamagata"] = "山形", ["Fukushima"] = "福島", ["Ibaraki"] = "茨城", ["Tochigi"] = "栃木", ["Gunma"] = "群馬",
            ["Saitama"] = "埼玉", ["Chiba"] = "千葉", ["Tokyo"] = "東京", ["Kanagawa"] = "神奈川", ["Niigata"] = "新潟",
            ["Toyama"] = "富山", ["Ishikawa"] = "石川", ["Fukui"] = "福井", ["Yamanashi"] = "山梨", ["Nagano"] = "長野",
            ["Gifu"] = "岐阜", ["Shizuoka"] = "静岡", ["Aichi"] = "愛知", ["Mie"] = "三重", ["Shiga"] = "滋賀",
            ["Kyoto"] = "京都", ["Osaka"] = "大阪", ["Hyogo"] = "兵庫", ["Nara"] = "奈良", ["Wakayama"] = "和歌山",
            ["Tottori"] = "鳥取", ["Shimane"] = "島根", ["Okayama"] = "岡山", ["Hiroshima"] = "広島", ["Yamaguchi"] = "山口",
            ["Tokushima"] = "徳島", ["Kagawa"] = "香川", ["Ehime"] = "愛媛", ["Kochi"] = "高知", ["Fukuoka"] = "福岡",
            ["Saga"] = "佐賀", ["Nagasaki"] = "長崎", ["Kumamoto"] = "熊本", ["Oita"] = "大分", ["Miyazaki"] = "宮崎",
            ["Kagoshima"] = "鹿児島", ["Okinawa"] = "沖縄",
        };

        // kanji for a prefecture name, or null when the origin isn't a known prefecture
        public static string? KanjiFor(string? origin) =>
            origin != null && PrefectureKanji.TryGetValue(origin, out var kanji) ? kanji : null;

        public string? Origin { get; private set; }
        public IReadOnlyList<string> Allergens { get; private set; } = Array.Empty<string>();
        public IReadOnlyList<string> Diets { get; private set; } = Array.Empty<string>();
        public string? Size { get; private set; }

        public static ProductDetails Parse(string? details)
        {
            var result = new ProductDetails();
            if (string.IsNullOrWhiteSpace(details))
                return result;

            var segments = details.Split('#', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var allergens = new List<string>();
            var diets = new List<string>();

            foreach (var segment in segments)
            {
                if (segment.StartsWith("Product of ", StringComparison.OrdinalIgnoreCase))
                {
                    result.Origin = NormalizeOrigin(segment["Product of ".Length..]);
                }
                else if (segment.StartsWith("Common Allergens", StringComparison.OrdinalIgnoreCase)
                      || segment.StartsWith("Also Contains", StringComparison.OrdinalIgnoreCase))
                {
                    allergens.AddRange(SplitList(segment[(segment.IndexOf(':') + 1)..]));
                }
                else if (FindDiets(segment) is { Count: > 0 } found)
                {
                    diets.AddRange(found);
                }
                else if (result.Size == null && segment.Length <= 40 && char.IsDigit(segment[0]))
                {
                    result.Size = segment;
                }
            }

            result.Allergens = allergens.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            result.Diets = diets.Distinct().ToList();
            return result;
        }

        // seed data spells origins loosely: "fukuoka", "Fukuoka Prefecrture", "Saiatama", "Ohita"
        private static readonly Dictionary<string, string> OriginAliases = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Saiatama"] = "Saitama",
            ["Ohita"] = "Oita",
        };

        private static string NormalizeOrigin(string raw)
        {
            var name = Regex.Replace(raw, @"\s+Prefec\w*", "", RegexOptions.IgnoreCase).Trim();
            if (OriginAliases.TryGetValue(name, out var alias))
                return alias;
            return name.Length == 0 ? name : char.ToUpperInvariant(name[0]) + name[1..];
        }

        // matches "Gluten-Free", "Gluten-free" and "Gluten Free" alike
        private static List<string> FindDiets(string segment)
        {
            var normalized = segment.Replace('-', ' ');
            return DietLabels
                .Where(label => normalized.Contains(label.Replace('-', ' '), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private static IEnumerable<string> SplitList(string value) =>
            value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                 .Where(v => !v.Equals("None", StringComparison.OrdinalIgnoreCase) && !v.Equals("N/A", StringComparison.OrdinalIgnoreCase))
                 // "Tree Nuts" / "Tree nuts" -> "Tree nuts", so each allergen has one name (and one translation key)
                 .Select(v => char.ToUpperInvariant(v[0]) + v[1..].ToLowerInvariant());
    }
}
